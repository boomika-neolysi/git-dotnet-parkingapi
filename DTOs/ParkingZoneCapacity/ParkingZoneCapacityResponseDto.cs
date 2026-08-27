namespace ParkingAPI.DTOs.ParkingZoneCapacity;

public class ParkingZoneCapacityResponseDto
{
    public int Id { get; set; }
    public int RefParkingZoneMasterId { get; set; }
    public int? RefRlvehicleTypeId { get; set; }
    public int? MaxCapacity { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public ParkingZoneCapacityParkingZoneDto? ParkingZoneMaster { get; set; }
    public ParkingZoneCapacityVehicleTypeDto? VehicleType { get; set; }
    public ParkingZoneCapacityUserDto? CreatedByUser { get; set; }
    public ParkingZoneCapacityUserDto? ModifiedByUser { get; set; }
}

public class ParkingZoneCapacityParkingZoneDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}

public class ParkingZoneCapacityVehicleTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class ParkingZoneCapacityUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}