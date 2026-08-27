using System.ComponentModel.DataAnnotations;

namespace ParkingAPI.DTOs.Tariff;

public class TariffCreateDto
{
    public int? RefRlvehicleTypeId { get; set; }
    
    [Required]
    public int FromHour { get; set; }
    
    [Required]
    public int ToHour { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal Rate { get; set; }
    
    public bool IsPeakHours { get; set; }
    
    [StringLength(20)]
    public string? DayOfWeek { get; set; }
    
    public int? RefParkingZoneMasterId { get; set; }
}