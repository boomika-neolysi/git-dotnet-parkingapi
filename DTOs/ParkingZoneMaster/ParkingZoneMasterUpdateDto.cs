using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.ParkingZoneMaster;

public class ParkingZoneMasterUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    [StringLength(200)]
    public string? Name { get; set; }
    
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
    
    // Foreign keys
    public int? RefLocationId { get; set; }
    public int? RefRlPaymentTypeId { get; set; }
    public int? RefRlTariffTypeId { get; set; }
}