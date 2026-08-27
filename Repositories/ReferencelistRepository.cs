// ==================================================
// Repositories/ReferencelistRepository.cs - CORRECT VERSION
// ==================================================
using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Repositories;

public class ReferencelistRepository : GenericRepository<Referencelist>, IReferencelistRepository
{
    public ReferencelistRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<Referencelist?> GetByIdAsync(int id, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet
            .Include(rl => rl.ParentReference)
            .Include(rl => rl.Children)
            .AsQueryable();
        
        // Apply filters - this returns IQueryable<Referencelist>
        var filteredQuery = ApplyFilters(query, includeDeleted, includeInactive);
        return await filteredQuery.FirstOrDefaultAsync(rl => rl.Id == id);
    }

    public async Task<IEnumerable<Referencelist>> GetByReferenceIdAsync(int referenceId, bool includeDeleted = true)
    {
        var query = _dbSet
            .Where(rl => rl.RefReferenceId == referenceId)
            .Include(rl => rl.ParentReference)
            .Include(rl => rl.Children);
        
        // Apply filters - this returns IQueryable<Referencelist>
        var filteredQuery = ApplyFilters(query, includeDeleted, true);
        return await filteredQuery.ToListAsync();
    }
}