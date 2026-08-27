// ==================================================
// ParkingAPI/Models/RoleUserMapping.cs - SIMPLE
// ==================================================
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("RoleUserMappings")]
public class RoleUserMapping : BaseEntity
{
    public int? RefRoleId { get; set; }
    
    [ForeignKey(nameof(RefRoleId))]
    public virtual Role? Role { get; set; }
    
    public int? RefUserId { get; set; }
    
    [ForeignKey(nameof(RefUserId))]
    public virtual User? User { get; set; }
}