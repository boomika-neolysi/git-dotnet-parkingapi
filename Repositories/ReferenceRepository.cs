// ==================================================
// Repositories/ReferenceRepository.cs - CORRECT VERSION
// ==================================================
using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Repositories;

public class ReferenceRepository : GenericRepository<Reference>, IReferenceRepository
{
    public ReferenceRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<Reference?> GetByIdAsync(int id, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet
            .Include(r => r.ReferenceLists)
            .AsQueryable();
        
        // Apply filters - this returns IQueryable<Reference>
        var filteredQuery = ApplyFilters(query, includeDeleted, includeInactive);
        return await filteredQuery.FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Reference?> GetByNameAsync(string name, bool includeDeleted = true)
    {
        var query = _dbSet
            .Where(r => r.Name == name)
            .Include(r => r.ReferenceLists);
        
        // Apply filters - this returns IQueryable<Reference>
        var filteredQuery = ApplyFilters(query, includeDeleted, true);
        return await filteredQuery.FirstOrDefaultAsync();
    }

    public async Task<bool> IsNameUniqueAsync(string name, int? excludeId = null)
    {
        var query = _dbSet.Where(r => r.Name == name);
        if (excludeId.HasValue)
            query = query.Where(r => r.Id != excludeId.Value);
        return !await query.AnyAsync();
    }
}