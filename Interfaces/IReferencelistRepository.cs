// ==================================================
// Interfaces/IReferencelistRepository.cs
// ==================================================
using ParkingAPI.Models;

namespace ParkingAPI.Interfaces;

public interface IReferencelistRepository : IGenericRepository<Referencelist>
{
    Task<IEnumerable<Referencelist>> GetByReferenceIdAsync(int referenceId, bool includeDeleted = true);
}