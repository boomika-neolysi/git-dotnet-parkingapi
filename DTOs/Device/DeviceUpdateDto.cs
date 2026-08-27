using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Device;

public class DeviceUpdateDto
{
    [Required]
    public int Id { get; set; }
    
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
    public bool? IsActive { get; set; }
}