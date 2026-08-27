// ==================================================
// Interfaces/IAuditLogService.cs
// ==================================================
using ParkingAPI.DTOs.Audit;
using ParkingAPI.DTOs.Common;

namespace ParkingAPI.Interfaces;

public interface IAuditLogService
{
    Task<BaseResponse<AuditLogDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<AuditLogDto>>> GetAllAsync(AuditLogQueryParameters parameters);
    Task<BaseResponse<AuditLogSummaryDto>> GetSummaryAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<BaseResponse<IEnumerable<AuditLogDto>>> GetByEntityAsync(string entityType, int entityId, int? limit = null);
    Task<BaseResponse<IEnumerable<AuditLogDto>>> GetByUserAsync(int userId, int? limit = null);
    Task<BaseResponse<int>> GetCountAsync(DateTime? fromDate = null, DateTime? toDate = null);
}