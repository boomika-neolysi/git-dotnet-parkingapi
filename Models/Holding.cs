// ==================================================
// ParkingAPI/Models/Holding.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("Holdings")]
public class Holding : BaseEntity
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public int? RefLocationId { get; set; }
    
    [Phone]
    [StringLength(20)]
    public string? Mobile { get; set; }
    
    [EmailAddress]
    [StringLength(200)]
    public string? Email { get; set; }
    
    public string? Description { get; set; }
    
    // Navigation properties - NO AUDIT NAVIGATION
    [ForeignKey(nameof(RefLocationId))]
    public virtual Location? Location { get; set; }
    
    // Collections
    public virtual ICollection<Org> Orgs { get; set; } = new List<Org>();
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public virtual ICollection<ParkingZoneMaster> ParkingZoneMasters { get; set; } = new List<ParkingZoneMaster>();
    public virtual ICollection<Tariff> Tariffs { get; set; } = new List<Tariff>();
}