using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.ParkingZoneMaster;

public class ParkingZoneMasterCreateDto
{
    [StringLength(200)]
    public string? Name { get; set; }
    
    public string? Description { get; set; }
    
    // Foreign keys
    public int? RefLocationId { get; set; }
    public int? RefRlPaymentTypeId { get; set; }
    public int? RefRlTariffTypeId { get; set; }
}