using ParkingAPI.Models;

namespace ParkingAPI.Interfaces;

public interface IOrgRepository : IGenericRepository<Org>
{
    Task<Org?> GetByNameAsync(string name, bool includeDeleted = true);
    Task<bool> IsNameUniqueAsync(string name, int? excludeId = null);
    Task<IEnumerable<Org>> GetByHoldingIdAsync(int holdingId, bool includeDeleted = true);
    Task<IEnumerable<Org>> GetByLocationIdAsync(int locationId, bool includeDeleted = true);
}