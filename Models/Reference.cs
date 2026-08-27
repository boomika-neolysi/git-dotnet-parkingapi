// ==================================================
// ParkingAPI/Models/Reference.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("References")]
public class Reference : BaseEntity
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    // NO AUDIT NAVIGATION
    
    public virtual ICollection<Referencelist> ReferenceLists { get; set; } = new List<Referencelist>();
}