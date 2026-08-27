using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Role;

public class RoleCreateDto
{
    [Required]
    [StringLength(100)]
    public string RoleName { get; set; } = string.Empty;
    
    public string? Description { get; set; }
}