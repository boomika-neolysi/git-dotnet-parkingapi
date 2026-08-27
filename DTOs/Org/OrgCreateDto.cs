using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Org;

public class OrgCreateDto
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
    
    [StringLength(50)]
    public string? Status { get; set; }
    
    public string? Logo { get; set; }
    
    // Foreign keys
    public int? RefLocationId { get; set; }
    public int? RefHoldingId { get; set; }
    public int? RefRlPlanTypeId { get; set; }
}