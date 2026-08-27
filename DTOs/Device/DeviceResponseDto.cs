namespace ParkingAPI.DTOs.Device;

public class DeviceResponseDto
{
    public int Id { get; set; }
    public string? DeviceNo { get; set; }
    public string? DeviceName { get; set; }
    public string? Brand { get; set; }
    public string? IpAddress { get; set; }
    public string? PaperSize { get; set; }
    public int? RefRldeviceTypeId { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public DeviceDeviceTypeDto? DeviceType { get; set; }
    public DeviceUserDto? CreatedByUser { get; set; }
    public DeviceUserDto? ModifiedByUser { get; set; }
}

public class DeviceDeviceTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class DeviceUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}