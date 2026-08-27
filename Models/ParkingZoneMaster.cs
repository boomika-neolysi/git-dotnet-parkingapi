// ==================================================
// ParkingAPI/Models/ParkingZoneMaster.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("ParkingZoneMasters")]
public class ParkingZoneMaster : BaseEntity
{
    [StringLength(200)]
    public string? Name { get; set; }
    
    public string? Description { get; set; }
    
    public int? RefLocationId { get; set; }
    public int? RefRlPaymentTypeId { get; set; }
    public int? RefRlTariffTypeId { get; set; }
    
    // Navigation properties - NO AUDIT NAVIGATION
    [ForeignKey(nameof(RefLocationId))]
    public virtual Location? Location { get; set; }
    
    [ForeignKey(nameof(RefRlPaymentTypeId))]
    public virtual Referencelist? PaymentType { get; set; }
    
    [ForeignKey(nameof(RefRlTariffTypeId))]
    public virtual Referencelist? TariffType { get; set; }
    
    // Collections
    public virtual ICollection<ParkingZoneCapacity> Capacities { get; set; } = new List<ParkingZoneCapacity>();
    public virtual ICollection<Tariff> Tariffs { get; set; } = new List<Tariff>();
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public virtual ICollection<UserParkingZoneMapping> UserMappings { get; set; } = new List<UserParkingZoneMapping>();
}