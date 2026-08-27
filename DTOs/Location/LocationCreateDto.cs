using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Location;

public class LocationCreateDto
{
    [Required]
    [StringLength(500)]
    public string Address1 { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Address2 { get; set; }
    
    [StringLength(500)]
    public string? Address3 { get; set; }
    
    [StringLength(500)]
    public string? Address4 { get; set; }
}