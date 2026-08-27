// ==================================================
// ParkingAPI/Models/Location.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("Locations")]
public class Location : BaseEntity
{
    [Required]
    [StringLength(500)]
    public string Address1 { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Address2 { get; set; }
    
    [StringLength(500)]
    public string? Address3 { get; set; }
    
    [StringLength(500)]
    public string? Address4 { get; set; }
    
    // NO AUDIT NAVIGATION
    
    // Collections
    public virtual ICollection<Org> Orgs { get; set; } = new List<Org>();
    public virtual ICollection<ParkingZoneMaster> ParkingZoneMasters { get; set; } = new List<ParkingZoneMaster>();
    public virtual ICollection<Holding> Holdings { get; set; } = new List<Holding>();
}