using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.DTOs.Common;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<User?> GetByIdAsync(int id, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.CreatedByUser)
            .Include(u => u.ModifiedByUser)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
            .Include(u => u.DeviceUserMappings)
                .ThenInclude(dum => dum.Device)
            .AsQueryable();
        
        query = ApplyFilters(query, includeDeleted, includeInactive);
        return await query.FirstOrDefaultAsync(u => u.Id == id);
    }

    public override async Task<PaginatedResult<User>> GetPagedAsync(QueryParameters parameters, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .AsQueryable();
        
        query = ApplyFilters(query, includeDeleted, includeInactive);
        
        // Apply search
        if (!string.IsNullOrEmpty(parameters.SearchTerm))
        {
            query = query.Where(u => u.UserName.Contains(parameters.SearchTerm) || 
                                      u.Email.Contains(parameters.SearchTerm) ||
                                      u.MobileNo.Contains(parameters.SearchTerm));
        }
        
        // Apply sorting
        if (!string.IsNullOrEmpty(parameters.SortBy))
        {
            var property = typeof(User).GetProperty(parameters.SortBy);
            if (property != null)
            {
                query = parameters.SortDescending 
                    ? query.OrderByDescending(e => EF.Property<object>(e, parameters.SortBy))
                    : query.OrderBy(e => EF.Property<object>(e, parameters.SortBy));
            }
        }
        else
        {
            query = query.OrderByDescending(u => u.Id);
        }
        
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();
        
        return new PaginatedResult<User>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
    }

    public async Task<User?> GetByUserNameAsync(string userName, bool includeDeleted = true)
    {
        var query = _dbSet
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .AsQueryable();
        
        query = ApplyFilters(query, includeDeleted, true);
        return await query.FirstOrDefaultAsync(u => u.UserName == userName);
    }

    public async Task<User?> GetByEmailAsync(string email, bool includeDeleted = true)
    {
        var query = _dbSet
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .AsQueryable();
        
        query = ApplyFilters(query, includeDeleted, true);
        return await query.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> IsUserNameUniqueAsync(string userName, int? excludeId = null)
    {
        var query = _dbSet.Where(u => u.UserName == userName);
        if (excludeId.HasValue)
            query = query.Where(u => u.Id != excludeId.Value);
        return !await query.AnyAsync();
    }

    public async Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null)
    {
        var query = _dbSet.Where(u => u.Email == email);
        if (excludeId.HasValue)
            query = query.Where(u => u.Id != excludeId.Value);
        return !await query.AnyAsync();
    }

    public async Task<IEnumerable<User>> GetUsersByRoleAsync(int roleId, bool includeDeleted = true)
    {
        var query = _dbSet
            .Where(u => u.RoleUserMappings.Any(rum => rum.RefRoleId == roleId))
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .AsQueryable();
        
        query = ApplyFilters(query, includeDeleted, true);
        return await query.ToListAsync();
    }

    public async Task<IEnumerable<User>> GetUsersByOrgAsync(int orgId, bool includeDeleted = true)
    {
        var query = _dbSet.Where(u => u.RefOrgId == orgId);
        query = ApplyFilters(query, includeDeleted, true);
        return await query.ToListAsync();
    }
}