using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Referencelist;

public class ReferencelistCreateDto
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    // Foreign keys
    public int? RefReferenceId { get; set; }
}