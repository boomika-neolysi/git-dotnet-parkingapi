using ParkingAPI.Models;

namespace ParkingAPI.Interfaces;

public interface IRoleRepository : IGenericRepository<Role>
{
    Task<Role?> GetByRoleNameAsync(string roleName, bool includeDeleted = true);
    Task<bool> IsRoleNameUniqueAsync(string roleName, int? excludeId = null);
}