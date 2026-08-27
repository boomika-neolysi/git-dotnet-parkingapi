namespace ParkingAPI.DTOs.UserParkingZoneMapping;

public class UserParkingZoneMappingResponseDto
{
    public int Id { get; set; }
    public int? RefParkingZoneMasterId { get; set; }
    public int? RefUserId { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public UserParkingZoneMappingParkingZoneDto? ParkingZoneMaster { get; set; }
    public UserParkingZoneMappingUserDto? User { get; set; }
    public UserParkingZoneMappingUserDto? CreatedByUser { get; set; }
    public UserParkingZoneMappingUserDto? ModifiedByUser { get; set; }
}

public class UserParkingZoneMappingParkingZoneDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}

public class UserParkingZoneMappingUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}