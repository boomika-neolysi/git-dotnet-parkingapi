namespace ParkingAPI.DTOs.Tariff;

public class TariffListDto
{
    public int Id { get; set; }
    public string? ParkingZoneName { get; set; }
    public string? VehicleTypeName { get; set; }
    public int FromHour { get; set; }
    public int ToHour { get; set; }
    public decimal Rate { get; set; }
    public bool IsPeakHours { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}