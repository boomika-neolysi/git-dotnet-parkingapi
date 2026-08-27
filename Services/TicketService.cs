// ==================================================
// Services/TicketService.cs 
// ==================================================
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Ticket;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IGenericRepository<VehicleMaster> _vehicleRepository;
    private readonly IGenericRepository<DriverMaster> _driverRepository;
    private readonly IGenericRepository<ParkingZoneMaster> _zoneRepository;
    private readonly IGenericRepository<Referencelist> _referenceListRepository;
    private readonly IGenericRepository<Payment> _paymentRepository;
    private readonly IGenericRepository<PaymentAdjustment> _paymentAdjustmentRepository;
    private readonly IGenericRepository<Refund> _refundRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<TicketService> _logger;

    public TicketService(
        ITicketRepository ticketRepository,
        IGenericRepository<VehicleMaster> vehicleRepository,
        IGenericRepository<DriverMaster> driverRepository,
        IGenericRepository<ParkingZoneMaster> zoneRepository,
        IGenericRepository<Referencelist> referenceListRepository,
        IGenericRepository<Payment> paymentRepository,
        IGenericRepository<PaymentAdjustment> paymentAdjustmentRepository,
        IGenericRepository<Refund> refundRepository,
        IMapper mapper,
        ILogger<TicketService> logger)
    {
        _ticketRepository = ticketRepository;
        _vehicleRepository = vehicleRepository;
        _driverRepository = driverRepository;
        _zoneRepository = zoneRepository;
        _referenceListRepository = referenceListRepository;
        _paymentRepository = paymentRepository;
        _paymentAdjustmentRepository = paymentAdjustmentRepository;
        _refundRepository = refundRepository;
        _mapper = mapper;
        _logger = logger;
    }

    #region Entry Ticket Implementation

    public async Task<BaseResponse<EntryTicketResponseDto>> EntryTicketAsync(EntryTicketRequestDto request, int userId)
    {
        try
        {
            var zone = await _zoneRepository.GetByIdAsync(request.ParkingZoneId);
            if (zone == null)
                return BaseResponse<EntryTicketResponseDto>.Fail("Parking zone not found");

            var isVehicleInParking = await IsVehicleInParkingAsync(request.VehicleNo);
            if (isVehicleInParking)
                return BaseResponse<EntryTicketResponseDto>.Fail("Vehicle is already in parking");

            var vehicle = await GetOrCreateVehicle(request, userId);
            if (vehicle == null)
                return BaseResponse<EntryTicketResponseDto>.Fail("Failed to create/retrieve vehicle");

            DriverMaster? driver = null;
            if (request.DriverId.HasValue && request.DriverId.Value > 0)
                driver = await _driverRepository.GetByIdAsync(request.DriverId.Value);
            else if (!string.IsNullOrEmpty(request.DriverPhoneNo1))
                driver = await GetOrCreateDriver(request, userId);

            var availableSpots = await _ticketRepository.GetAvailableSpotsAsync(request.ParkingZoneId);
            if (availableSpots <= 0)
                return BaseResponse<EntryTicketResponseDto>.Fail("No available spots in this parking zone");

            var ticketNo = await GenerateTicketNumberAsync();

            string ticketStatus = request.IsExempted ? "EXEMPTED" : "ENTRY";
            decimal? feeAmount = null;
            int? modeOfBillId = null;

            if (request.IsPrepaid)
            {
                if (!request.PrepaidAmount.HasValue)
                    return BaseResponse<EntryTicketResponseDto>.Fail("Prepaid amount is required");
                if (!request.PrepaidModeOfBillId.HasValue)
                    return BaseResponse<EntryTicketResponseDto>.Fail("Payment mode is required");

                feeAmount = request.PrepaidAmount.Value;
                modeOfBillId = request.PrepaidModeOfBillId.Value;
                ticketStatus = "PAID";
            }

            var ticket = new Ticket
            {
                TicketNo = ticketNo,
                InTime = request.EntryTime ?? DateTime.UtcNow,
                RefVehicleMasterId = vehicle.Id,
                RefDriverMasterId = driver?.Id,
                RefParkingZoneMasterId = request.ParkingZoneId,
                RefTariffId = request.TariffId,
                Description = request.Notes,
                IsExempted = request.IsExempted,
                RefRlexemptedTypeId = request.ExemptedTypeId,
                FeeAmount = feeAmount,
                RefRlmodeOfBillId = modeOfBillId,
                Status = ticketStatus,
                PrintCount = 1,
                IsActive = true,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow,
                RefCreatedBy = userId,
                ModifiedDate = DateTime.UtcNow
            };

            var createdTicket = await _ticketRepository.AddAsync(ticket);

            if (request.IsPrepaid && feeAmount.HasValue && modeOfBillId.HasValue)
            {
                var payment = new Payment
                {
                    RefTicketId = createdTicket.Id,
                    Amount = feeAmount.Value,
                    RefRlmodeId = modeOfBillId.Value,
                    TransactionRef = request.PrepaidTransactionRef,
                    Status = "COMPLETED",
                    IsActive = true,
                    IsDeleted = false,
                    CreatedDate = DateTime.UtcNow,
                    RefCreatedBy = userId
                };
                await _paymentRepository.AddAsync(payment);
                _logger.LogInformation("Prepaid payment recorded for ticket {TicketNo}: {Amount}", ticketNo, feeAmount.Value);
            }

            await _ticketRepository.UpdateOccupancyAsync(request.ParkingZoneId, 1);
            _logger.LogInformation("Entry ticket created: {TicketNo} for vehicle {VehicleNo} by user {UserId}", ticketNo, request.VehicleNo, userId);

            var response = new EntryTicketResponseDto
            {
                Id = createdTicket.Id,
                TicketNo = ticketNo,
                EntryTime = createdTicket.InTime ?? DateTime.UtcNow,
                VehicleNo = vehicle.VehicleNo ?? request.VehicleNo,
                VehicleType = vehicle.VehicleType?.Name,
                ParkingZoneName = zone.Name ?? string.Empty,
                DriverName = driver?.Name,
                DriverPhone = driver?.PhoneNo1,
                IsExempted = request.IsExempted,
                PrepaidAmount = request.PrepaidAmount,
                Status = ticketStatus,
                AvailableSpots = availableSpots - 1
            };

            return BaseResponse<EntryTicketResponseDto>.Ok(response, "Entry ticket created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating entry ticket for vehicle {VehicleNo}", request.VehicleNo);
            return BaseResponse<EntryTicketResponseDto>.Fail($"Error creating ticket: {ex.Message}");
        }
    }

    #endregion

    #region Exit Ticket Implementation

    public async Task<BaseResponse<ExitTicketResponseDto>> ExitTicketAsync(ExitTicketRequestDto request, int userId)
    {
        try
        {
            var ticket = await _ticketRepository.GetTicketWithDetailsAsync(request.TicketId);
            if (ticket == null)
                return BaseResponse<ExitTicketResponseDto>.Fail($"Ticket with ID {request.TicketId} not found");

            if (ticket.Status == "EXIT")
                return BaseResponse<ExitTicketResponseDto>.Fail("Ticket already exited");
            if (ticket.Status == "CANCELLED")
                return BaseResponse<ExitTicketResponseDto>.Fail("Ticket is cancelled");

            if (!ticket.InTime.HasValue)
                return BaseResponse<ExitTicketResponseDto>.Fail("Ticket has no entry time recorded");

            var entryTime = ticket.InTime.Value;
            var exitTime = request.ExitTime ?? DateTime.UtcNow;
            var duration = exitTime - entryTime;

            decimal finalFee = request.CalculatedFee ?? ticket.FeeAmount ?? 0;
            decimal paidAmount = 0;

            if (finalFee > 0 && request.ModeOfBillId.HasValue)
            {
                var payment = new Payment
                {
                    RefTicketId = ticket.Id,
                    Amount = finalFee,
                    RefRlmodeId = request.ModeOfBillId.Value,
                    TransactionRef = request.TransactionRef,
                    Status = "COMPLETED",
                    IsActive = true,
                    IsDeleted = false,
                    CreatedDate = DateTime.UtcNow,
                    RefCreatedBy = userId
                };
                await _paymentRepository.AddAsync(payment);
                paidAmount = finalFee;
                _logger.LogInformation("Exit payment recorded for ticket {TicketNo}: {Amount}", ticket.TicketNo, finalFee);
            }

            ticket.OutTime = exitTime;
            ticket.Status = "EXIT";
            ticket.FeeAmount = finalFee;
            ticket.RefRlmodeOfBillId = request.ModeOfBillId ?? ticket.RefRlmodeOfBillId;
            ticket.Description = request.Notes ?? ticket.Description;
            ticket.ModifiedDate = DateTime.UtcNow;
            ticket.RefModifiedBy = userId;

            await _ticketRepository.UpdateAsync(ticket);

            if (ticket.RefParkingZoneMasterId.HasValue)
                await _ticketRepository.UpdateOccupancyAsync(ticket.RefParkingZoneMasterId.Value, -1);

            _logger.LogInformation("Exit ticket processed: {TicketId} with fee {FeeAmount}", request.TicketId, finalFee);

            var response = new ExitTicketResponseDto
            {
                Id = ticket.Id,
                TicketNo = ticket.TicketNo ?? string.Empty,
                EntryTime = entryTime,
                ExitTime = exitTime,
                Duration = duration,
                VehicleNo = ticket.VehicleMaster?.VehicleNo ?? string.Empty,
                ParkingZoneName = ticket.ParkingZoneMaster?.Name ?? string.Empty,
                CalculatedFee = finalFee,
                PaidAmount = paidAmount > 0 ? paidAmount : null,
                Status = ticket.Status
            };

            return BaseResponse<ExitTicketResponseDto>.Ok(response, "Exit processed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing exit for ticket: {TicketId}", request.TicketId);
            return BaseResponse<ExitTicketResponseDto>.Fail($"Error processing exit: {ex.Message}");
        }
    }

    #endregion

    #region CRUD Operations - FULL RESPONSE

    public async Task<BaseResponse<TicketResponseDto>> GetByIdAsync(int id)
    {
        var ticket = await LoadFullTicketDetails(id);
        if (ticket == null)
            return BaseResponse<TicketResponseDto>.Fail($"Ticket with ID {id} not found.");

        var response = MapToTicketResponseDto(ticket);
        return BaseResponse<TicketResponseDto>.Ok(response);
    }

    // FIXED: Returns TicketResponseDto (full response with all navigation properties)
    public async Task<BaseResponse<PaginatedResult<TicketResponseDto>>> GetAllAsync(TicketQueryParameters parameters)
    {
        var entities = await _ticketRepository.GetPagedTicketsAsync(parameters);
        
        var dtos = new List<TicketResponseDto>();
        
        foreach (var ticket in entities.Items)
        {
            var fullTicket = await LoadFullTicketDetails(ticket.Id);
            if (fullTicket != null)
            {
                dtos.Add(MapToTicketResponseDto(fullTicket));
            }
        }
        
        var result = new PaginatedResult<TicketResponseDto>
        {
            Items = dtos,
            TotalCount = entities.TotalCount,
            PageNumber = entities.PageNumber,
            PageSize = entities.PageSize
        };
        
        return BaseResponse<PaginatedResult<TicketResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<TicketResponseDto>> UpdateAsync(TicketUpdateDto updateDto)
    {
        var entity = await _ticketRepository.GetByIdAsync(updateDto.Id, true, true);
        if (entity == null)
            return BaseResponse<TicketResponseDto>.Fail($"Ticket with ID {updateDto.Id} not found.");
        
        entity.ModifiedDate = DateTime.UtcNow;
        await _ticketRepository.UpdateAsync(entity);
        
        var fullTicket = await LoadFullTicketDetails(entity.Id);
        var response = MapToTicketResponseDto(fullTicket!);
        return BaseResponse<TicketResponseDto>.Ok(response, "Ticket updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var entity = await _ticketRepository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Ticket with ID {id} not found.");
        
        await _ticketRepository.SoftDeleteAsync(entity);
        return BaseResponse<bool>.Ok(true, "Ticket soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var entity = await _ticketRepository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Ticket with ID {id} not found.");
        
        await _ticketRepository.RestoreAsync(entity);
        return BaseResponse<bool>.Ok(true, "Ticket restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _ticketRepository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _ticketRepository.SoftDeleteAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} tickets soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _ticketRepository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _ticketRepository.RestoreAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} tickets restored successfully.");
    }

    #endregion

    #region Search Methods - FULL RESPONSE

    public async Task<BaseResponse<List<TicketResponseDto>>> SearchTicketsAsync(TicketSearchDto searchDto, bool includeDeleted = false)
    {
        var tickets = await _ticketRepository.SearchTicketsAsync(searchDto, includeDeleted);
        
        var dtos = new List<TicketResponseDto>();
        foreach (var ticket in tickets)
        {
            var fullTicket = await LoadFullTicketDetails(ticket.Id);
            if (fullTicket != null)
            {
                dtos.Add(MapToTicketResponseDto(fullTicket));
            }
        }
        
        return BaseResponse<List<TicketResponseDto>>.Ok(dtos);
    }

    public async Task<BaseResponse<List<TicketResponseDto>>> GetByVehicleIdAsync(int vehicleId, bool includeDeleted = false)
    {
        var tickets = await _ticketRepository.FindAsync(t => t.RefVehicleMasterId == vehicleId, includeDeleted, true);
        
        var dtos = new List<TicketResponseDto>();
        foreach (var ticket in tickets)
        {
            var fullTicket = await LoadFullTicketDetails(ticket.Id);
            if (fullTicket != null)
            {
                dtos.Add(MapToTicketResponseDto(fullTicket));
            }
        }
        
        return BaseResponse<List<TicketResponseDto>>.Ok(dtos);
    }

    public async Task<BaseResponse<List<TicketResponseDto>>> GetByZoneIdAsync(int zoneId, bool includeDeleted = false)
    {
        var tickets = await _ticketRepository.FindAsync(t => t.RefParkingZoneMasterId == zoneId, includeDeleted, true);
        
        var dtos = new List<TicketResponseDto>();
        foreach (var ticket in tickets)
        {
            var fullTicket = await LoadFullTicketDetails(ticket.Id);
            if (fullTicket != null)
            {
                dtos.Add(MapToTicketResponseDto(fullTicket));
            }
        }
        
        return BaseResponse<List<TicketResponseDto>>.Ok(dtos);
    }

    public async Task<BaseResponse<List<TicketResponseDto>>> GetActiveTicketsAsync()
    {
        var tickets = await _ticketRepository.FindAsync(t => (t.Status == "ENTRY" || t.Status == "PAID" || t.Status == "EXEMPTED") && t.OutTime == null, false, true);
        
        var dtos = new List<TicketResponseDto>();
        foreach (var ticket in tickets)
        {
            var fullTicket = await LoadFullTicketDetails(ticket.Id);
            if (fullTicket != null)
            {
                dtos.Add(MapToTicketResponseDto(fullTicket));
            }
        }
        
        return BaseResponse<List<TicketResponseDto>>.Ok(dtos);
    }

    #endregion

    #region Utility Methods

    public async Task<bool> IsVehicleInParkingAsync(string vehicleNo)
    {
        return await _ticketRepository.IsVehicleInParkingAsync(vehicleNo);
    }

    private async Task<Ticket?> LoadFullTicketDetails(int ticketId)
    {
        var ticket = await _ticketRepository.GetTicketWithDetailsAsync(ticketId);
        if (ticket == null) return null;
        
        // Load payments
        ticket.Payments = (await _paymentRepository.FindAsync(p => p.RefTicketId == ticketId)).ToList();
        
        // Load payment adjustments
        ticket.PaymentAdjustments = (await _paymentAdjustmentRepository.FindAsync(pa => pa.RefTicketId == ticketId)).ToList();
        
        // Load refunds
        ticket.Refunds = (await _refundRepository.FindAsync(r => r.RefTicketId == ticketId)).ToList();
        
        return ticket;
    }

    private TicketResponseDto MapToTicketResponseDto(Ticket ticket)
    {
        return new TicketResponseDto
        {
            Id = ticket.Id,
            TicketNo = ticket.TicketNo,
            InTime = ticket.InTime,
            OutTime = ticket.OutTime,
            Status = ticket.Status,
            FeeAmount = ticket.FeeAmount,
            IsExempted = ticket.IsExempted,
            IsAdjusted = ticket.IsAdjusted,
            Description = ticket.Description,
            PrintCount = ticket.PrintCount,
            IsActive = ticket.IsActive,
            IsDeleted = ticket.IsDeleted,
            CreatedDate = ticket.CreatedDate,
            ModifiedDate = ticket.ModifiedDate,
            VehicleMaster = ticket.VehicleMaster != null ? new TicketVehicleMasterDto
            {
                Id = ticket.VehicleMaster.Id,
                VehicleNo = ticket.VehicleMaster.VehicleNo,
                VehicleDesc = ticket.VehicleMaster.VehicleDesc
            } : null,
            ParkingZoneMaster = ticket.ParkingZoneMaster != null ? new TicketParkingZoneDto
            {
                Id = ticket.ParkingZoneMaster.Id,
                Name = ticket.ParkingZoneMaster.Name
            } : null,
            Tariff = ticket.Tariff != null ? new TicketTariffDto
            {
                Id = ticket.Tariff.Id,
                FromHour = ticket.Tariff.FromHour,
                ToHour = ticket.Tariff.ToHour,
                Rate = ticket.Tariff.Rate
            } : null,
            DriverMaster = ticket.DriverMaster != null ? new TicketDriverDto
            {
                Id = ticket.DriverMaster.Id,
                Name = ticket.DriverMaster.Name,
                PhoneNo1 = ticket.DriverMaster.PhoneNo1
            } : null,
            ModeOfBill = ticket.ModeOfBill != null ? new TicketModeOfBillDto
            {
                Id = ticket.ModeOfBill.Id,
                Name = ticket.ModeOfBill.Name
            } : null,
            ExemptedType = ticket.ExemptedType != null ? new TicketExemptedTypeDto
            {
                Id = ticket.ExemptedType.Id,
                Name = ticket.ExemptedType.Name
            } : null,
            Org = ticket.Org != null ? new TicketOrgDto
            {
                Id = ticket.Org.Id,
                Name = ticket.Org.Name
            } : null,
            Holding = ticket.Holding != null ? new TicketHoldingDto
            {
                Id = ticket.Holding.Id,
                Name = ticket.Holding.Name
            } : null,
            Payments = ticket.Payments.Select(p => new TicketPaymentDto
            {
                Id = p.Id,
                Amount = p.Amount,
                TransactionRef = p.TransactionRef,
                Status = p.Status
            }).ToList(),
            PaymentAdjustments = ticket.PaymentAdjustments.Select(pa => new TicketPaymentAdjustmentDto
            {
                Id = pa.Id,
                AdjustedAmount = pa.AdjustedAmount,
                PurchaseRefNo = pa.PurchaseRefNo
            }).ToList(),
            Refunds = ticket.Refunds.Select(r => new TicketRefundDto
            {
                Id = r.Id,
                AmountPaid = r.AmountPaid,
                Time = r.Time,
                Purpose = r.Purpose
            }).ToList()
        };
    }

    private async Task<VehicleMaster> GetOrCreateVehicle(EntryTicketRequestDto request, int userId)
    {
        var vehicles = await _vehicleRepository.FindAsync(v => v.VehicleNo == request.VehicleNo, false, false);
        var vehicle = vehicles.FirstOrDefault();
        
        if (vehicle == null)
        {
            var vehicleType = await _referenceListRepository.GetByIdAsync(request.VehicleTypeId);
            
            vehicle = new VehicleMaster
            {
                VehicleNo = request.VehicleNo,
                VehicleDesc = $"{(vehicleType?.Name ?? "Vehicle")} - {request.VehicleNo}",
                RefRlvehicleTypeId = request.VehicleTypeId,
                IsActive = true,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow,
                RefCreatedBy = userId,
                ModifiedDate = DateTime.UtcNow
            };
            vehicle = await _vehicleRepository.AddAsync(vehicle);
            _logger.LogInformation("New vehicle created: {VehicleNo}", request.VehicleNo);
        }
        
        return vehicle;
    }

    private async Task<DriverMaster?> GetOrCreateDriver(EntryTicketRequestDto request, int userId)
    {
        if (string.IsNullOrEmpty(request.DriverPhoneNo1))
            return null;
            
        var drivers = await _driverRepository.FindAsync(d => d.PhoneNo1 == request.DriverPhoneNo1, false, false);
        var driver = drivers.FirstOrDefault();
        
        if (driver == null)
        {
            driver = new DriverMaster
            {
                Name = request.DriverName ?? "Unknown",
                PhoneNo1 = request.DriverPhoneNo1,
                PhoneNo2 = request.DriverPhoneNo2,
                Description = request.DriverDescription,
                IsActive = true,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow,
                RefCreatedBy = userId,
                ModifiedDate = DateTime.UtcNow
            };
            driver = await _driverRepository.AddAsync(driver);
            _logger.LogInformation("New driver created: {DriverName} with phone {PhoneNo}", driver.Name, request.DriverPhoneNo1);
        }
        
        return driver;
    }

    private async Task<string> GenerateTicketNumberAsync()
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        var prefix = "TKT";
        
        var allTickets = await _ticketRepository.FindAsync(t => t.TicketNo != null && t.TicketNo.StartsWith($"{prefix}{datePart}"), false, false);
        var lastTicket = allTickets.OrderByDescending(t => t.Id).FirstOrDefault();
        
        int sequence = 1;
        if (lastTicket?.TicketNo != null && lastTicket.TicketNo.Length >= 15)
        {
            var seqStr = lastTicket.TicketNo.Substring(prefix.Length + datePart.Length);
            if (int.TryParse(seqStr, out int lastSeq))
                sequence = lastSeq + 1;
        }
        
        return $"{prefix}{datePart}{sequence:D4}";
    }

    #endregion
}