namespace ParkingAPI.DTOs.DeviceUserMapping;

public class DeviceUserMappingResponseDto
{
    public int Id { get; set; }
    public int? RefDeviceId { get; set; }
    public int? RefUserId { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public DeviceUserMappingDeviceDto? Device { get; set; }
    public DeviceUserMappingUserDto? User { get; set; }
    public DeviceUserMappingUserDto? CreatedByUser { get; set; }
    public DeviceUserMappingUserDto? ModifiedByUser { get; set; }
}

public class DeviceUserMappingDeviceDto
{
    public int Id { get; set; }
    public string? DeviceNo { get; set; }
    public string? DeviceName { get; set; }
    public string? IpAddress { get; set; }
}

public class DeviceUserMappingUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}