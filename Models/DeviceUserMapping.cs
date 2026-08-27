// ==================================================
// ParkingAPI/Models/DeviceUserMapping.cs - SIMPLE
// ==================================================
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("DeviceUserMappings")]
public class DeviceUserMapping : BaseEntity
{
    public int? RefDeviceId { get; set; }
    public int? RefUserId { get; set; }
    
    [ForeignKey(nameof(RefDeviceId))]
    public virtual Device? Device { get; set; }
    
    [ForeignKey(nameof(RefUserId))]
    public virtual User? User { get; set; }
}