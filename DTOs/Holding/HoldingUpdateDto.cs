using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Holding;

public class HoldingUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    [StringLength(200)]
    public string? Name { get; set; }
    
    [Phone]
    [StringLength(20)]
    public string? Mobile { get; set; }
    
    [EmailAddress]
    [StringLength(200)]
    public string? Email { get; set; }
    
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
    
    // Foreign keys
    public int? RefLocationId { get; set; }
}