namespace ParkingAPI.DTOs.User;

public class UserResponseDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MobileNo { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public UserOrgDto? Org { get; set; }
    public UserHoldingDto? Holding { get; set; }
    public UserCreatedByDto? CreatedByUser { get; set; }
    public UserModifiedByDto? ModifiedByUser { get; set; }
    
    // Collections
    public List<UserRoleDto> Roles { get; set; } = new();
    public List<UserParkingZoneDto> ParkingZones { get; set; } = new();
    public List<UserDeviceDto> Devices { get; set; } = new();
}

public class UserOrgDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}

public class UserHoldingDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}

public class UserCreatedByDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class UserModifiedByDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class UserRoleDto
{
    public int Id { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UserParkingZoneDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}

public class UserDeviceDto
{
    public int Id { get; set; }
    public string? DeviceNo { get; set; }
    public string? DeviceName { get; set; }
    public string? IpAddress { get; set; }
}