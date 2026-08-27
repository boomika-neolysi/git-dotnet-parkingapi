using ParkingAPI.Models;

namespace ParkingAPI.Interfaces;

public interface IHoldingRepository : IGenericRepository<Holding>
{
    Task<Holding?> GetByNameAsync(string name, bool includeDeleted = true);
    Task<bool> IsNameUniqueAsync(string name, int? excludeId = null);
    Task<IEnumerable<Holding>> GetByLocationIdAsync(int locationId, bool includeDeleted = true);
}