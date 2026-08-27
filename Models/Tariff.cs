// ==================================================
// ParkingAPI/Models/Tariff.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("Tariffs")]
public class Tariff : BaseEntity
{
    public int? RefRlvehicleTypeId { get; set; }
    
    [Required]
    public int FromHour { get; set; }
    
    [Required]
    public int ToHour { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Rate { get; set; }
    
    public bool IsPeakHours { get; set; }
    
    [StringLength(20)]
    public string? DayOfWeek { get; set; }
    
    public int? RefParkingZoneMasterId { get; set; }
    
    // Navigation properties - NO AUDIT NAVIGATION
    [ForeignKey(nameof(RefRlvehicleTypeId))]
    public virtual Referencelist? VehicleType { get; set; }
    
    [ForeignKey(nameof(RefParkingZoneMasterId))]
    public virtual ParkingZoneMaster? ParkingZoneMaster { get; set; }
    
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}