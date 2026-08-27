// ==================================================
// ParkingAPI/Controllers/UserController.cs - COMPLETE FIXED VERSION
// ==================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.User;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UserController> _logger;

    public UserController(IUserService userService, ILogger<UserController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Get all users with pagination, filtering, and search
    /// Returns FULL user details with all navigation properties
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<PaginatedResult<UserResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
    {
        var result = await _userService.GetAllAsync(parameters);
        return Ok(result);
    }

    /// <summary>
    /// Get user by ID with FULL navigation properties
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<UserResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _userService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Get detailed user information including audit trails and all related data
    /// </summary>
    [HttpGet("{id}/detail")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<UserDetailDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetDetail(int id)
    {
        var result = await _userService.GetDetailByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Create a new user - Auto sets CreatedBy to current user
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<UserResponseDto>), 201)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    [ProducesResponseType(typeof(BaseResponse<object>), 401)]
    public async Task<IActionResult> Create([FromBody] UserCreateDto createDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(BaseResponse<object>.Fail("Invalid request", 
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
        
        var result = await _userService.CreateAsync(createDto);
        if (!result.Success)
            return BadRequest(result);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
    }

    /// <summary>
    /// Update an existing user - Auto sets ModifiedBy to current user
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<UserResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDto updateDto)
    {
        if (id != updateDto.Id)
            return BadRequest(BaseResponse<object>.Fail("ID mismatch"));
        
        var result = await _userService.UpdateAsync(updateDto);
        if (!result.Success && result.Message.Contains("not found"))
            return NotFound(result);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    /// <summary>
    /// Soft delete a user - Sets IsDeleted=true and IsActive=false
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _userService.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Restore a soft-deleted user - Sets IsDeleted=false and IsActive=true
    /// </summary>
    [HttpPost("{id}/restore")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _userService.RestoreAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Bulk soft delete users
    /// </summary>
    [HttpPost("bulk-delete")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkDelete([FromBody] List<int> ids)
    {
        var result = await _userService.BulkDeleteAsync(ids);
        return Ok(result);
    }

    /// <summary>
    /// Bulk restore users
    /// </summary>
    [HttpPost("bulk-restore")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkRestore([FromBody] List<int> ids)
    {
        var result = await _userService.BulkRestoreAsync(ids);
        return Ok(result);
    }
}