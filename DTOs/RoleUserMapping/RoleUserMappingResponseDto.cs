namespace ParkingAPI.DTOs.RoleUserMapping;

public class RoleUserMappingResponseDto
{
    public int Id { get; set; }
    public int? RefRoleId { get; set; }
    public int? RefUserId { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public RoleUserMappingRoleDto? Role { get; set; }
    public RoleUserMappingUserDto? User { get; set; }
    public RoleUserMappingUserDto? CreatedByUser { get; set; }
    public RoleUserMappingUserDto? ModifiedByUser { get; set; }
}

public class RoleUserMappingRoleDto
{
    public int Id { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class RoleUserMappingUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}