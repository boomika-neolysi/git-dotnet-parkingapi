using ParkingAPI.Models;

namespace ParkingAPI.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByUserNameAsync(string userName, bool includeDeleted = true);
    Task<User?> GetByEmailAsync(string email, bool includeDeleted = true);
    Task<bool> IsUserNameUniqueAsync(string userName, int? excludeId = null);
    Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null);
    Task<IEnumerable<User>> GetUsersByRoleAsync(int roleId, bool includeDeleted = true);
    Task<IEnumerable<User>> GetUsersByOrgAsync(int orgId, bool includeDeleted = true);
}