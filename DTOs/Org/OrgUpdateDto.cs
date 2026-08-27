using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Http;

namespace ParkingAPI.DTOs.Org;

public class OrgUpdateDto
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
    
    [StringLength(50)]
    public string? Status { get; set; }
    
    public string? Logo { get; set; }  // Existing logo path (for reference)
    public IFormFile? LogoFile { get; set; }  // New logo file to upload
    
    public bool? IsActive { get; set; }
    
    // Foreign keys
    public int? RefLocationId { get; set; }
    public int? RefHoldingId { get; set; }
    public int? RefRlPlanTypeId { get; set; }
}