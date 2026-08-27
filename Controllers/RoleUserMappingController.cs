using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.RoleUserMapping;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Controllers;

/// <summary>
/// Controller for managing user-role assignments
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class RoleUserMappingController : ControllerBase
{
    private readonly IRoleUserMappingService _mappingService;

    public RoleUserMappingController(IRoleUserMappingService mappingService)
    {
        _mappingService = mappingService;
    }

    /// <summary>
    /// Get all role-user mappings with pagination and filtering
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<PaginatedResult<RoleUserMappingResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
    {
        var result = await _mappingService.GetAllAsync(parameters);
        return Ok(result);
    }

    /// <summary>
    /// Get role-user mapping by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<RoleUserMappingResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mappingService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Assign a role to a user
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<RoleUserMappingResponseDto>), 201)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    public async Task<IActionResult> Create([FromQuery] int userId, [FromQuery] int roleId)
    {
        var result = await _mappingService.CreateAsync(userId, roleId);
        if (!result.Success)
            return BadRequest(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
    }

/// <summary>
/// Update a role-user mapping (change role or user)
/// </summary>
[HttpPut("{id}")]
[Authorize(Roles = "SuperAdmin,Admin")]
[ProducesResponseType(typeof(BaseResponse<RoleUserMappingResponseDto>), 200)]
[ProducesResponseType(typeof(BaseResponse<object>), 400)]
[ProducesResponseType(typeof(BaseResponse<object>), 404)]
public async Task<IActionResult> Update(int id, [FromQuery] int userId, [FromQuery] int roleId)
{
    var result = await _mappingService.UpdateAsync(id, userId, roleId);
    if (!result.Success)
    {
        if (result.Message.Contains("not found"))
            return NotFound(result);
        return BadRequest(result);
    }
    return Ok(result);
}

    /// <summary>
    /// Remove a role from a user (soft delete)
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
    /// Restore a soft-deleted role-user mapping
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
    /// Bulk delete role-user mappings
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
    /// Bulk restore role-user mappings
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