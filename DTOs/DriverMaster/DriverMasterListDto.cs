namespace ParkingAPI.DTOs.DriverMaster;

public class DriverMasterListDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string PhoneNo1 { get; set; } = string.Empty;
    public string? PhoneNo2 { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}