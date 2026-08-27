// ==================================================
// ParkingAPI/Models/Ticket.cs - SIMPLE
// ==================================================
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("Tickets")]
public class Ticket : BaseEntity
{
    public DateTime? InTime { get; set; }
    public DateTime? OutTime { get; set; }
    public bool IsAdjusted { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? FeeAmount { get; set; }
    
    public bool IsExempted { get; set; }
    public int? RefRlmodeOfBillId { get; set; }
    public int? RefRlexemptedTypeId { get; set; }
    public string? Description { get; set; }
    
    [StringLength(50)]
    public string? TicketNo { get; set; }
    
    public int? PrintCount { get; set; }
    
    [Required]
    public int RefVehicleMasterId { get; set; }
    
    public int? RefParkingZoneMasterId { get; set; }
    
    [StringLength(50)]
    public string? Status { get; set; }
    
    public int? RefTariffId { get; set; }
    public int? RefDriverMasterId { get; set; }
    
    // Navigation properties - NO AUDIT NAVIGATION
    [ForeignKey(nameof(RefVehicleMasterId))]
    public virtual VehicleMaster VehicleMaster { get; set; } = null!;
    
    [ForeignKey(nameof(RefParkingZoneMasterId))]
    public virtual ParkingZoneMaster? ParkingZoneMaster { get; set; }
    
    [ForeignKey(nameof(RefTariffId))]
    public virtual Tariff? Tariff { get; set; }
    
    [ForeignKey(nameof(RefDriverMasterId))]
    public virtual DriverMaster? DriverMaster { get; set; }
    
    [ForeignKey(nameof(RefRlmodeOfBillId))]
    public virtual Referencelist? ModeOfBill { get; set; }
    
    [ForeignKey(nameof(RefRlexemptedTypeId))]
    public virtual Referencelist? ExemptedType { get; set; }
    
    [ForeignKey(nameof(RefOrgId))]
    public virtual Org? Org { get; set; }
    
    [ForeignKey(nameof(RefHoldingId))]
    public virtual Holding? Holding { get; set; }
    
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public virtual ICollection<PaymentAdjustment> PaymentAdjustments { get; set; } = new List<PaymentAdjustment>();
    public virtual ICollection<Refund> Refunds { get; set; } = new List<Refund>();
}