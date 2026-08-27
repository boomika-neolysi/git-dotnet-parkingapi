// ==================================================
// ParkingAPI/Models/Device.cs - REMOVED AUDIT NAVIGATION
// ==================================================
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

[Table("Devices")]
public class Device : BaseEntity
{
    [StringLength(100)]
    public string? DeviceNo { get; set; }
    
    [StringLength(200)]
    public string? DeviceName { get; set; }
    
    [StringLength(100)]
    public string? Brand { get; set; }
    
    [StringLength(50)]
    public string? IpAddress { get; set; }
    
    [StringLength(50)]
    public string? PaperSize { get; set; }
    
    public int? RefRldeviceTypeId { get; set; }
    public string? Description { get; set; }
    
    // Navigation properties - NO AUDIT NAVIGATION
    [ForeignKey(nameof(RefRldeviceTypeId))]
    public virtual Referencelist? DeviceType { get; set; }
    
    public virtual ICollection<DeviceUserMapping> DeviceUserMappings { get; set; } = new List<DeviceUserMapping>();
}