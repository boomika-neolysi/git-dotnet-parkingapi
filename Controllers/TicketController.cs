// ==================================================
// Controllers/TicketController.cs 
// ==================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Ticket;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class TicketController : ControllerBase
{
    private readonly ITicketService _service;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<TicketController> _logger;

    public TicketController(
        ITicketService service, 
        IHttpContextAccessor httpContextAccessor,
        ILogger<TicketController> logger)
    {
        _service = service;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("userId") ?? 
                          _httpContextAccessor.HttpContext?.User?.FindFirst("sub");
        
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            throw new UnauthorizedAccessException("User ID not found in token");
        
        return userId;
    }

    #region Entry/Exit Endpoints

    [HttpPost("entry")]
    [Authorize(Roles = "Admin,Operator,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<EntryTicketResponseDto>), 201)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    [ProducesResponseType(typeof(BaseResponse<object>), 401)]
    public async Task<IActionResult> EntryTicket([FromBody] EntryTicketRequestDto request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var result = await _service.EntryTicketAsync(request, userId);
            
            if (!result.Success)
                return BadRequest(result);
            
            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new BaseResponse<object> { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in EntryTicket endpoint");
            return StatusCode(500, BaseResponse<object>.Fail("An error occurred while processing entry"));
        }
    }

    [HttpPost("exit")]
    [Authorize(Roles = "Admin,Operator,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<ExitTicketResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    [ProducesResponseType(typeof(BaseResponse<object>), 401)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> ExitTicket([FromBody] ExitTicketRequestDto request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var result = await _service.ExitTicketAsync(request, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                return BadRequest(result);
            }
            
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new BaseResponse<object> { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ExitTicket endpoint for ticket");
            return StatusCode(500, BaseResponse<object>.Fail("An error occurred while processing exit"));
        }
    }

    #endregion

    #region CRUD Endpoints - FULL RESPONSE

    [HttpGet]
    [Authorize(Roles = "Admin,Operator,SuperAdmin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<PaginatedResult<TicketResponseDto>>), 200)]  // CHANGED
    public async Task<IActionResult> GetAll([FromQuery] TicketQueryParameters parameters)
    {
        var result = await _service.GetAllAsync(parameters);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Operator,SuperAdmin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<TicketResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpGet("active")]
    [Authorize(Roles = "Admin,Operator,SuperAdmin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<List<TicketResponseDto>>), 200)]  // CHANGED
    public async Task<IActionResult> GetActiveTickets()
    {
        var result = await _service.GetActiveTicketsAsync();
        return Ok(result);
    }

    [HttpGet("by-vehicle/{vehicleId}")]
    [Authorize(Roles = "Admin,Operator,SuperAdmin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<List<TicketResponseDto>>), 200)]  // CHANGED
    public async Task<IActionResult> GetByVehicleId(int vehicleId, [FromQuery] bool includeDeleted = false)
    {
        var result = await _service.GetByVehicleIdAsync(vehicleId, includeDeleted);
        return Ok(result);
    }

    [HttpGet("by-zone/{zoneId}")]
    [Authorize(Roles = "Admin,Operator,SuperAdmin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<List<TicketResponseDto>>), 200)]  // CHANGED
    public async Task<IActionResult> GetByZoneId(int zoneId, [FromQuery] bool includeDeleted = false)
    {
        var result = await _service.GetByZoneIdAsync(zoneId, includeDeleted);
        return Ok(result);
    }

    [HttpPost("search")]
    [Authorize(Roles = "Admin,Operator,SuperAdmin,Viewer")]
    [ProducesResponseType(typeof(BaseResponse<List<TicketResponseDto>>), 200)]  // CHANGED
    public async Task<IActionResult> SearchTickets([FromBody] TicketSearchDto searchDto, [FromQuery] bool includeDeleted = false)
    {
        var result = await _service.SearchTicketsAsync(searchDto, includeDeleted);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<TicketResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Update(int id, [FromBody] TicketUpdateDto updateDto)
    {
        if (id != updateDto.Id)
            return BadRequest(BaseResponse<object>.Fail("ID mismatch"));
        
        var result = await _service.UpdateAsync(updateDto);
        if (!result.Success && result.Message.Contains("not found"))
            return NotFound(result);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost("{id}/restore")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _service.RestoreAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost("bulk-delete")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkDelete([FromBody] List<int> ids)
    {
        var result = await _service.BulkDeleteAsync(ids);
        return Ok(result);
    }

    [HttpPost("bulk-restore")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkRestore([FromBody] List<int> ids)
    {
        var result = await _service.BulkRestoreAsync(ids);
        return Ok(result);
    }

    #endregion
}