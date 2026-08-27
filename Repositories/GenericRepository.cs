using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Ticket;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    protected IQueryable<T> ApplyFilters(IQueryable<T> query, bool includeDeleted, bool includeInactive)
    {
        if (!includeDeleted)
            query = query.Where(e => !e.IsDeleted);
        if (!includeInactive)
            query = query.Where(e => e.IsActive);
        return query;
    }

    public virtual async Task<T?> GetByIdAsync(int id, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet.AsQueryable();
        query = ApplyFilters(query, includeDeleted, includeInactive);
        return await query.FirstOrDefaultAsync(e => e.Id == id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet.AsQueryable();
        query = ApplyFilters(query, includeDeleted, includeInactive);
        return await query.ToListAsync();
    }

    public virtual async Task<PaginatedResult<T>> GetPagedAsync(QueryParameters parameters, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet.AsQueryable();
        query = ApplyFilters(query, includeDeleted, includeInactive);
        
        if (!string.IsNullOrEmpty(parameters.SortBy))
        {
            var property = typeof(T).GetProperty(parameters.SortBy);
            if (property != null)
            {
                query = parameters.SortDescending 
                    ? query.OrderByDescending(e => EF.Property<object>(e, parameters.SortBy))
                    : query.OrderBy(e => EF.Property<object>(e, parameters.SortBy));
            }
        }
        else
        {
            query = query.OrderByDescending(e => e.Id);
        }
        
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();
        
        return new PaginatedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
    }

    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, bool includeDeleted = true, bool includeInactive = true)
    {
        var query = _dbSet.Where(predicate);
        query = ApplyFilters(query, includeDeleted, includeInactive);
        return await query.ToListAsync();
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        entity.ModifiedDate = DateTime.UtcNow;
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task SoftDeleteAsync(T entity)
    {
        entity.IsDeleted = true;
        entity.ModifiedDate = DateTime.UtcNow;
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task RestoreAsync(T entity)
    {
        entity.IsDeleted = false;
        entity.ModifiedDate = DateTime.UtcNow;
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.AnyAsync(predicate);
    }

    public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
    {
        if (predicate == null)
            return await _dbSet.CountAsync();
        return await _dbSet.CountAsync(predicate);
    }

    // Ticket-specific methods - Only work when T is Ticket
    public virtual async Task<T?> GetTicketWithDetailsAsync(int id)
    {
        if (typeof(T) != typeof(Ticket))
            throw new InvalidOperationException("GetTicketWithDetailsAsync is only available for Ticket entities");
        
        var query = _dbSet
            .Include(t => (t as Ticket)!.VehicleMaster)
                .ThenInclude(v => (v as VehicleMaster)!.VehicleType)
            .Include(t => (t as Ticket)!.DriverMaster)
            .Include(t => (t as Ticket)!.ParkingZoneMaster)
                .ThenInclude(p => (p as ParkingZoneMaster)!.Location)
            .Include(t => (t as Ticket)!.Tariff)
            .Include(t => (t as Ticket)!.ModeOfBill)
            .Include(t => (t as Ticket)!.ExemptedType)
            .Include(t => (t as Ticket)!.Payments)
                .ThenInclude(p => (p as Payment)!.PaymentMode)
            .Include(t => (t as Ticket)!.PaymentAdjustments)
                .ThenInclude(pa => (pa as PaymentAdjustment)!.PaymentMode)
            .Include(t => (t as Ticket)!.Refunds)
            .Include(t => (t as Ticket)!.Org)
            .Include(t => (t as Ticket)!.Holding)
            .AsQueryable();
        
        return await query.FirstOrDefaultAsync(e => e.Id == id) as T;
    }

    public virtual async Task<IEnumerable<T>> SearchTicketsAsync(TicketSearchDto searchDto, bool includeDeleted = false)
    {
        if (typeof(T) != typeof(Ticket))
            throw new InvalidOperationException("SearchTicketsAsync is only available for Ticket entities");
        
        var query = _dbSet
            .Include(t => (t as Ticket)!.VehicleMaster)
            .Include(t => (t as Ticket)!.DriverMaster)
            .Include(t => (t as Ticket)!.ParkingZoneMaster)
            .Include(t => (t as Ticket)!.ModeOfBill)
            .AsQueryable();
        
        if (!includeDeleted)
            query = query.Where(e => !e.IsDeleted);
        
        // Apply filters
        if (!string.IsNullOrWhiteSpace(searchDto.TicketNo))
        {
            query = query.Where(e => EF.Property<string?>(e, "TicketNo") != null && 
                                     EF.Property<string?>(e, "TicketNo")!.Contains(searchDto.TicketNo));
        }
        
        if (searchDto.FromDate.HasValue)
        {
            query = query.Where(e => EF.Property<DateTime?>(e, "InTime") >= searchDto.FromDate.Value);
        }
        
        if (searchDto.ToDate.HasValue)
        {
            query = query.Where(e => EF.Property<DateTime?>(e, "InTime") <= searchDto.ToDate.Value);
        }
        
        if (!string.IsNullOrWhiteSpace(searchDto.Status))
        {
            query = query.Where(e => EF.Property<string?>(e, "Status") == searchDto.Status);
        }
        
        if (searchDto.ZoneId.HasValue)
        {
            query = query.Where(e => EF.Property<int?>(e, "RefParkingZoneMasterId") == searchDto.ZoneId.Value);
        }
        
        if (searchDto.IsExempted.HasValue)
        {
            query = query.Where(e => EF.Property<bool>(e, "IsExempted") == searchDto.IsExempted.Value);
        }
        
        // Vehicle number filter
        if (!string.IsNullOrWhiteSpace(searchDto.VehicleNo))
        {
            var vehicleIds = await _context.Set<VehicleMaster>()
                .Where(v => v.VehicleNo != null && v.VehicleNo.Contains(searchDto.VehicleNo))
                .Select(v => v.Id)
                .ToListAsync();
            query = query.Where(e => vehicleIds.Contains(EF.Property<int>(e, "RefVehicleMasterId")));
        }
        
        return await query.OrderByDescending(e => e.CreatedDate).ToListAsync() as IEnumerable<T>;
    }

    public virtual async Task<bool> IsVehicleInParkingAsync(string vehicleNo)
    {
        if (typeof(T) != typeof(Ticket))
            throw new InvalidOperationException("IsVehicleInParkingAsync is only available for Ticket entities");
        
        if (string.IsNullOrWhiteSpace(vehicleNo))
            return false;
        
        var vehicle = await _context.Set<VehicleMaster>()
            .FirstOrDefaultAsync(v => v.VehicleNo == vehicleNo);
        
        if (vehicle == null)
            return false;
        
        return await _dbSet
            .OfType<Ticket>()
            .AnyAsync(t => t.RefVehicleMasterId == vehicle.Id && 
                           (t.Status == "ENTRY" || t.Status == "PAID" || t.Status == "EXEMPTED") && 
                           !t.IsDeleted);
    }

    public virtual async Task<int> GetAvailableSpotsAsync(int parkingZoneId)
    {
        if (typeof(T) != typeof(Ticket))
            throw new InvalidOperationException("GetAvailableSpotsAsync is only available for Ticket entities");
        
        var capacity = await _context.Set<ParkingZoneCapacity>()
            .Where(pzc => pzc.RefParkingZoneMasterId == parkingZoneId)
            .SumAsync(pzc => pzc.MaxCapacity ?? 0);
        
        var occupied = await _dbSet
            .OfType<Ticket>()
            .CountAsync(t => t.RefParkingZoneMasterId == parkingZoneId && 
                             (t.Status == "ENTRY" || t.Status == "PAID" || t.Status == "EXEMPTED") && 
                             !t.IsDeleted);
        
        return capacity - occupied;
    }

    public virtual async Task UpdateOccupancyAsync(int parkingZoneId, int change)
    {
        await Task.CompletedTask;
    }
}