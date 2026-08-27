// ==================================================
// DTOs/Occupancy/LiveOccupancyDto.cs 
// ==================================================
namespace ParkingAPI.DTOs.Occupancy;

public class LiveOccupancyDto
{
    public int ParkingZoneId { get; set; }
    public string ParkingZoneName { get; set; } = string.Empty;
    public string? Location { get; set; }
    public int TotalCapacity { get; set; }
    public int OccupiedSpots { get; set; }
    public int AvailableSpots { get; set; }
    public double OccupancyPercentage { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class LiveOccupancySummaryDto
{
    public int TotalParkingZones { get; set; }
    public int TotalCapacity { get; set; }
    public int TotalOccupied { get; set; }
    public int TotalAvailable { get; set; }
    public double OverallOccupancyPercentage { get; set; }
    public DateTime LastUpdated { get; set; }
    public List<LiveOccupancyDto> Zones { get; set; } = new();
}

public class VehicleTypeOccupancyDto
{
    public int ParkingZoneId { get; set; }
    public string ParkingZoneName { get; set; } = string.Empty;
    public int VehicleTypeId { get; set; }
    public string VehicleTypeName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int Occupied { get; set; }
    public int Available { get; set; }
}