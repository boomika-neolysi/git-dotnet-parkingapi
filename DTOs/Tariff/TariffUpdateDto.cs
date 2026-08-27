using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Tariff;

public class TariffUpdateDto
{
    [Required]
    public int Id { get; set; }
    
    public int? RefRlvehicleTypeId { get; set; }
    
    public int? FromHour { get; set; }
    
    public int? ToHour { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? Rate { get; set; }
    
    public bool? IsPeakHours { get; set; }
    
    [StringLength(20)]
    public string? DayOfWeek { get; set; }
    
    public int? RefParkingZoneMasterId { get; set; }
    public bool? IsActive { get; set; }
}