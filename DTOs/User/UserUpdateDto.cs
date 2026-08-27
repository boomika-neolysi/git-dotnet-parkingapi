using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.User;

public class UserUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    [StringLength(100, MinimumLength = 3)]
    public string? UserName { get; set; }
    
    [StringLength(100, MinimumLength = 6)]
    public string? Password { get; set; }
    
    [EmailAddress]
    [StringLength(200)]
    public string? Email { get; set; }
    
    [Phone]
    [StringLength(20)]
    public string? MobileNo { get; set; }
    
    public string? Comments { get; set; }
    public bool? IsActive { get; set; }
    
    // Foreign keys
    public int? RefOrgId { get; set; }
    public int? RefHoldingId { get; set; }
    
    // Role assignments
    public List<int> RoleIds { get; set; } = new();
    
    // Parking zone assignments
    public List<int> ParkingZoneIds { get; set; } = new();
}