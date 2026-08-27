using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.DriverMaster;

public class DriverMasterCreateDto
{
    [StringLength(200)]
    public string? Name { get; set; }
    
    [Required]
    [Phone]
    [StringLength(20)]
    public string PhoneNo1 { get; set; } = string.Empty;
    
    [Phone]
    [StringLength(20)]
    public string? PhoneNo2 { get; set; }
    
    public string? Description { get; set; }
}