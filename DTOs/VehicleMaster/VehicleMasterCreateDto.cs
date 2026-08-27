using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.VehicleMaster;

public class VehicleMasterCreateDto
{
    [StringLength(50)]
    public string? VehicleNo { get; set; }
    
    [StringLength(200)]
    public string? VehicleDesc { get; set; }
    
    public int? RefRlvehicleTypeId { get; set; }
}