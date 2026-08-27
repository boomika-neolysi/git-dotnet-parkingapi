using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Referencelist;

public class ReferencelistUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    [StringLength(200)]
    public string? Name { get; set; }
    
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
    
    // Foreign keys
    public int? RefReferenceId { get; set; }
}