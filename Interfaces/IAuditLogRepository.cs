// ==================================================
// Interfaces/IAuditLogRepository.cs
// ==================================================
using ParkingAPI.DTOs.Audit;
using ParkingAPI.DTOs.Common;
using ParkingAPI.Models;

namespace ParkingAPI.Interfaces;

public interface IAuditLogRepository
{
    Task LogAsync(AuditLog auditLog);
    Task<AuditLog?> GetByIdAsync(int id);
    Task<PaginatedResult<AuditLogDto>> GetPagedAsync(AuditLogQueryParameters parameters);
    Task<AuditLogSummaryDto> GetSummaryAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<IEnumerable<AuditLogDto>> GetByEntityAsync(string entityType, int entityId, int? limit = null);
    Task<IEnumerable<AuditLogDto>> GetByUserAsync(int userId, int? limit = null);
    Task<int> GetCountAsync(DateTime? fromDate = null, DateTime? toDate = null);
}