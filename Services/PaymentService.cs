using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Payment;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class PaymentService : IPaymentService
{
    private readonly IGenericRepository<Payment> _repository;
    private readonly IGenericRepository<Ticket> _ticketRepository;
    private readonly IMapper _mapper;

    public PaymentService(
        IGenericRepository<Payment> repository,
        IGenericRepository<Ticket> ticketRepository,
        IMapper mapper)
    {
        _repository = repository;
        _ticketRepository = ticketRepository;
        _mapper = mapper;
    }

public async Task<BaseResponse<PaymentResponseDto>> GetByIdAsync(int id)
{
    var entity = await _repository.GetByIdAsync(id);
    if (entity == null)
        return BaseResponse<PaymentResponseDto>.Fail($"Payment with ID {id} not found.");
    
    var ticket = await _ticketRepository.GetByIdAsync(entity.RefTicketId);
    if (ticket != null)
        entity.Ticket = ticket;
    
    var response = _mapper.Map<PaymentResponseDto>(entity);
    return BaseResponse<PaymentResponseDto>.Ok(response);
}

    public async Task<BaseResponse<PaginatedResult<PaymentResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var entities = await _repository.GetPagedAsync(parameters);
        
        // Load ticket info for each payment
        foreach (var entity in entities.Items)
        {
            var ticket = await _ticketRepository.GetByIdAsync(entity.RefTicketId);
            if (ticket != null)
                entity.Ticket = ticket;
        }
        
        var dtos = _mapper.Map<List<PaymentResponseDto>>(entities.Items);
        
        var result = new PaginatedResult<PaymentResponseDto>
        {
            Items = dtos,
            TotalCount = entities.TotalCount,
            PageNumber = entities.PageNumber,
            PageSize = entities.PageSize
        };
        
        return BaseResponse<PaginatedResult<PaymentResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<PaymentResponseDto>> CreateAsync(PaymentCreateDto createDto)
    {
        var entity = _mapper.Map<Payment>(createDto);
        entity.CreatedDate = DateTime.UtcNow;
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsActive = true;
        entity.IsDeleted = false;
        
        await _repository.AddAsync(entity);
        
        var response = _mapper.Map<PaymentResponseDto>(entity);
        return BaseResponse<PaymentResponseDto>.Ok(response, "Payment created successfully.");
    }

    public async Task<BaseResponse<PaymentResponseDto>> UpdateAsync(PaymentUpdateDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(updateDto.Id, true, true);
        if (entity == null)
            return BaseResponse<PaymentResponseDto>.Fail($"Payment with ID {updateDto.Id} not found.");
        
        _mapper.Map(updateDto, entity);
        entity.ModifiedDate = DateTime.UtcNow;
        
        await _repository.UpdateAsync(entity);
        
        var response = _mapper.Map<PaymentResponseDto>(entity);
        return BaseResponse<PaymentResponseDto>.Ok(response, "Payment updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Payment with ID {id} not found.");
        
        await _repository.SoftDeleteAsync(entity);
        return BaseResponse<bool>.Ok(true, "Payment soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Payment with ID {id} not found.");
        
        await _repository.RestoreAsync(entity);
        return BaseResponse<bool>.Ok(true, "Payment restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.SoftDeleteAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} payments soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.RestoreAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} payments restored successfully.");
    }

    public async Task<BaseResponse<List<PaymentResponseDto>>> GetByTicketIdAsync(int ticketId, bool includeDeleted = false)
    {
        var entities = await _repository.FindAsync(p => p.RefTicketId == ticketId, includeDeleted, true);
        
        foreach (var entity in entities)
        {
            var ticket = await _ticketRepository.GetByIdAsync(entity.RefTicketId);
            if (ticket != null)
                entity.Ticket = ticket;
        }
        
        var dtos = _mapper.Map<List<PaymentResponseDto>>(entities);
        return BaseResponse<List<PaymentResponseDto>>.Ok(dtos);
    }
}