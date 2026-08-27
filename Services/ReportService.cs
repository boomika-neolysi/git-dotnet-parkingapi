// ==================================================
// Services/ReportService.cs - FULLY CORRECTED
// ==================================================
using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Reports;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReportService> _logger;

    public ReportService(AppDbContext context, ILogger<ReportService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #region Daily Revenue Report

    public async Task<BaseResponse<DailyRevenueReportDto>> GetDailyRevenueReportAsync(DateTime date)
    {
        try
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);

            var payments = await _context.Payments
                .Where(p => p.CreatedDate >= startDate && p.CreatedDate < endDate && p.Status == "COMPLETED" && !p.IsDeleted)
                .Include(p => p.PaymentMode)
                .ToListAsync();

            var revenueByMode = payments
                .GroupBy(p => p.PaymentMode?.Name ?? "Other")
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

            var transactionsByMode = payments
                .GroupBy(p => p.PaymentMode?.Name ?? "Other")
                .ToDictionary(g => g.Key, g => g.Count());

            var report = new DailyRevenueReportDto
            {
                Date = startDate,
                TotalRevenue = payments.Sum(p => p.Amount),
                TotalTransactions = payments.Count,
                RevenueByPaymentMode = revenueByMode,
                TransactionsByPaymentMode = transactionsByMode,
                CashRevenue = payments.Where(p => p.PaymentMode?.Name == "Cash").Sum(p => p.Amount),
                CardRevenue = payments.Where(p => p.PaymentMode?.Name == "Card").Sum(p => p.Amount),
                UPIRevenue = payments.Where(p => p.PaymentMode?.Name == "UPI").Sum(p => p.Amount),
                WalletRevenue = payments.Where(p => p.PaymentMode?.Name == "Wallet").Sum(p => p.Amount),
                OtherRevenue = payments.Where(p => !new[] { "Cash", "Card", "UPI", "Wallet" }.Contains(p.PaymentMode?.Name ?? "")).Sum(p => p.Amount),
                CashTransactions = payments.Count(p => p.PaymentMode?.Name == "Cash"),
                CardTransactions = payments.Count(p => p.PaymentMode?.Name == "Card"),
                UPITransactions = payments.Count(p => p.PaymentMode?.Name == "UPI"),
                WalletTransactions = payments.Count(p => p.PaymentMode?.Name == "Wallet"),
                OtherTransactions = payments.Count(p => !new[] { "Cash", "Card", "UPI", "Wallet" }.Contains(p.PaymentMode?.Name ?? ""))
            };

            return BaseResponse<DailyRevenueReportDto>.Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting daily revenue report for {Date}", date);
            return BaseResponse<DailyRevenueReportDto>.Fail($"Error generating report: {ex.Message}");
        }
    }

    public async Task<BaseResponse<List<DailyRevenueReportDto>>> GetRevenueReportRangeAsync(DateTime fromDate, DateTime toDate)
    {
        try
        {
            var reports = new List<DailyRevenueReportDto>();
            var currentDate = fromDate.Date;

            while (currentDate <= toDate.Date)
            {
                var report = await GetDailyRevenueReportAsync(currentDate);
                if (report.Success && report.Data != null)
                {
                    reports.Add(report.Data);
                }
                currentDate = currentDate.AddDays(1);
            }

            return BaseResponse<List<DailyRevenueReportDto>>.Ok(reports);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting revenue report range");
            return BaseResponse<List<DailyRevenueReportDto>>.Fail($"Error generating report: {ex.Message}");
        }
    }

    #endregion

    #region Operator Performance

    public async Task<BaseResponse<OperatorPerformanceReportDto>> GetOperatorPerformanceReportAsync(DateTime fromDate, DateTime toDate, int? operatorId = null)
    {
        try
        {
            var startDate = fromDate.Date;
            var endDate = toDate.Date.AddDays(1);

            var tickets = await _context.Tickets
                .Where(t => t.CreatedDate >= startDate && t.CreatedDate < endDate && !t.IsDeleted)
                .ToListAsync();

            var payments = await _context.Payments
                .Where(p => p.CreatedDate >= startDate && p.CreatedDate < endDate && p.Status == "COMPLETED" && !p.IsDeleted)
                .ToListAsync();

            var operatorGroups = payments
                .GroupBy(p => p.RefCreatedBy ?? 0)
                .Select(g => new
                {
                    OperatorId = g.Key,
                    TotalCollection = g.Sum(p => p.Amount),
                    TotalTransactions = g.Count()
                })
                .ToDictionary(x => x.OperatorId);

            var operatorEntries = tickets
                .GroupBy(t => t.RefCreatedBy ?? 0)
                .Select(g => new
                {
                    OperatorId = g.Key,
                    TotalEntries = g.Count()
                })
                .ToDictionary(x => x.OperatorId);

            var operators = new List<OperatorPerformanceDto>();

            foreach (var userId in operatorGroups.Keys.Union(operatorEntries.Keys).Distinct())
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null && userId > 0)
                {
                    operators.Add(new OperatorPerformanceDto
                    {
                        OperatorId = userId,
                        OperatorName = user.UserName,
                        TotalEntries = operatorEntries.GetValueOrDefault(userId)?.TotalEntries ?? 0,
                        TotalExits = 0,
                        TotalTransactions = operatorGroups.GetValueOrDefault(userId)?.TotalTransactions ?? 0,
                        TotalCollection = operatorGroups.GetValueOrDefault(userId)?.TotalCollection ?? 0,
                        ManualOverrides = 0,
                        AverageProcessingTime = 0,
                        LastActiveDate = DateTime.UtcNow
                    });
                }
            }

            var bestPerformer = operators.OrderByDescending(o => o.TotalCollection).FirstOrDefault();
            var worstPerformer = operators.OrderBy(o => o.TotalCollection).FirstOrDefault();

            var report = new OperatorPerformanceReportDto
            {
                FromDate = startDate,
                ToDate = toDate,
                Operators = operators,
                BestPerformer = bestPerformer,
                WorstPerformer = worstPerformer,
                TotalCollectionAllOperators = operators.Sum(o => o.TotalCollection),
                TotalTransactionsAllOperators = operators.Sum(o => o.TotalTransactions)
            };

            return BaseResponse<OperatorPerformanceReportDto>.Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting operator performance report");
            return BaseResponse<OperatorPerformanceReportDto>.Fail($"Error generating report: {ex.Message}");
        }
    }

    #endregion

    #region Vehicle Count Report

    public async Task<BaseResponse<VehicleCountSummaryDto>> GetVehicleCountReportAsync(DateTime fromDate, DateTime toDate, int? zoneId = null)
    {
        try
        {
            var startDate = fromDate.Date;
            var endDate = toDate.Date.AddDays(1);

            var query = _context.Tickets
                .Where(t => t.InTime.HasValue && t.InTime.Value >= startDate && t.InTime.Value < endDate && !t.IsDeleted);

            if (zoneId.HasValue)
            {
                query = query.Where(t => t.RefParkingZoneMasterId == zoneId.Value);
            }

            var tickets = await query
                .Include(t => t.VehicleMaster)
                .ThenInclude(v => v != null ? v.VehicleType : null)
                .ToListAsync();

            var vehiclesByType = tickets
                .GroupBy(t => t.VehicleMaster != null && t.VehicleMaster.VehicleType != null ? t.VehicleMaster.VehicleType.Name : "Unknown")
                .ToDictionary(g => g.Key, g => g.Count());

            var vehiclesByDay = tickets
                .GroupBy(t => t.InTime!.Value.Date)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key.ToString("yyyy-MM-dd"), g => g.Count());

            var vehiclesByHour = tickets
                .GroupBy(t => t.InTime!.Value.Hour)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count());

            var dailyBreakdown = new List<VehicleCountReportDto>();
            var currentDate = startDate;

            while (currentDate <= toDate.Date)
            {
                var dayTickets = tickets.Where(t => t.InTime!.Value.Date == currentDate).ToList();
                dailyBreakdown.Add(new VehicleCountReportDto
                {
                    Date = currentDate,
                    TotalVehicles = dayTickets.Count,
                    CarsCount = dayTickets.Count(t => t.VehicleMaster != null && t.VehicleMaster.VehicleType != null && t.VehicleMaster.VehicleType.Name == "Car"),
                    BikesCount = dayTickets.Count(t => t.VehicleMaster != null && t.VehicleMaster.VehicleType != null && t.VehicleMaster.VehicleType.Name == "Bike"),
                    BusesCount = dayTickets.Count(t => t.VehicleMaster != null && t.VehicleMaster.VehicleType != null && t.VehicleMaster.VehicleType.Name == "Bus"),
                    TrucksCount = dayTickets.Count(t => t.VehicleMaster != null && t.VehicleMaster.VehicleType != null && t.VehicleMaster.VehicleType.Name == "Truck"),
                    OthersCount = dayTickets.Count(t => 
                    {
                        var typeName = t.VehicleMaster != null && t.VehicleMaster.VehicleType != null ? t.VehicleMaster.VehicleType.Name : null;
                        return typeName != null && !new[] { "Car", "Bike", "Bus", "Truck" }.Contains(typeName);
                    }),
                    VehicleTypeCount = dayTickets
                        .GroupBy(t => t.VehicleMaster != null && t.VehicleMaster.VehicleType != null ? t.VehicleMaster.VehicleType.Name : "Unknown")
                        .ToDictionary(g => g.Key, g => g.Count())
                });
                currentDate = currentDate.AddDays(1);
            }

            var report = new VehicleCountSummaryDto
            {
                FromDate = startDate,
                ToDate = toDate,
                TotalVehicles = tickets.Count,
                VehiclesByType = vehiclesByType,
                VehiclesByDay = vehiclesByDay,
                VehiclesByHour = vehiclesByHour,
                DailyBreakdown = dailyBreakdown
            };

            return BaseResponse<VehicleCountSummaryDto>.Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting vehicle count report");
            return BaseResponse<VehicleCountSummaryDto>.Fail($"Error generating report: {ex.Message}");
        }
    }

    #endregion

    #region Occupancy Analytics

    public async Task<BaseResponse<OccupancyAnalyticsReportDto>> GetOccupancyAnalyticsAsync(DateTime fromDate, DateTime toDate, int? zoneId = null)
    {
        try
        {
            var zonesQuery = _context.ParkingZoneMasters
                .Where(z => !z.IsDeleted && z.IsActive);

            if (zoneId.HasValue)
            {
                zonesQuery = zonesQuery.Where(z => z.Id == zoneId.Value);
            }

            var zones = await zonesQuery.ToListAsync();

            // Load capacities separately to avoid include chain issues
            var capacities = await _context.ParkingZoneCapacities
                .Where(c => zones.Select(z => z.Id).Contains(c.RefParkingZoneMasterId) && !c.IsDeleted)
                .ToListAsync();

            var averageOccupancyByZone = new Dictionary<int, double>();
            var peakOccupancyByZone = new Dictionary<int, double>();
            var averageOccupancyByDayOfWeek = new Dictionary<string, double>();
            var averageOccupancyByHour = new Dictionary<int, double>();
            var peakOccupancyTimes = new List<OccupancyAnalyticsDto>();

            foreach (var zone in zones)
            {
                var zoneCapacities = capacities.Where(c => c.RefParkingZoneMasterId == zone.Id).ToList();
                var totalCapacity = zoneCapacities.Sum(c => c.MaxCapacity ?? 0);
                if (totalCapacity == 0) continue;

                var currentDate = fromDate.Date;
                var hourlyOccupancies = new List<double>();

                while (currentDate <= toDate.Date)
                {
                    for (int hour = 0; hour < 24; hour++)
                    {
                        var sampleTime = currentDate.AddHours(hour);
                        var occupied = await GetOccupancyAtTime(zone.Id, sampleTime);
                        var occupancyPercent = totalCapacity > 0 ? (occupied * 100.0 / totalCapacity) : 0;
                        hourlyOccupancies.Add(occupancyPercent);
                        
                        peakOccupancyTimes.Add(new OccupancyAnalyticsDto
                        {
                            Timestamp = sampleTime,
                            ZoneId = zone.Id,
                            ZoneName = zone.Name ?? $"Zone {zone.Id}",
                            TotalCapacity = totalCapacity,
                            OccupiedSpots = occupied,
                            AvailableSpots = totalCapacity - occupied,
                            OccupancyPercentage = Math.Round(occupancyPercent, 1)
                        });
                    }
                    currentDate = currentDate.AddDays(1);
                }

                averageOccupancyByZone[zone.Id] = hourlyOccupancies.Any() ? Math.Round(hourlyOccupancies.Average(), 1) : 0;
                peakOccupancyByZone[zone.Id] = hourlyOccupancies.Any() ? Math.Round(hourlyOccupancies.Max(), 1) : 0;
            }

            var report = new OccupancyAnalyticsReportDto
            {
                FromDate = fromDate.Date,
                ToDate = toDate,
                PeakOccupancyTimes = peakOccupancyTimes.OrderByDescending(x => x.OccupancyPercentage).Take(10).ToList(),
                AverageOccupancyByZone = averageOccupancyByZone,
                PeakOccupancyByZone = peakOccupancyByZone,
                AverageOccupancyByDayOfWeek = averageOccupancyByDayOfWeek,
                AverageOccupancyByHour = averageOccupancyByHour
            };

            return BaseResponse<OccupancyAnalyticsReportDto>.Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting occupancy analytics");
            return BaseResponse<OccupancyAnalyticsReportDto>.Fail($"Error generating report: {ex.Message}");
        }
    }

    private async Task<int> GetOccupancyAtTime(int zoneId, DateTime time)
    {
        return await _context.Tickets
            .CountAsync(t => t.RefParkingZoneMasterId == zoneId &&
                            t.InTime.HasValue && t.InTime.Value <= time &&
                            (!t.OutTime.HasValue || t.OutTime.Value > time) &&
                            (t.Status == "ENTRY" || t.Status == "PAID" || t.Status == "EXEMPTED") &&
                            !t.IsDeleted);
    }

    #endregion

    #region Payment Mode Report

    public async Task<BaseResponse<PaymentModeSummaryDto>> GetPaymentModeReportAsync(DateTime fromDate, DateTime toDate)
    {
        try
        {
            var startDate = fromDate.Date;
            var endDate = toDate.Date.AddDays(1);

            var payments = await _context.Payments
                .Where(p => p.CreatedDate >= startDate && p.CreatedDate < endDate && p.Status == "COMPLETED" && !p.IsDeleted)
                .Include(p => p.PaymentMode)
                .ToListAsync();

            var totalAmount = payments.Sum(p => p.Amount);
            var totalTransactions = payments.Count;

            var paymentModes = payments
                .GroupBy(p => p.PaymentMode?.Name ?? "Other")
                .Select(g => new PaymentModeReportDto
                {
                    PaymentMode = g.Key,
                    TransactionCount = g.Count(),
                    TotalAmount = g.Sum(p => p.Amount),
                    PercentageOfTotal = totalAmount > 0 ? (double)Math.Round(g.Sum(p => p.Amount) * 100.0m / totalAmount, 1) : 0
                })
                .OrderByDescending(p => p.TotalAmount)
                .ToList();

            var report = new PaymentModeSummaryDto
            {
                FromDate = startDate,
                ToDate = toDate,
                GrandTotal = totalAmount,
                TotalTransactions = totalTransactions,
                PaymentModes = paymentModes
            };

            return BaseResponse<PaymentModeSummaryDto>.Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting payment mode report");
            return BaseResponse<PaymentModeSummaryDto>.Fail($"Error generating report: {ex.Message}");
        }
    }

    #endregion

    #region Vehicle Lifecycle Report

    public async Task<BaseResponse<List<VehicleLifecycleDto>>> GetVehicleLifecycleReportAsync(DateTime fromDate, DateTime toDate, string? vehicleNo = null)
    {
        try
        {
            var startDate = fromDate.Date;
            var endDate = toDate.Date.AddDays(1);

            var query = _context.Tickets
                .Where(t => t.InTime.HasValue && t.InTime.Value >= startDate && t.InTime.Value < endDate && !t.IsDeleted);

            if (!string.IsNullOrEmpty(vehicleNo))
            {
                query = query.Where(t => t.VehicleMaster != null && t.VehicleMaster.VehicleNo != null && t.VehicleMaster.VehicleNo.Contains(vehicleNo));
            }

            var tickets = await query
                .Include(t => t.VehicleMaster)
                .Include(t => t.ParkingZoneMaster)
                .Include(t => t.PaymentAdjustments)
                .Include(t => t.Payments)
                .OrderBy(t => t.InTime)
                .ToListAsync();

            var lifecycleData = tickets.Select(t =>
            {
                var purchaseValidation = t.PaymentAdjustments.FirstOrDefault();
                var payment = t.Payments.FirstOrDefault();

                return new VehicleLifecycleDto
                {
                    TicketId = t.Id,
                    TicketNo = t.TicketNo ?? string.Empty,
                    VehicleNo = t.VehicleMaster?.VehicleNo ?? string.Empty,
                    VehicleType = t.VehicleMaster != null && t.VehicleMaster.VehicleType != null ? t.VehicleMaster.VehicleType.Name : "Unknown",
                    EntryTime = t.InTime ?? DateTime.MinValue,
                    PurchaseValidationTime = purchaseValidation?.CreatedDate,
                    ExitTime = t.OutTime,
                    PurchaseAmount = purchaseValidation?.PurchasedAmount,
                    AdjustedAmount = purchaseValidation?.AdjustedAmount,
                    FinalFeePaid = payment?.Amount ?? t.FeeAmount,
                    PurchaseRefNo = purchaseValidation?.PurchaseRefNo,
                    Status = t.Status ?? string.Empty,
                    ParkingDuration = t.OutTime.HasValue ? t.OutTime.Value - (t.InTime ?? DateTime.MinValue) : null,
                    TimeFromEntryToValidation = purchaseValidation != null && t.InTime.HasValue ? purchaseValidation.CreatedDate - t.InTime.Value : null,
                    TimeFromValidationToExit = purchaseValidation != null && t.OutTime.HasValue ? t.OutTime.Value - purchaseValidation.CreatedDate : null
                };
            }).ToList();

            return BaseResponse<List<VehicleLifecycleDto>>.Ok(lifecycleData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting vehicle lifecycle report");
            return BaseResponse<List<VehicleLifecycleDto>>.Fail($"Error generating report: {ex.Message}");
        }
    }

    #endregion

    #region Parking Duration Analysis

    public async Task<BaseResponse<ParkingDurationReportDto>> GetParkingDurationAnalysisAsync(DateTime fromDate, DateTime toDate, int? zoneId = null)
    {
        try
        {
            var startDate = fromDate.Date;
            var endDate = toDate.Date.AddDays(1);

            var query = _context.Tickets
                .Where(t => t.InTime.HasValue && t.InTime.Value >= startDate && t.InTime.Value < endDate && t.OutTime.HasValue && !t.IsDeleted);

            if (zoneId.HasValue)
            {
                query = query.Where(t => t.RefParkingZoneMasterId == zoneId.Value);
            }

            var tickets = await query
                .Include(t => t.Payments)
                .ToListAsync();

            var durations = tickets
                .Where(t => t.OutTime.HasValue && t.InTime.HasValue)
                .Select(t => (t.OutTime!.Value - t.InTime!.Value).TotalMinutes)
                .ToList();

            var durationRanges = new[]
            {
                new { Range = "< 30 min", Min = 0.0, Max = 30.0 },
                new { Range = "30 min - 1 hour", Min = 30.0, Max = 60.0 },
                new { Range = "1-2 hours", Min = 60.0, Max = 120.0 },
                new { Range = "2-4 hours", Min = 120.0, Max = 240.0 },
                new { Range = "4-8 hours", Min = 240.0, Max = 480.0 },
                new { Range = "8-12 hours", Min = 480.0, Max = 720.0 },
                new { Range = "12-24 hours", Min = 720.0, Max = 1440.0 },
                new { Range = "> 24 hours", Min = 1440.0, Max = double.MaxValue }
            };

            var durationDistribution = durationRanges.Select(range => new ParkingDurationAnalysisDto
            {
                DurationRange = range.Range,
                VehicleCount = tickets.Count(t =>
                {
                    if (!t.OutTime.HasValue || !t.InTime.HasValue) return false;
                    var duration = (t.OutTime.Value - t.InTime.Value).TotalMinutes;
                    return duration >= range.Min && duration < range.Max;
                }),
                TotalRevenue = tickets.Where(t =>
                {
                    if (!t.OutTime.HasValue || !t.InTime.HasValue) return false;
                    var duration = (t.OutTime.Value - t.InTime.Value).TotalMinutes;
                    return duration >= range.Min && duration < range.Max;
                }).Sum(t => t.Payments.FirstOrDefault()?.Amount ?? 0)
            }).ToList();

            foreach (var dist in durationDistribution)
            {
                dist.Percentage = tickets.Any() ? Math.Round(dist.VehicleCount * 100.0 / tickets.Count, 1) : 0;
            }

            var report = new ParkingDurationReportDto
            {
                FromDate = startDate,
                ToDate = toDate,
                TotalVehicles = tickets.Count,
                AverageParkingMinutes = durations.Any() ? durations.Average() : 0,
                AverageParkingDuration = durations.Any() ? TimeSpan.FromMinutes(durations.Average()) : TimeSpan.Zero,
                MinParkingDuration = durations.Any() ? TimeSpan.FromMinutes(durations.Min()) : TimeSpan.Zero,
                MaxParkingDuration = durations.Any() ? TimeSpan.FromMinutes(durations.Max()) : TimeSpan.Zero,
                DurationDistribution = durationDistribution
            };

            return BaseResponse<ParkingDurationReportDto>.Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting parking duration analysis");
            return BaseResponse<ParkingDurationReportDto>.Fail($"Error generating report: {ex.Message}");
        }
    }

    #endregion

    #region Peak Hour Usage

    public async Task<BaseResponse<PeakHourSummaryDto>> GetPeakHourReportAsync(DateTime fromDate, DateTime toDate, int? zoneId = null)
    {
        try
        {
            var startDate = fromDate.Date;
            var endDate = toDate.Date.AddDays(1);

            var query = _context.Tickets
                .Where(t => t.InTime.HasValue && t.InTime.Value >= startDate && t.InTime.Value < endDate && !t.IsDeleted);

            if (zoneId.HasValue)
            {
                query = query.Where(t => t.RefParkingZoneMasterId == zoneId.Value);
            }

            var tickets = await query
                .Include(t => t.Payments)
                .ToListAsync();

            var averageEntriesByHour = new Dictionary<int, double>();
            var averageExitsByHour = new Dictionary<int, double>();

            for (int hour = 0; hour < 24; hour++)
            {
                var entries = tickets.Count(t => t.InTime.HasValue && t.InTime.Value.Hour == hour);
                var exits = tickets.Count(t => t.OutTime.HasValue && t.OutTime.Value.Hour == hour);
                var days = (toDate.Date - fromDate.Date).Days + 1;

                averageEntriesByHour[hour] = days > 0 ? Math.Round(entries * 1.0 / days, 1) : 0;
                averageExitsByHour[hour] = days > 0 ? Math.Round(exits * 1.0 / days, 1) : 0;
            }

            var busiestHour = averageEntriesByHour.OrderByDescending(x => x.Value).First();
            var peakHours = new Dictionary<string, PeakHourUsageDto>();

            var report = new PeakHourSummaryDto
            {
                FromDate = startDate,
                ToDate = toDate,
                AverageEntriesByHour = averageEntriesByHour,
                AverageExitsByHour = averageExitsByHour,
                PeakHours = peakHours,
                BusiestHour = $"{busiestHour.Key}:00 - {busiestHour.Key + 1}:00 ({busiestHour.Value} avg entries)"
            };

            return BaseResponse<PeakHourSummaryDto>.Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting peak hour report");
            return BaseResponse<PeakHourSummaryDto>.Fail($"Error generating report: {ex.Message}");
        }
    }

    #endregion

    #region Capacity Utilization

    public async Task<BaseResponse<CapacityUtilizationReportDto>> GetCapacityUtilizationReportAsync(DateTime fromDate, DateTime toDate)
    {
        try
        {
            var zones = await _context.ParkingZoneMasters
                .Where(z => !z.IsDeleted && z.IsActive)
                .ToListAsync();

            var capacities = await _context.ParkingZoneCapacities
                .Where(c => zones.Select(z => z.Id).Contains(c.RefParkingZoneMasterId) && !c.IsDeleted)
                .ToListAsync();

            var zoneReports = new List<CapacityUtilizationDto>();

            foreach (var zone in zones)
            {
                var zoneCapacities = capacities.Where(c => c.RefParkingZoneMasterId == zone.Id).ToList();
                var totalCapacity = zoneCapacities.Sum(c => c.MaxCapacity ?? 0);
                if (totalCapacity == 0) continue;

                var occupancies = new List<double>();
                var daysOver80 = 0;
                var daysUnder30 = 0;
                var currentDate = fromDate.Date;

                while (currentDate <= toDate.Date)
                {
                    for (int hour = 0; hour < 24; hour += 4)
                    {
                        var sampleTime = currentDate.AddHours(hour);
                        var occupied = await GetOccupancyAtTime(zone.Id, sampleTime);
                        var occupancyPercentage = totalCapacity > 0 ? (occupied * 100.0 / totalCapacity) : 0;
                        occupancies.Add(occupancyPercentage);

                        if (occupancyPercentage >= 80) daysOver80++;
                        if (occupancyPercentage <= 30) daysUnder30++;
                    }
                    currentDate = currentDate.AddDays(1);
                }

                zoneReports.Add(new CapacityUtilizationDto
                {
                    ZoneId = zone.Id,
                    ZoneName = zone.Name ?? $"Zone {zone.Id}",
                    TotalCapacity = totalCapacity,
                    AverageOccupancy = occupancies.Any() ? Math.Round(occupancies.Average(), 1) : 0,
                    PeakOccupancy = occupancies.Any() ? Math.Round(occupancies.Max(), 1) : 0,
                    DaysOver80Percent = daysOver80,
                    DaysUnder30Percent = daysUnder30
                });
            }

            var overallUtilization = zoneReports.Any() && zoneReports.Sum(z => z.TotalCapacity) > 0 
                ? zoneReports.Sum(z => z.AverageOccupancy) / zoneReports.Sum(z => z.TotalCapacity) * 100 
                : 0;
            
            var mostUtilized = zoneReports.OrderByDescending(z => z.AverageOccupancy / z.TotalCapacity).FirstOrDefault();
            var leastUtilized = zoneReports.OrderBy(z => z.AverageOccupancy / z.TotalCapacity).FirstOrDefault();

            var report = new CapacityUtilizationReportDto
            {
                FromDate = fromDate.Date,
                ToDate = toDate,
                Zones = zoneReports,
                OverallUtilization = Math.Round(overallUtilization, 1),
                MostUtilizedZone = mostUtilized?.ZoneName ?? string.Empty,
                LeastUtilizedZone = leastUtilized?.ZoneName ?? string.Empty
            };

            return BaseResponse<CapacityUtilizationReportDto>.Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting capacity utilization report");
            return BaseResponse<CapacityUtilizationReportDto>.Fail($"Error generating report: {ex.Message}");
        }
    }

    #endregion

    #region Exception Reports

    public async Task<BaseResponse<ExceptionReportSummaryDto>> GetExceptionReportAsync(DateTime fromDate, DateTime toDate)
    {
        try
        {
            var startDate = fromDate.Date;
            var endDate = toDate.Date.AddDays(1);

            var overstayTickets = await _context.Tickets
                .Where(t => t.InTime.HasValue && t.InTime.Value >= startDate && t.InTime.Value < endDate &&
                            t.OutTime.HasValue && (t.OutTime.Value - t.InTime.Value).TotalHours > 24 &&
                            !t.IsDeleted)
                .Include(t => t.VehicleMaster)
                .ToListAsync();

            var unpaidExits = await _context.Tickets
                .Where(t => t.Status == "EXIT" && t.FeeAmount > 0 &&
                            !t.Payments.Any() && !t.IsDeleted &&
                            t.InTime.HasValue && t.InTime.Value >= startDate && t.InTime.Value < endDate)
                .Include(t => t.VehicleMaster)
                .ToListAsync();

            var exceptions = new List<ExceptionReportDto>();

            foreach (var ticket in overstayTickets)
            {
                var duration = (ticket.OutTime!.Value - ticket.InTime!.Value).TotalHours;
                exceptions.Add(new ExceptionReportDto
                {
                    ExceptionType = "Overstay",
                    TicketNo = ticket.TicketNo ?? string.Empty,
                    VehicleNo = ticket.VehicleMaster?.VehicleNo ?? string.Empty,
                    EntryTime = ticket.InTime ?? DateTime.MinValue,
                    ExitTime = ticket.OutTime,
                    ExceptionTime = DateTime.UtcNow,
                    Details = $"Vehicle parked for {Math.Round(duration, 1)} hours (exceeds 24-hour limit)",
                    ExpectedAmount = ticket.FeeAmount
                });
            }

            foreach (var ticket in unpaidExits)
            {
                exceptions.Add(new ExceptionReportDto
                {
                    ExceptionType = "UnpaidExit",
                    TicketNo = ticket.TicketNo ?? string.Empty,
                    VehicleNo = ticket.VehicleMaster?.VehicleNo ?? string.Empty,
                    EntryTime = ticket.InTime ?? DateTime.MinValue,
                    ExitTime = ticket.OutTime,
                    ExceptionTime = DateTime.UtcNow,
                    Details = $"Vehicle exited without payment. Expected amount: {ticket.FeeAmount:C}",
                    ExpectedAmount = ticket.FeeAmount,
                    ActualAmount = 0,
                    ResolutionStatus = "Pending"
                });
            }

            var report = new ExceptionReportSummaryDto
            {
                FromDate = startDate,
                ToDate = toDate,
                TotalExceptions = exceptions.Count,
                OverstayCount = overstayTickets.Count,
                UnpaidExitCount = unpaidExits.Count,
                ManualOverrideCount = 0,
                TotalRevenueLoss = unpaidExits.Sum(t => t.FeeAmount ?? 0),
                Exceptions = exceptions
            };

            return BaseResponse<ExceptionReportSummaryDto>.Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting exception report");
            return BaseResponse<ExceptionReportSummaryDto>.Fail($"Error generating report: {ex.Message}");
        }
    }

    #endregion
}