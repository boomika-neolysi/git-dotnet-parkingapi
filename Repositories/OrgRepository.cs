using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Repositories;

public class OrgRepository : GenericRepository<Org>, IOrgRepository
{
    public OrgRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<Org?> GetByIdAsync(int id, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet
            .Include(o => o.Location)
            .Include(o => o.Holding)
            .Include(o => o.PlanType)
            .Include(o => o.Users)
            .Include(o => o.Tickets)
            .Include(o => o.ParkingZoneMasters)
            .AsQueryable();
        
        query = ApplyFilters(query, includeDeleted, includeInactive);
        return await query.FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Org?> GetByNameAsync(string name, bool includeDeleted = true)
    {
        var query = _dbSet.Where(o => o.Name == name);
        query = ApplyFilters(query, includeDeleted, true);
        return await query.FirstOrDefaultAsync();
    }

    public async Task<bool> IsNameUniqueAsync(string name, int? excludeId = null)
    {
        var query = _dbSet.Where(o => o.Name == name);
        if (excludeId.HasValue)
            query = query.Where(o => o.Id != excludeId.Value);
        return !await query.AnyAsync();
    }

    public async Task<IEnumerable<Org>> GetByHoldingIdAsync(int holdingId, bool includeDeleted = true)
    {
        var query = _dbSet.Where(o => o.RefHoldingId == holdingId);
        query = ApplyFilters(query, includeDeleted, true);
        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Org>> GetByLocationIdAsync(int locationId, bool includeDeleted = true)
    {
        var query = _dbSet.Where(o => o.RefLocationId == locationId);
        query = ApplyFilters(query, includeDeleted, true);
        return await query.ToListAsync();
    }
}