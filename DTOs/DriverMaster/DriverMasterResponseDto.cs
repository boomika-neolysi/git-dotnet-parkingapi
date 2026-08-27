namespace ParkingAPI.DTOs.DriverMaster;

public class DriverMasterResponseDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string PhoneNo1 { get; set; } = string.Empty;
    public string? PhoneNo2 { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public DriverMasterUserDto? CreatedByUser { get; set; }
    public DriverMasterUserDto? ModifiedByUser { get; set; }
}

public class DriverMasterUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}