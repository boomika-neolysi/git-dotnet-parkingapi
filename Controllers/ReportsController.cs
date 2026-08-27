// ==================================================
// Controllers/ReportsController.cs 
// ==================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Reports;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IReportService reportService, ILogger<ReportsController> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    /// <summary>
    /// Get daily revenue report
    /// </summary>
    [HttpGet("daily-revenue")]
    [Authorize(Roles = "SuperAdmin,Admin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<DailyRevenueReportDto>), 200)]
    public async Task<IActionResult> GetDailyRevenueReport([FromQuery] DateTime date)
    {
        var result = await _reportService.GetDailyRevenueReportAsync(date);
        return Ok(result);
    }

    /// <summary>
    /// Get revenue report for date range
    /// </summary>
    [HttpGet("revenue-range")]
    [Authorize(Roles = "SuperAdmin,Admin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<List<DailyRevenueReportDto>>), 200)]
    public async Task<IActionResult> GetRevenueReportRange([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        var result = await _reportService.GetRevenueReportRangeAsync(fromDate, toDate);
        return Ok(result);
    }

    /// <summary>
    /// Get operator performance report
    /// </summary>
    [HttpGet("operator-performance")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<OperatorPerformanceReportDto>), 200)]
    public async Task<IActionResult> GetOperatorPerformanceReport(
        [FromQuery] DateTime fromDate, 
        [FromQuery] DateTime toDate,
        [FromQuery] int? operatorId = null)
    {
        var result = await _reportService.GetOperatorPerformanceReportAsync(fromDate, toDate, operatorId);
        return Ok(result);
    }

    /// <summary>
    /// Get vehicle count report
    /// </summary>
    [HttpGet("vehicle-count")]
    [Authorize(Roles = "SuperAdmin,Admin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<VehicleCountSummaryDto>), 200)]
    public async Task<IActionResult> GetVehicleCountReport(
        [FromQuery] DateTime fromDate, 
        [FromQuery] DateTime toDate,
        [FromQuery] int? zoneId = null)
    {
        var result = await _reportService.GetVehicleCountReportAsync(fromDate, toDate, zoneId);
        return Ok(result);
    }

    /// <summary>
    /// Get occupancy analytics report
    /// </summary>
    [HttpGet("occupancy-analytics")]
    [Authorize(Roles = "SuperAdmin,Admin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<OccupancyAnalyticsReportDto>), 200)]
    public async Task<IActionResult> GetOccupancyAnalytics(
        [FromQuery] DateTime fromDate, 
        [FromQuery] DateTime toDate,
        [FromQuery] int? zoneId = null)
    {
        var result = await _reportService.GetOccupancyAnalyticsAsync(fromDate, toDate, zoneId);
        return Ok(result);
    }

    /// <summary>
    /// Get payment mode report
    /// </summary>
    [HttpGet("payment-mode")]
    [Authorize(Roles = "SuperAdmin,Admin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<PaymentModeSummaryDto>), 200)]
    public async Task<IActionResult> GetPaymentModeReport([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        var result = await _reportService.GetPaymentModeReportAsync(fromDate, toDate);
        return Ok(result);
    }

    /// <summary>
    /// Get vehicle lifecycle report
    /// </summary>
    [HttpGet("vehicle-lifecycle")]
    [Authorize(Roles = "SuperAdmin,Admin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<List<VehicleLifecycleDto>>), 200)]
    public async Task<IActionResult> GetVehicleLifecycleReport(
        [FromQuery] DateTime fromDate, 
        [FromQuery] DateTime toDate,
        [FromQuery] string? vehicleNo = null)
    {
        var result = await _reportService.GetVehicleLifecycleReportAsync(fromDate, toDate, vehicleNo);
        return Ok(result);
    }

    /// <summary>
    /// Get parking duration analysis report
    /// </summary>
    [HttpGet("parking-duration")]
    [Authorize(Roles = "SuperAdmin,Admin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<ParkingDurationReportDto>), 200)]
    public async Task<IActionResult> GetParkingDurationAnalysis(
        [FromQuery] DateTime fromDate, 
        [FromQuery] DateTime toDate,
        [FromQuery] int? zoneId = null)
    {
        var result = await _reportService.GetParkingDurationAnalysisAsync(fromDate, toDate, zoneId);
        return Ok(result);
    }

    /// <summary>
    /// Get peak hour usage report
    /// </summary>
    [HttpGet("peak-hour")]
    [Authorize(Roles = "SuperAdmin,Admin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<PeakHourSummaryDto>), 200)]
    public async Task<IActionResult> GetPeakHourReport(
        [FromQuery] DateTime fromDate, 
        [FromQuery] DateTime toDate,
        [FromQuery] int? zoneId = null)
    {
        var result = await _reportService.GetPeakHourReportAsync(fromDate, toDate, zoneId);
        return Ok(result);
    }

    /// <summary>
    /// Get capacity utilization report
    /// </summary>
    [HttpGet("capacity-utilization")]
    [Authorize(Roles = "SuperAdmin,Admin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<CapacityUtilizationReportDto>), 200)]
    public async Task<IActionResult> GetCapacityUtilizationReport([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        var result = await _reportService.GetCapacityUtilizationReportAsync(fromDate, toDate);
        return Ok(result);
    }

    /// <summary>
    /// Get exception report (overstay, unpaid exits, manual overrides)
    /// </summary>
    [HttpGet("exceptions")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<ExceptionReportSummaryDto>), 200)]
    public async Task<IActionResult> GetExceptionReport([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        var result = await _reportService.GetExceptionReportAsync(fromDate, toDate);
        return Ok(result);
    }
}