// ==================================================
// Interfaces/IReferenceRepository.cs 
// ==================================================
using ParkingAPI.Models;

namespace ParkingAPI.Interfaces;

public interface IReferenceRepository : IGenericRepository<Reference>
{
    Task<Reference?> GetByNameAsync(string name, bool includeDeleted = true);
    Task<bool> IsNameUniqueAsync(string name, int? excludeId = null);
}