// ==================================================
// ParkingAPI/Models/ParkingZoneCapacity.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("ParkingZoneCapacities")]
public class ParkingZoneCapacity : BaseEntity
{
    [Required]
    public int RefParkingZoneMasterId { get; set; }
    
    public int? RefRlvehicleTypeId { get; set; }
    public int? MaxCapacity { get; set; }
    public string? Description { get; set; }
    
    // Navigation properties - NO AUDIT NAVIGATION
    [ForeignKey(nameof(RefParkingZoneMasterId))]
    public virtual ParkingZoneMaster ParkingZoneMaster { get; set; } = null!;
    
    [ForeignKey(nameof(RefRlvehicleTypeId))]
    public virtual Referencelist? VehicleType { get; set; }
}