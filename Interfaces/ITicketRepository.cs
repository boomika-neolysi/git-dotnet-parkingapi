using ParkingAPI.DTOs.Common;
using ParkingAPI.Models;

namespace ParkingAPI.Interfaces;

public interface ITicketRepository : IGenericRepository<Ticket>
{
    Task<PaginatedResult<Ticket>> GetPagedTicketsAsync(TicketQueryParameters parameters, bool includeDeleted = false);
}