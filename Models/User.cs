using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("Users")]
public class User : BaseEntity
{
    [Required]
    [StringLength(100)]
    public string UserName { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    [Required]
    public string PasswordSalt { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [Phone]
    [StringLength(20)]
    public string MobileNo { get; set; } = string.Empty;
    
    public string? Comments { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    public string? NotificationId { get; set; }
    
    // Navigation properties
    [ForeignKey(nameof(RefOrgId))]
    public virtual Org? Org { get; set; }
    
    [ForeignKey(nameof(RefHoldingId))]
    public virtual Holding? Holding { get; set; }
    
    // Audit navigation - who created/modified this user
    [ForeignKey(nameof(RefCreatedBy))]
    public virtual User? CreatedByUser { get; set; }
    
    [ForeignKey(nameof(RefModifiedBy))]
    public virtual User? ModifiedByUser { get; set; }
    
    // Many-to-many relationships
    public virtual ICollection<RoleUserMapping> RoleUserMappings { get; set; } = new List<RoleUserMapping>();
    public virtual ICollection<UserParkingZoneMapping> UserParkingZoneMappings { get; set; } = new List<UserParkingZoneMapping>();
    public virtual ICollection<DeviceUserMapping> DeviceUserMappings { get; set; } = new List<DeviceUserMapping>();
}