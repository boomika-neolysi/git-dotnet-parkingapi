// ==================================================
// Models/AuditLog.cs 
// ==================================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("AuditLogs")]
public class AuditLog
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string EntityType { get; set; } = string.Empty;
    
    [Required]
    public int EntityId { get; set; }
    
    [StringLength(500)]
    public string? EntityName { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Action { get; set; } = string.Empty; // CREATE, UPDATE, DELETE, RESTORE, LOGIN, LOGOUT
    
    [Column(TypeName = "json")]
    public string? OldValues { get; set; }
    
    [Column(TypeName = "json")]
    public string? NewValues { get; set; }
    
    [StringLength(500)]
    public string? ChangedFields { get; set; }
    
    public int? PerformedByUserId { get; set; }
    
    [StringLength(100)]
    public string? PerformedByUserName { get; set; }
    
    [StringLength(50)]
    public string? IpAddress { get; set; }
    
    [StringLength(500)]
    public string? UserAgent { get; set; }
    
    public DateTime Timestamp { get; set; }
    
    [ForeignKey(nameof(PerformedByUserId))]
    public virtual User? PerformedByUser { get; set; }
}