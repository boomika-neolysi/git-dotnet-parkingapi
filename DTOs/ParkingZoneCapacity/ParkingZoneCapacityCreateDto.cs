using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.ParkingZoneCapacity;

public class ParkingZoneCapacityCreateDto
{
    [Required]
    public int RefParkingZoneMasterId { get; set; }
    
    public int? RefRlvehicleTypeId { get; set; }
    
    public int? MaxCapacity { get; set; }
    
    public string? Description { get; set; }
}