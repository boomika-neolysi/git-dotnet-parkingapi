using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.DTOs.Common;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Repositories;

public class TicketRepository : GenericRepository<Ticket>, ITicketRepository
{
    public TicketRepository(AppDbContext context) : base(context)
    {
    }

public async Task<PaginatedResult<Ticket>> GetPagedTicketsAsync(TicketQueryParameters parameters, bool includeDeleted = false)
{
    var query = _dbSet
        .Include(t => t.VehicleMaster)
        .Include(t => t.DriverMaster)
        .Include(t => t.ParkingZoneMaster)
        .AsQueryable();
    
    // Apply soft delete filter
    if (!includeDeleted && !(parameters.IsDeleted == true))
        query = query.Where(t => !t.IsDeleted);
    
    // Apply active filter
    if (parameters.IsActive.HasValue)
        query = query.Where(t => t.IsActive == parameters.IsActive.Value);
    
    // Ticket-specific filters
    if (!string.IsNullOrWhiteSpace(parameters.TicketNo))
    {
        query = query.Where(t => t.TicketNo != null && t.TicketNo.Contains(parameters.TicketNo));
    }
    
    if (parameters.FromDate.HasValue)
    {
        query = query.Where(t => t.InTime >= parameters.FromDate.Value);
    }
    
    if (parameters.ToDate.HasValue)
    {
        var toDateEnd = parameters.ToDate.Value.Date.AddDays(1);
        query = query.Where(t => t.InTime < toDateEnd);
    }
    
    if (!string.IsNullOrWhiteSpace(parameters.VehicleNo))
    {
        query = query.Where(t => t.VehicleMaster != null && 
                                 t.VehicleMaster.VehicleNo != null && 
                                 t.VehicleMaster.VehicleNo.Contains(parameters.VehicleNo));
    }
    
    if (!string.IsNullOrWhiteSpace(parameters.PhoneNo))
    {
        query = query.Where(t => t.DriverMaster != null && 
                                 (t.DriverMaster.PhoneNo1.Contains(parameters.PhoneNo) || 
                                  (t.DriverMaster.PhoneNo2 != null && t.DriverMaster.PhoneNo2.Contains(parameters.PhoneNo))));
    }
    
    // Global search
    if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
    {
        var searchTerm = parameters.SearchTerm.ToLower();
        query = query.Where(t => 
            (t.TicketNo != null && t.TicketNo.ToLower().Contains(searchTerm)) ||
            (t.VehicleMaster != null && t.VehicleMaster.VehicleNo != null && t.VehicleMaster.VehicleNo.ToLower().Contains(searchTerm)) ||
            (t.DriverMaster != null && t.DriverMaster.Name != null && t.DriverMaster.Name.ToLower().Contains(searchTerm)) ||
            (t.DriverMaster != null && t.DriverMaster.PhoneNo1.Contains(searchTerm)));
    }
    
    // Apply sorting
    if (!string.IsNullOrEmpty(parameters.SortBy))
    {
        query = parameters.SortBy.ToLower() switch
        {
            "ticketno" => parameters.SortDescending 
                ? query.OrderByDescending(t => t.TicketNo) 
                : query.OrderBy(t => t.TicketNo),
            "intime" => parameters.SortDescending 
                ? query.OrderByDescending(t => t.InTime) 
                : query.OrderBy(t => t.InTime),
            "outtime" => parameters.SortDescending 
                ? query.OrderByDescending(t => t.OutTime) 
                : query.OrderBy(t => t.OutTime),
            "status" => parameters.SortDescending 
                ? query.OrderByDescending(t => t.Status) 
                : query.OrderBy(t => t.Status),
            "feeamount" => parameters.SortDescending 
                ? query.OrderByDescending(t => t.FeeAmount) 
                : query.OrderBy(t => t.FeeAmount),
            _ => parameters.SortDescending 
                ? query.OrderByDescending(t => t.Id) 
                : query.OrderBy(t => t.Id)
        };
    }
    else
    {
        query = query.OrderByDescending(t => t.InTime);
    }
    
    var totalCount = await query.CountAsync();
    var items = await query
        .Skip((parameters.PageNumber - 1) * parameters.PageSize)
        .Take(parameters.PageSize)
        .ToListAsync();
    
    return new PaginatedResult<Ticket>
    {
        Items = items,
        TotalCount = totalCount,
        PageNumber = parameters.PageNumber,
        PageSize = parameters.PageSize
    };
}
}