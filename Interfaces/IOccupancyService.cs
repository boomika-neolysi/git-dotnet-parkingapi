// ==================================================
// Interfaces/IOccupancyService.cs 
// ==================================================
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Occupancy;

namespace ParkingAPI.Interfaces;

public interface IOccupancyService
{
    Task<BaseResponse<LiveOccupancySummaryDto>> GetAllOccupancyAsync();
    Task<BaseResponse<LiveOccupancyDto>> GetZoneOccupancyAsync(int zoneId);
    Task<BaseResponse<List<LiveOccupancyDto>>> GetMultipleZonesOccupancyAsync(List<int> zoneIds);
    Task<BaseResponse<List<VehicleTypeOccupancyDto>>> GetVehicleTypeOccupancyAsync(int? zoneId = null);
    Task<BaseResponse<object>> GetRealtimeStatsAsync();
}