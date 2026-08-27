// ==================================================
// Interfaces/IReportService.cs 
// ==================================================
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Reports;

namespace ParkingAPI.Interfaces;

public interface IReportService
{
    // Daily Revenue Report
    Task<BaseResponse<DailyRevenueReportDto>> GetDailyRevenueReportAsync(DateTime date);
    Task<BaseResponse<List<DailyRevenueReportDto>>> GetRevenueReportRangeAsync(DateTime fromDate, DateTime toDate);
    
    // Operator Performance
    Task<BaseResponse<OperatorPerformanceReportDto>> GetOperatorPerformanceReportAsync(DateTime fromDate, DateTime toDate, int? operatorId = null);
    
    // Vehicle Count
    Task<BaseResponse<VehicleCountSummaryDto>> GetVehicleCountReportAsync(DateTime fromDate, DateTime toDate, int? zoneId = null);
    
    // Occupancy Analytics
    Task<BaseResponse<OccupancyAnalyticsReportDto>> GetOccupancyAnalyticsAsync(DateTime fromDate, DateTime toDate, int? zoneId = null);
    
    // Payment Mode Report
    Task<BaseResponse<PaymentModeSummaryDto>> GetPaymentModeReportAsync(DateTime fromDate, DateTime toDate);
    
    // Vehicle Lifecycle Report
    Task<BaseResponse<List<VehicleLifecycleDto>>> GetVehicleLifecycleReportAsync(DateTime fromDate, DateTime toDate, string? vehicleNo = null);
    
    // Parking Duration Analysis
    Task<BaseResponse<ParkingDurationReportDto>> GetParkingDurationAnalysisAsync(DateTime fromDate, DateTime toDate, int? zoneId = null);
    
    // Peak Hour Usage
    Task<BaseResponse<PeakHourSummaryDto>> GetPeakHourReportAsync(DateTime fromDate, DateTime toDate, int? zoneId = null);
    
    // Capacity Utilization
    Task<BaseResponse<CapacityUtilizationReportDto>> GetCapacityUtilizationReportAsync(DateTime fromDate, DateTime toDate);
    
    // Exception Reports
    Task<BaseResponse<ExceptionReportSummaryDto>> GetExceptionReportAsync(DateTime fromDate, DateTime toDate);
}