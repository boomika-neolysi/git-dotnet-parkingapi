using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Reference;

public class ReferenceUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    [StringLength(200)]
    public string? Name { get; set; }
    
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
}