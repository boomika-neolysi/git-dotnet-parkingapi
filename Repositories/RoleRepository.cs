using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Repositories;

public class RoleRepository : GenericRepository<Role>, IRoleRepository
{
    public RoleRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<Role?> GetByIdAsync(int id, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet
            .Include(r => r.RoleUserMappings)
                .ThenInclude(rum => rum.User)
            .AsQueryable();
        
        query = ApplyFilters(query, includeDeleted, includeInactive);
        return await query.FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Role?> GetByRoleNameAsync(string roleName, bool includeDeleted = true)
    {
        var query = _dbSet.Where(r => r.RoleName == roleName);
        query = ApplyFilters(query, includeDeleted, true);
        return await query.FirstOrDefaultAsync();
    }

    public async Task<bool> IsRoleNameUniqueAsync(string roleName, int? excludeId = null)
    {
        var query = _dbSet.Where(r => r.RoleName == roleName);
        if (excludeId.HasValue)
            query = query.Where(r => r.Id != excludeId.Value);
        return !await query.AnyAsync();
    }
}