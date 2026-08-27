using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Reference;

public class ReferenceCreateDto
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
}