// ==================================================
// DTOs/Audit/AuditLogDto.cs 
// ==================================================
using ParkingAPI.DTOs.Common;  

namespace ParkingAPI.DTOs.Audit;

public class AuditLogDto
{
    public int Id { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string? EntityName { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? ChangedFields { get; set; }
    public int? PerformedByUserId { get; set; }
    public string? PerformedByUserName { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime Timestamp { get; set; }
}

public class AuditLogSummaryDto
{
    public int TotalEntries { get; set; }
    public Dictionary<string, int> ActionsByType { get; set; } = new();
    public Dictionary<string, int> EntitiesByType { get; set; } = new();
    public Dictionary<string, int> ActionsByUser { get; set; } = new();
    public List<AuditLogDto> RecentActivities { get; set; } = new();
}

public class AuditLogQueryParameters : QueryParameters
{
    public string? EntityType { get; set; }
    public string? Action { get; set; }
    public int? UserId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? EntityId { get; set; }
}