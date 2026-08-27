using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.DriverMaster;

public class DriverMasterUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    [StringLength(200)]
    public string? Name { get; set; }
    
    [Phone]
    [StringLength(20)]
    public string? PhoneNo1 { get; set; }
    
    [Phone]
    [StringLength(20)]
    public string? PhoneNo2 { get; set; }
    
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
}