// ==================================================
// Services/AuditLogService.cs 
// ==================================================
using ParkingAPI.DTOs.Audit;
using ParkingAPI.DTOs.Common;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly ILogger<AuditLogService> _logger;

    public AuditLogService(IAuditLogRepository auditLogRepository, ILogger<AuditLogService> logger)
    {
        _auditLogRepository = auditLogRepository;
        _logger = logger;
    }

    public async Task<BaseResponse<AuditLogDto>> GetByIdAsync(int id)
    {
        var auditLog = await _auditLogRepository.GetByIdAsync(id);
        if (auditLog == null)
            return BaseResponse<AuditLogDto>.Fail($"Audit log with ID {id} not found.");

        var dto = new AuditLogDto
        {
            Id = auditLog.Id,
            EntityType = auditLog.EntityType,
            EntityId = auditLog.EntityId,
            EntityName = auditLog.EntityName,
            Action = auditLog.Action,
            OldValues = auditLog.OldValues,
            NewValues = auditLog.NewValues,
            ChangedFields = auditLog.ChangedFields,
            PerformedByUserId = auditLog.PerformedByUserId,
            PerformedByUserName = auditLog.PerformedByUser?.UserName,
            IpAddress = auditLog.IpAddress,
            UserAgent = auditLog.UserAgent,
            Timestamp = auditLog.Timestamp
        };

        return BaseResponse<AuditLogDto>.Ok(dto);
    }

    public async Task<BaseResponse<PaginatedResult<AuditLogDto>>> GetAllAsync(AuditLogQueryParameters parameters)
    {
        var result = await _auditLogRepository.GetPagedAsync(parameters);
        return BaseResponse<PaginatedResult<AuditLogDto>>.Ok(result);
    }

    public async Task<BaseResponse<AuditLogSummaryDto>> GetSummaryAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var summary = await _auditLogRepository.GetSummaryAsync(fromDate, toDate);
        return BaseResponse<AuditLogSummaryDto>.Ok(summary);
    }

    public async Task<BaseResponse<IEnumerable<AuditLogDto>>> GetByEntityAsync(string entityType, int entityId, int? limit = null)
    {
        var logs = await _auditLogRepository.GetByEntityAsync(entityType, entityId, limit);
        return BaseResponse<IEnumerable<AuditLogDto>>.Ok(logs);
    }

    public async Task<BaseResponse<IEnumerable<AuditLogDto>>> GetByUserAsync(int userId, int? limit = null)
    {
        var logs = await _auditLogRepository.GetByUserAsync(userId, limit);
        return BaseResponse<IEnumerable<AuditLogDto>>.Ok(logs);
    }

    public async Task<BaseResponse<int>> GetCountAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var count = await _auditLogRepository.GetCountAsync(fromDate, toDate);
        return BaseResponse<int>.Ok(count);
    }
}