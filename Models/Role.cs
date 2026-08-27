// ==================================================
// ParkingAPI/Models/Role.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("Roles")]
public class Role : BaseEntity
{
    [Required]
    [StringLength(100)]
    public string RoleName { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    // NO AUDIT NAVIGATION
    
    public virtual ICollection<RoleUserMapping> RoleUserMappings { get; set; } = new List<RoleUserMapping>();
}