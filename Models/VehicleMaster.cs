// ==================================================
// ParkingAPI/Models/VehicleMaster.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("VehicleMasters")]
public class VehicleMaster : BaseEntity
{
    [StringLength(50)]
    public string? VehicleNo { get; set; }
    
    [StringLength(200)]
    public string? VehicleDesc { get; set; }
    
    public int? RefRlvehicleTypeId { get; set; }
    
    // Navigation properties - NO AUDIT NAVIGATION
    [ForeignKey(nameof(RefRlvehicleTypeId))]
    public virtual Referencelist? VehicleType { get; set; }
    
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}