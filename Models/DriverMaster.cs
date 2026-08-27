// ==================================================
// ParkingAPI/Models/DriverMaster.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("DriverMasters")]
public class DriverMaster : BaseEntity
{
    [StringLength(200)]
    public string? Name { get; set; }
    
    [Required]
    [Phone]
    [StringLength(20)]
    public string PhoneNo1 { get; set; } = string.Empty;
    
    [Phone]
    [StringLength(20)]
    public string? PhoneNo2 { get; set; }
    
    public string? Description { get; set; }
    
    // NO AUDIT NAVIGATION
    
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}