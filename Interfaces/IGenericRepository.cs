using System.Linq.Expressions;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Ticket;  

namespace ParkingAPI.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id, bool includeDeleted = true, bool includeInactive = true);
    Task<IEnumerable<T>> GetAllAsync(bool includeDeleted = true, bool includeInactive = true);
    Task<PaginatedResult<T>> GetPagedAsync(QueryParameters parameters, bool includeDeleted = true, bool includeInactive = true);
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, bool includeDeleted = true, bool includeInactive = true);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task SoftDeleteAsync(T entity);
    Task RestoreAsync(T entity);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

    // Ticket-specific methods (only relevant for Ticket entity)
    Task<T?> GetTicketWithDetailsAsync(int id);
    Task<IEnumerable<T>> SearchTicketsAsync(TicketSearchDto searchDto, bool includeDeleted = false);
    Task<bool> IsVehicleInParkingAsync(string vehicleNo);
    Task<int> GetAvailableSpotsAsync(int parkingZoneId);
    Task UpdateOccupancyAsync(int parkingZoneId, int change);    
}