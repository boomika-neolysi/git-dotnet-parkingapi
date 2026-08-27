// ==================================================
// Services/OccupancyService.cs - COMPLETELY FIXED
// ==================================================
using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Occupancy;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class OccupancyService : IOccupancyService
{
    private readonly AppDbContext _context;
    private readonly ILogger<OccupancyService> _logger;

    public OccupancyService(AppDbContext context, ILogger<OccupancyService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<BaseResponse<LiveOccupancySummaryDto>> GetAllOccupancyAsync()
    {
        try
        {
            var zones = await _context.ParkingZoneMasters
                .Where(z => !z.IsDeleted && z.IsActive)
                .Include(z => z.Location)
                .Include(z => z.Capacities)
                .ToListAsync();

            var zoneOccupancies = new List<LiveOccupancyDto>();
            var totalCapacity = 0;
            var totalOccupied = 0;

            foreach (var zone in zones)
            {
                var capacity = zone.Capacities?.Sum(c => c.MaxCapacity ?? 0) ?? 0;
                var occupied = await GetOccupiedCountAsync(zone.Id);
                var available = capacity - occupied;
                var occupancyPercentage = capacity > 0 ? (occupied * 100.0 / capacity) : 0;

                totalCapacity += capacity;
                totalOccupied += occupied;

                zoneOccupancies.Add(new LiveOccupancyDto
                {
                    ParkingZoneId = zone.Id,
                    ParkingZoneName = zone.Name ?? $"Zone {zone.Id}",
                    Location = zone.Location?.Address1,
                    TotalCapacity = capacity,
                    OccupiedSpots = occupied,
                    AvailableSpots = available,
                    OccupancyPercentage = Math.Round(occupancyPercentage, 1),
                    LastUpdated = DateTime.UtcNow
                });
            }

            var summary = new LiveOccupancySummaryDto
            {
                TotalParkingZones = zones.Count,
                TotalCapacity = totalCapacity,
                TotalOccupied = totalOccupied,
                TotalAvailable = totalCapacity - totalOccupied,
                OverallOccupancyPercentage = totalCapacity > 0 ? Math.Round(totalOccupied * 100.0 / totalCapacity, 1) : 0,
                LastUpdated = DateTime.UtcNow,
                Zones = zoneOccupancies
            };

            return BaseResponse<LiveOccupancySummaryDto>.Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting occupancy data");
            return BaseResponse<LiveOccupancySummaryDto>.Fail($"Error getting occupancy data: {ex.Message}");
        }
    }

    public async Task<BaseResponse<LiveOccupancyDto>> GetZoneOccupancyAsync(int zoneId)
    {
        try
        {
            var zone = await _context.ParkingZoneMasters
                .Where(z => z.Id == zoneId && !z.IsDeleted && z.IsActive)
                .Include(z => z.Location)
                .Include(z => z.Capacities)
                .FirstOrDefaultAsync();

            if (zone == null)
                return BaseResponse<LiveOccupancyDto>.Fail($"Parking zone with ID {zoneId} not found.");

            var capacity = zone.Capacities?.Sum(c => c.MaxCapacity ?? 0) ?? 0;
            var occupied = await GetOccupiedCountAsync(zone.Id);
            var available = capacity - occupied;
            var occupancyPercentage = capacity > 0 ? (occupied * 100.0 / capacity) : 0;

            var result = new LiveOccupancyDto
            {
                ParkingZoneId = zone.Id,
                ParkingZoneName = zone.Name ?? $"Zone {zone.Id}",
                Location = zone.Location?.Address1,
                TotalCapacity = capacity,
                OccupiedSpots = occupied,
                AvailableSpots = available,
                OccupancyPercentage = Math.Round(occupancyPercentage, 1),
                LastUpdated = DateTime.UtcNow
            };

            return BaseResponse<LiveOccupancyDto>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting occupancy for zone {ZoneId}", zoneId);
            return BaseResponse<LiveOccupancyDto>.Fail($"Error getting occupancy data: {ex.Message}");
        }
    }

    public async Task<BaseResponse<List<LiveOccupancyDto>>> GetMultipleZonesOccupancyAsync(List<int> zoneIds)
    {
        try
        {
            var zones = await _context.ParkingZoneMasters
                .Where(z => zoneIds.Contains(z.Id) && !z.IsDeleted && z.IsActive)
                .Include(z => z.Location)
                .Include(z => z.Capacities)
                .ToListAsync();

            var results = new List<LiveOccupancyDto>();

            foreach (var zone in zones)
            {
                var capacity = zone.Capacities?.Sum(c => c.MaxCapacity ?? 0) ?? 0;
                var occupied = await GetOccupiedCountAsync(zone.Id);
                var available = capacity - occupied;
                var occupancyPercentage = capacity > 0 ? (occupied * 100.0 / capacity) : 0;

                results.Add(new LiveOccupancyDto
                {
                    ParkingZoneId = zone.Id,
                    ParkingZoneName = zone.Name ?? $"Zone {zone.Id}",
                    Location = zone.Location?.Address1,
                    TotalCapacity = capacity,
                    OccupiedSpots = occupied,
                    AvailableSpots = available,
                    OccupancyPercentage = Math.Round(occupancyPercentage, 1),
                    LastUpdated = DateTime.UtcNow
                });
            }

            return BaseResponse<List<LiveOccupancyDto>>.Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting occupancy for multiple zones");
            return BaseResponse<List<LiveOccupancyDto>>.Fail($"Error getting occupancy data: {ex.Message}");
        }
    }

    public async Task<BaseResponse<List<VehicleTypeOccupancyDto>>> GetVehicleTypeOccupancyAsync(int? zoneId = null)
    {
        try
        {
            var query = _context.ParkingZoneCapacities
                .Where(pzc => !pzc.IsDeleted && pzc.IsActive);

            if (zoneId.HasValue)
            {
                query = query.Where(pzc => pzc.RefParkingZoneMasterId == zoneId.Value);
            }

            var capacities = await query.ToListAsync();

            var results = new List<VehicleTypeOccupancyDto>();

            foreach (var capacity in capacities)
            {
                // These are int (non-nullable) based on your model
                int parkingZoneId = capacity.RefParkingZoneMasterId;
                int vehicleTypeId = capacity.RefRlvehicleTypeId ?? 0;
                
                // Get zone name
                string zoneName = string.Empty;
                var zone = await _context.ParkingZoneMasters.FirstOrDefaultAsync(z => z.Id == parkingZoneId && !z.IsDeleted);
                if (zone != null)
                {
                    zoneName = zone.Name ?? string.Empty;
                }
                
                // Get vehicle type name
                string vehicleTypeName = string.Empty;
                if (vehicleTypeId > 0)
                {
                    var vehicleType = await _context.Referencelists.FirstOrDefaultAsync(rl => rl.Id == vehicleTypeId && !rl.IsDeleted);
                    if (vehicleType != null)
                    {
                        vehicleTypeName = vehicleType.Name ?? string.Empty;
                    }
                }
                
                var occupied = await GetOccupiedCountByVehicleTypeAsync(parkingZoneId, vehicleTypeId);
                int maxCapacity = capacity.MaxCapacity ?? 0;

                results.Add(new VehicleTypeOccupancyDto
                {
                    ParkingZoneId = parkingZoneId,
                    ParkingZoneName = zoneName,
                    VehicleTypeId = vehicleTypeId,
                    VehicleTypeName = vehicleTypeName,
                    Capacity = maxCapacity,
                    Occupied = occupied,
                    Available = maxCapacity - occupied
                });
            }

            return BaseResponse<List<VehicleTypeOccupancyDto>>.Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting vehicle type occupancy");
            return BaseResponse<List<VehicleTypeOccupancyDto>>.Fail($"Error getting occupancy data: {ex.Message}");
        }
    }

    public async Task<BaseResponse<object>> GetRealtimeStatsAsync()
    {
        try
        {
            var now = DateTime.UtcNow;
            var today = now.Date;
            var tomorrow = today.AddDays(1);

            var activeTickets = await _context.Tickets
                .CountAsync(t => (t.Status == "ENTRY" || t.Status == "PAID" || t.Status == "EXEMPTED") && !t.IsDeleted);

            var entriesToday = await _context.Tickets
                .CountAsync(t => t.InTime.HasValue && t.InTime.Value >= today && t.InTime.Value < tomorrow && !t.IsDeleted);

            var exitsToday = await _context.Tickets
                .CountAsync(t => t.OutTime.HasValue && t.OutTime.Value >= today && t.OutTime.Value < tomorrow && !t.IsDeleted);

            var revenueToday = await _context.Payments
                .Where(p => p.CreatedDate >= today && p.CreatedDate < tomorrow && p.Status == "COMPLETED" && !p.IsDeleted)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var result = new
            {
                CurrentTime = now,
                ActiveVehicles = activeTickets,
                EntriesToday = entriesToday,
                ExitsToday = exitsToday,
                RevenueToday = revenueToday,
                AverageOccupancy = await GetAverageOccupancyAsync()
            };

            return BaseResponse<object>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting realtime stats");
            return BaseResponse<object>.Fail($"Error getting stats: {ex.Message}");
        }
    }

    #region Helper Methods

    private async Task<int> GetOccupiedCountAsync(int parkingZoneId)
    {
        return await _context.Tickets
            .CountAsync(t => t.RefParkingZoneMasterId == parkingZoneId &&
                            (t.Status == "ENTRY" || t.Status == "PAID" || t.Status == "EXEMPTED") &&
                            !t.IsDeleted);
    }

    private async Task<int> GetOccupiedCountByVehicleTypeAsync(int parkingZoneId, int vehicleTypeId)
    {
        if (vehicleTypeId == 0) return 0;
        
        var vehicleIds = await _context.VehicleMasters
            .Where(v => v.RefRlvehicleTypeId == vehicleTypeId && !v.IsDeleted)
            .Select(v => v.Id)
            .ToListAsync();

        if (!vehicleIds.Any()) return 0;

        return await _context.Tickets
            .CountAsync(t => t.RefParkingZoneMasterId == parkingZoneId &&
                            vehicleIds.Contains(t.RefVehicleMasterId) &&
                            (t.Status == "ENTRY" || t.Status == "PAID" || t.Status == "EXEMPTED") &&
                            !t.IsDeleted);
    }

    private async Task<double> GetAverageOccupancyAsync()
    {
        var zones = await _context.ParkingZoneMasters
            .Where(z => !z.IsDeleted && z.IsActive)
            .Include(z => z.Capacities)
            .ToListAsync();

        if (!zones.Any()) return 0;

        double totalPercentage = 0;
        var zoneCount = 0;

        foreach (var zone in zones)
        {
            var capacity = zone.Capacities?.Sum(c => c.MaxCapacity ?? 0) ?? 0;
            if (capacity > 0)
            {
                var occupied = await GetOccupiedCountAsync(zone.Id);
                totalPercentage += (occupied * 100.0 / capacity);
                zoneCount++;
            }
        }

        return zoneCount > 0 ? Math.Round(totalPercentage / zoneCount, 1) : 0;
    }

    #endregion
}