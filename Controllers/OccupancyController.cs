// ==================================================
// Controllers/OccupancyController.cs - NEW FILE
// ==================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Occupancy;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Controllers;

/// <summary>
/// Controller for live occupancy monitoring
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class OccupancyController : ControllerBase
{
    private readonly IOccupancyService _occupancyService;

    public OccupancyController(IOccupancyService occupancyService)
    {
        _occupancyService = occupancyService;
    }

    /// <summary>
    /// Get live occupancy for all parking zones
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin,Operator")]
    [ProducesResponseType(typeof(BaseResponse<LiveOccupancySummaryDto>), 200)]
    public async Task<IActionResult> GetAllOccupancy()
    {
        var result = await _occupancyService.GetAllOccupancyAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get live occupancy for a specific parking zone
    /// </summary>
    [HttpGet("zone/{zoneId}")]
    [Authorize(Roles = "SuperAdmin,Admin,Operator")]
    [ProducesResponseType(typeof(BaseResponse<LiveOccupancyDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetZoneOccupancy(int zoneId)
    {
        var result = await _occupancyService.GetZoneOccupancyAsync(zoneId);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Get live occupancy for multiple parking zones
    /// </summary>
    [HttpPost("zones")]
    [Authorize(Roles = "SuperAdmin,Admin,Operator")]
    [ProducesResponseType(typeof(BaseResponse<List<LiveOccupancyDto>>), 200)]
    public async Task<IActionResult> GetMultipleZonesOccupancy([FromBody] List<int> zoneIds)
    {
        var result = await _occupancyService.GetMultipleZonesOccupancyAsync(zoneIds);
        return Ok(result);
    }

    /// <summary>
    /// Get occupancy breakdown by vehicle type
    /// </summary>
    [HttpGet("by-vehicle-type")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<List<VehicleTypeOccupancyDto>>), 200)]
    public async Task<IActionResult> GetVehicleTypeOccupancy([FromQuery] int? zoneId = null)
    {
        var result = await _occupancyService.GetVehicleTypeOccupancyAsync(zoneId);
        return Ok(result);
    }

    /// <summary>
    /// Get realtime dashboard statistics
    /// </summary>
    [HttpGet("realtime-stats")]
    [Authorize(Roles = "SuperAdmin,Admin,Operator")]
    [ProducesResponseType(typeof(BaseResponse<object>), 200)]
    public async Task<IActionResult> GetRealtimeStats()
    {
        var result = await _occupancyService.GetRealtimeStatsAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get occupancy summary (cached/optimized for dashboard)
    /// </summary>
    [HttpGet("summary")]
    [Authorize(Roles = "SuperAdmin,Admin,Operator")]
    [ProducesResponseType(typeof(BaseResponse<LiveOccupancySummaryDto>), 200)]
    public async Task<IActionResult> GetOccupancySummary()
    {
        var result = await _occupancyService.GetAllOccupancyAsync();
        return Ok(result);
    }
}