using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Location;

public class LocationUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    [StringLength(500)]
    public string? Address1 { get; set; }
    
    [StringLength(500)]
    public string? Address2 { get; set; }
    
    [StringLength(500)]
    public string? Address3 { get; set; }
    
    [StringLength(500)]
    public string? Address4 { get; set; }
    public bool? IsActive { get; set; }
}