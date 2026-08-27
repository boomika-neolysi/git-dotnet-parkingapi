using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Holding;

public class HoldingCreateDto
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [Phone]
    [StringLength(20)]
    public string? Mobile { get; set; }
    
    [EmailAddress]
    [StringLength(200)]
    public string? Email { get; set; }
    
    public string? Description { get; set; }
    
    // Foreign keys
    public int? RefLocationId { get; set; }
}