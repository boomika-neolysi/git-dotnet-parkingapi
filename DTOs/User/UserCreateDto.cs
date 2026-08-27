using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.User;

public class UserCreateDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string UserName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [Phone]
    [StringLength(20)]
    public string MobileNo { get; set; } = string.Empty;
    
    public string? Comments { get; set; }
    
    // Foreign keys
    public int? RefOrgId { get; set; }
    public int? RefHoldingId { get; set; }
    
    // Role assignments
    public List<int> RoleIds { get; set; } = new();
    
    // Parking zone assignments
    public List<int> ParkingZoneIds { get; set; } = new();
}