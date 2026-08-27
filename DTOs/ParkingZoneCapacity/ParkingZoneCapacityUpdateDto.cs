using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.ParkingZoneCapacity;

public class ParkingZoneCapacityUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    public int? RefParkingZoneMasterId { get; set; }
    
    public int? RefRlvehicleTypeId { get; set; }
    
    public int? MaxCapacity { get; set; }
    
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
}