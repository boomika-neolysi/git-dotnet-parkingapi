using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Repositories;

public class LocationRepository : GenericRepository<Location>, ILocationRepository
{
    public LocationRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<Location?> GetByIdAsync(int id, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet
            .Include(l => l.Orgs)
            .Include(l => l.ParkingZoneMasters)
            .Include(l => l.Holdings)
            .AsQueryable();
        
        query = ApplyFilters(query, includeDeleted, includeInactive);
        return await query.FirstOrDefaultAsync(l => l.Id == id);
    }
}