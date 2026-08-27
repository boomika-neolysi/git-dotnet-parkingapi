// ==================================================
// ParkingAPI/Models/UserParkingZoneMapping.cs - SIMPLE
// ==================================================
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("UserParkingZoneMappings")]
public class UserParkingZoneMapping : BaseEntity
{
    public int? RefParkingZoneMasterId { get; set; }
    public int? RefUserId { get; set; }
    
    [ForeignKey(nameof(RefParkingZoneMasterId))]
    public virtual ParkingZoneMaster? ParkingZoneMaster { get; set; }
    
    [ForeignKey(nameof(RefUserId))]
    public virtual User? User { get; set; }
}