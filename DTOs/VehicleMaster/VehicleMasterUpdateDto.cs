using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.VehicleMaster;

public class VehicleMasterUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    [StringLength(50)]
    public string? VehicleNo { get; set; }
    
    [StringLength(200)]
    public string? VehicleDesc { get; set; }
    
    public int? RefRlvehicleTypeId { get; set; }
    public bool? IsActive { get; set; }
}