// ==================================================
// Controllers/AuditLogController.cs 
// ==================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Audit;
using ParkingAPI.DTOs.Common;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class AuditLogController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;
    private readonly ILogger<AuditLogController> _logger;

    public AuditLogController(IAuditLogService auditLogService, ILogger<AuditLogController> logger)
    {
        _auditLogService = auditLogService;
        _logger = logger;
    }

    /// <summary>
    /// Get all audit logs with pagination and filtering
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<PaginatedResult<AuditLogDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] AuditLogQueryParameters parameters)
    {
        var result = await _auditLogService.GetAllAsync(parameters);
        return Ok(result);
    }

    /// <summary>
    /// Get audit log by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<AuditLogDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _auditLogService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Get audit log summary/dashboard
    /// </summary>
    [HttpGet("summary")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<AuditLogSummaryDto>), 200)]
    public async Task<IActionResult> GetSummary([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var result = await _auditLogService.GetSummaryAsync(fromDate, toDate);
        return Ok(result);
    }

    /// <summary>
    /// Get audit logs for a specific entity
    /// </summary>
    [HttpGet("by-entity")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<IEnumerable<AuditLogDto>>), 200)]
    public async Task<IActionResult> GetByEntity([FromQuery] string entityType, [FromQuery] int entityId, [FromQuery] int? limit = null)
    {
        var result = await _auditLogService.GetByEntityAsync(entityType, entityId, limit);
        return Ok(result);
    }

    /// <summary>
    /// Get audit logs for a specific user
    /// </summary>
    [HttpGet("by-user/{userId}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<IEnumerable<AuditLogDto>>), 200)]
    public async Task<IActionResult> GetByUser(int userId, [FromQuery] int? limit = null)
    {
        var result = await _auditLogService.GetByUserAsync(userId, limit);
        return Ok(result);
    }

    /// <summary>
    /// Get audit log count
    /// </summary>
    [HttpGet("count")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ProducesResponseType(typeof(BaseResponse<int>), 200)]
    public async Task<IActionResult> GetCount([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var result = await _auditLogService.GetCountAsync(fromDate, toDate);
        return Ok(result);
    }
}