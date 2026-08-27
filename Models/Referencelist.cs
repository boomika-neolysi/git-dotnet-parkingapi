// ==================================================
// ParkingAPI/Models/Referencelist.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("ReferenceLists")]
public class Referencelist : BaseEntity
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public int? RefReferenceId { get; set; }
    
    // Navigation properties - NO AUDIT NAVIGATION
    [ForeignKey(nameof(RefReferenceId))]
    public virtual Reference? ParentReference { get; set; }
    
    public virtual ICollection<Referencelist> Children { get; set; } = new List<Referencelist>();
    
    // Inverse navigation properties
    public virtual ICollection<Org> OrgsWithPlanType { get; set; } = new List<Org>();
    public virtual ICollection<Device> DevicesWithType { get; set; } = new List<Device>();
    public virtual ICollection<ParkingZoneCapacity> ParkingZoneCapacitiesWithVehicleType { get; set; } = new List<ParkingZoneCapacity>();
    public virtual ICollection<ParkingZoneMaster> ParkingZoneMastersWithPaymentType { get; set; } = new List<ParkingZoneMaster>();
    public virtual ICollection<ParkingZoneMaster> ParkingZoneMastersWithTariffType { get; set; } = new List<ParkingZoneMaster>();
    public virtual ICollection<Payment> PaymentsWithMode { get; set; } = new List<Payment>();
    public virtual ICollection<PaymentAdjustment> PaymentAdjustmentsWithMode { get; set; } = new List<PaymentAdjustment>();
    public virtual ICollection<Tariff> TariffsWithVehicleType { get; set; } = new List<Tariff>();
    public virtual ICollection<Ticket> TicketsWithModeOfBill { get; set; } = new List<Ticket>();
    public virtual ICollection<Ticket> TicketsWithExemptedType { get; set; } = new List<Ticket>();
    public virtual ICollection<VehicleMaster> VehicleMastersWithType { get; set; } = new List<VehicleMaster>();
}