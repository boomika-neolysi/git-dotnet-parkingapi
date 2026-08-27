// ==================================================
// Repositories/AuditLogRepository.cs - COMPLETELY FIXED
// ==================================================
using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.DTOs.Audit;
using ParkingAPI.DTOs.Common;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;
using System.Text.Json;

namespace ParkingAPI.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogRepository(AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    
    public async Task LogAsync(AuditLog auditLog)
    {
        auditLog.Timestamp = DateTime.UtcNow;
        
        // Get IP Address
        auditLog.IpAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
        
        // Get User Agent
        auditLog.UserAgent = _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString();
        
        await _context.Set<AuditLog>().AddAsync(auditLog);
        await _context.SaveChangesAsync();
    }

    public async Task<AuditLog?> GetByIdAsync(int id)
    {
        return await _context.Set<AuditLog>()
            .Include(a => a.PerformedByUser)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<PaginatedResult<AuditLogDto>> GetPagedAsync(AuditLogQueryParameters parameters)
    {
        var query = _context.Set<AuditLog>()
            .Include(a => a.PerformedByUser)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(parameters.EntityType))
            query = query.Where(a => a.EntityType == parameters.EntityType);

        if (!string.IsNullOrEmpty(parameters.Action))
            query = query.Where(a => a.Action == parameters.Action);

        if (parameters.UserId.HasValue)
            query = query.Where(a => a.PerformedByUserId == parameters.UserId.Value);

        if (parameters.EntityId.HasValue)
            query = query.Where(a => a.EntityId == parameters.EntityId.Value);

        if (parameters.FromDate.HasValue)
            query = query.Where(a => a.Timestamp >= parameters.FromDate.Value);

        if (parameters.ToDate.HasValue)
            query = query.Where(a => a.Timestamp <= parameters.ToDate.Value);

        // Apply search
        if (!string.IsNullOrEmpty(parameters.SearchTerm))
        {
            query = query.Where(a => a.EntityType.Contains(parameters.SearchTerm) ||
                                     a.Action.Contains(parameters.SearchTerm) ||
                                     (a.EntityName != null && a.EntityName.Contains(parameters.SearchTerm)));
        }

        // Apply sorting - Fixed: Use IOrderedQueryable properly
        IOrderedQueryable<AuditLog> orderedQuery;
        
        if (!string.IsNullOrEmpty(parameters.SortBy))
        {
            orderedQuery = parameters.SortDescending
                ? query.OrderByDescending(a => EF.Property<object>(a, parameters.SortBy))
                : query.OrderBy(a => EF.Property<object>(a, parameters.SortBy));
        }
        else
        {
            orderedQuery = query.OrderByDescending(a => a.Timestamp);
        }

        var totalCount = await orderedQuery.CountAsync();
        var items = await orderedQuery
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        var dtos = items.Select(a => new AuditLogDto
        {
            Id = a.Id,
            EntityType = a.EntityType,
            EntityId = a.EntityId,
            EntityName = a.EntityName,
            Action = a.Action,
            OldValues = a.OldValues,
            NewValues = a.NewValues,
            ChangedFields = a.ChangedFields,
            PerformedByUserId = a.PerformedByUserId,
            PerformedByUserName = a.PerformedByUser?.UserName,
            IpAddress = a.IpAddress,
            UserAgent = a.UserAgent,
            Timestamp = a.Timestamp
        }).ToList();

        return new PaginatedResult<AuditLogDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
    }

    public async Task<AuditLogSummaryDto> GetSummaryAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _context.Set<AuditLog>().AsQueryable();

        if (fromDate.HasValue)
            query = query.Where(a => a.Timestamp >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(a => a.Timestamp <= toDate.Value);

        var totalCount = await query.CountAsync();

        var actionsByType = await query
            .GroupBy(a => a.Action)
            .Select(g => new { Action = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Action, g => g.Count);

        var entitiesByType = await query
            .GroupBy(a => a.EntityType)
            .Select(g => new { EntityType = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.EntityType, g => g.Count);

        var actionsByUser = await query
            .Where(a => a.PerformedByUserId.HasValue)
            .GroupBy(a => a.PerformedByUserId!.Value)
            .Select(g => new { UserId = g.Key, Count = g.Count(), UserName = g.First().PerformedByUserName ?? "Unknown" })
            .ToDictionaryAsync(g => g.UserName, g => g.Count);

        var recentActivities = await query
            .OrderByDescending(a => a.Timestamp)
            .Take(20)
            .Select(a => new AuditLogDto
            {
                Id = a.Id,
                EntityType = a.EntityType,
                EntityId = a.EntityId,
                EntityName = a.EntityName,
                Action = a.Action,
                PerformedByUserName = a.PerformedByUserName,
                Timestamp = a.Timestamp
            })
            .ToListAsync();

        return new AuditLogSummaryDto
        {
            TotalEntries = totalCount,
            ActionsByType = actionsByType,
            EntitiesByType = entitiesByType,
            ActionsByUser = actionsByUser,
            RecentActivities = recentActivities
        };
    }

    public async Task<IEnumerable<AuditLogDto>> GetByEntityAsync(string entityType, int entityId, int? limit = null)
    {
        var query = _context.Set<AuditLog>()
            .Where(a => a.EntityType == entityType && a.EntityId == entityId)
            .OrderByDescending(a => a.Timestamp);

        IQueryable<AuditLog> finalQuery = query;
        
        if (limit.HasValue)
            finalQuery = query.Take(limit.Value);

        var items = await finalQuery.ToListAsync();

        return items.Select(a => new AuditLogDto
        {
            Id = a.Id,
            EntityType = a.EntityType,
            EntityId = a.EntityId,
            EntityName = a.EntityName,
            Action = a.Action,
            OldValues = a.OldValues,
            NewValues = a.NewValues,
            ChangedFields = a.ChangedFields,
            PerformedByUserId = a.PerformedByUserId,
            PerformedByUserName = a.PerformedByUserName,
            IpAddress = a.IpAddress,
            UserAgent = a.UserAgent,
            Timestamp = a.Timestamp
        });
    }

    public async Task<IEnumerable<AuditLogDto>> GetByUserAsync(int userId, int? limit = null)
    {
        var query = _context.Set<AuditLog>()
            .Where(a => a.PerformedByUserId == userId)
            .OrderByDescending(a => a.Timestamp);

        IQueryable<AuditLog> finalQuery = query;
        
        if (limit.HasValue)
            finalQuery = query.Take(limit.Value);

        var items = await finalQuery.ToListAsync();

        return items.Select(a => new AuditLogDto
        {
            Id = a.Id,
            EntityType = a.EntityType,
            EntityId = a.EntityId,
            EntityName = a.EntityName,
            Action = a.Action,
            OldValues = a.OldValues,
            NewValues = a.NewValues,
            ChangedFields = a.ChangedFields,
            PerformedByUserId = a.PerformedByUserId,
            PerformedByUserName = a.PerformedByUserName,
            IpAddress = a.IpAddress,
            UserAgent = a.UserAgent,
            Timestamp = a.Timestamp
        });
    }

    public async Task<int> GetCountAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _context.Set<AuditLog>().AsQueryable();

        if (fromDate.HasValue)
            query = query.Where(a => a.Timestamp >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(a => a.Timestamp <= toDate.Value);

        return await query.CountAsync();
    }
}