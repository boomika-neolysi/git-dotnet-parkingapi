using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Role;

public class RoleUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    [StringLength(100)]
    public string? RoleName { get; set; }
    
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
}