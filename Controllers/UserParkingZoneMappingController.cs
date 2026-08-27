using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.UserParkingZoneMapping;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Controllers;

/// <summary>
/// Controller for managing user-parking zone assignments
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class UserParkingZoneMappingController : ControllerBase
{
    private readonly IUserParkingZoneMappingService _mappingService;

    public UserParkingZoneMappingController(IUserParkingZoneMappingService mappingService)
    {
        _mappingService = mappingService;
    }

    /// <summary>
    /// Get all user-parking zone mappings with pagination and filtering
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<PaginatedResult<UserParkingZoneMappingResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
    {
        var result = await _mappingService.GetAllAsync(parameters);
        return Ok(result);
    }

    /// <summary>
    /// Get user-parking zone mapping by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<UserParkingZoneMappingResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mappingService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Get all mappings for a specific user
    /// </summary>
    [HttpGet("by-user/{userId}")]
    [Authorize(Roles = "SuperAdmin,Admin,Operator")]
    [ProducesResponseType(typeof(BaseResponse<IEnumerable<UserParkingZoneMappingResponseDto>>), 200)]
    public async Task<IActionResult> GetByUserId(int userId, [FromQuery] bool includeDeleted = false)
    {
        var result = await _mappingService.GetByUserIdAsync(userId, includeDeleted);
        return Ok(result);
    }

    /// <summary>
    /// Get all mappings for a specific parking zone
    /// </summary>
    [HttpGet("by-zone/{zoneId}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<IEnumerable<UserParkingZoneMappingResponseDto>>), 200)]
    public async Task<IActionResult> GetByZoneId(int zoneId, [FromQuery] bool includeDeleted = false)
    {
        var result = await _mappingService.GetByZoneIdAsync(zoneId, includeDeleted);
        return Ok(result);
    }

    /// <summary>
    /// Assign a parking zone to a user
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<UserParkingZoneMappingResponseDto>), 201)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    public async Task<IActionResult> Create([FromQuery] int userId, [FromQuery] int zoneId)
    {
        var result = await _mappingService.CreateAsync(userId, zoneId);
        if (!result.Success)
            return BadRequest(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
    }

    /// <summary>
    /// Remove a parking zone from a user (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mappingService.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

/// <summary>
/// Update a user-parking zone mapping (change user or zone)
/// </summary>
[HttpPut("{id}")]
[Authorize(Roles = "SuperAdmin,Admin")]
[ProducesResponseType(typeof(BaseResponse<UserParkingZoneMappingResponseDto>), 200)]
[ProducesResponseType(typeof(BaseResponse<object>), 400)]
[ProducesResponseType(typeof(BaseResponse<object>), 404)]
public async Task<IActionResult> Update(int id, [FromQuery] int userId, [FromQuery] int zoneId)
{
    var result = await _mappingService.UpdateAsync(id, userId, zoneId);
    if (!result.Success)
    {
        if (result.Message.Contains("not found"))
            return NotFound(result);
        return BadRequest(result);
    }
    return Ok(result);
}

    /// <summary>
    /// Restore a soft-deleted user-parking zone mapping
    /// </summary>
    [HttpPost("{id}/restore")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _mappingService.RestoreAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Bulk delete user-parking zone mappings
    /// </summary>
    [HttpPost("bulk-delete")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkDelete([FromBody] List<int> ids)
    {
        var result = await _mappingService.BulkDeleteAsync(ids);
        return Ok(result);
    }

    /// <summary>
    /// Bulk restore user-parking zone mappings
    /// </summary>
    [HttpPost("bulk-restore")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkRestore([FromBody] List<int> ids)
    {
        var result = await _mappingService.BulkRestoreAsync(ids);
        return Ok(result);
    }
}