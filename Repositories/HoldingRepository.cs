using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Repositories;

public class HoldingRepository : GenericRepository<Holding>, IHoldingRepository
{
    public HoldingRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<Holding?> GetByIdAsync(int id, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet
            .Include(h => h.Location)
            .Include(h => h.Orgs)
            .Include(h => h.Users)
            .Include(h => h.Tickets)
            .Include(h => h.ParkingZoneMasters)
            .AsQueryable();
        
        query = ApplyFilters(query, includeDeleted, includeInactive);
        return await query.FirstOrDefaultAsync(h => h.Id == id);
    }

    public async Task<Holding?> GetByNameAsync(string name, bool includeDeleted = true)
    {
        var query = _dbSet.Where(h => h.Name == name);
        query = ApplyFilters(query, includeDeleted, true);
        return await query.FirstOrDefaultAsync();
    }

    public async Task<bool> IsNameUniqueAsync(string name, int? excludeId = null)
    {
        var query = _dbSet.Where(h => h.Name == name);
        if (excludeId.HasValue)
            query = query.Where(h => h.Id != excludeId.Value);
        return !await query.AnyAsync();
    }

    public async Task<IEnumerable<Holding>> GetByLocationIdAsync(int locationId, bool includeDeleted = true)
    {
        var query = _dbSet.Where(h => h.RefLocationId == locationId);
        query = ApplyFilters(query, includeDeleted, true);
        return await query.ToListAsync();
    }
}