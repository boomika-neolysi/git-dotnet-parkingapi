namespace ParkingAPI.DTOs.ParkingZoneCapacity;

public class ParkingZoneCapacityListDto
{
    public int Id { get; set; }
    public string? ParkingZoneName { get; set; }
    public string? VehicleTypeName { get; set; }
    public int? MaxCapacity { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}