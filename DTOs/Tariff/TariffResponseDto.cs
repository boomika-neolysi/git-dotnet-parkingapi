namespace ParkingAPI.DTOs.Tariff;

public class TariffResponseDto
{
    public int Id { get; set; }
    public int? RefRlvehicleTypeId { get; set; }
    public int FromHour { get; set; }
    public int ToHour { get; set; }
    public decimal Rate { get; set; }
    public bool IsPeakHours { get; set; }
    public string? DayOfWeek { get; set; }
    public int? RefParkingZoneMasterId { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public TariffParkingZoneDto? ParkingZoneMaster { get; set; }
    public TariffVehicleTypeDto? VehicleType { get; set; }
    public TariffUserDto? CreatedByUser { get; set; }
    public TariffUserDto? ModifiedByUser { get; set; }
}

public class TariffParkingZoneDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
}

public class TariffVehicleTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class TariffUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}