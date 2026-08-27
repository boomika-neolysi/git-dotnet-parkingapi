namespace ParkingAPI.DTOs.Device;

public class DeviceListDto
{
    public int Id { get; set; }
    public string? DeviceNo { get; set; }
    public string? DeviceName { get; set; }
    public string? DeviceTypeName { get; set; }
    public string? IpAddress { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}