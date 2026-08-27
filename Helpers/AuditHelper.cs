// ==================================================
// Helpers/AuditHelper.cs 
// ==================================================
using Microsoft.EntityFrameworkCore;
using ParkingAPI.DTOs.Common;  
using ParkingAPI.Interfaces;   
using ParkingAPI.Models;
using System.Text.Json;

namespace ParkingAPI.Helpers;

public static class AuditHelper
{
    public static string SerializeChanges(Dictionary<string, object> changes)
    {
        return JsonSerializer.Serialize(changes);
    }

    public static string GetChangedFields(Dictionary<string, object> changes)
    {
        return string.Join(", ", changes.Keys);
    }

    public static async Task LogEntityChange<T>(
        IAuditLogRepository auditLogRepository,
        T? oldEntity,
        T newEntity,
        string action,
        int? userId,
        string? userName) where T : BaseEntity
    {
        var entityType = typeof(T).Name;
        var changes = new Dictionary<string, object>();
        var oldValues = new Dictionary<string, object>();
        var newValues = new Dictionary<string, object>();

        if (oldEntity != null)
        {
            foreach (var property in typeof(T).GetProperties())
            {
                if (property.Name == "RowVersion" || property.Name == "CreatedDate" || 
                    property.Name == "ModifiedDate" || property.Name == "RefCreatedBy" || 
                    property.Name == "RefModifiedBy" || property.Name == "Id")
                    continue;

                var oldValue = property.GetValue(oldEntity);
                var newValue = property.GetValue(newEntity);

                if (!Equals(oldValue, newValue))
                {
                    changes[property.Name] = newValue ?? "NULL";
                    oldValues[property.Name] = oldValue ?? "NULL";
                    newValues[property.Name] = newValue ?? "NULL";
                }
            }
        }

        var auditLog = new AuditLog
        {
            EntityType = entityType,
            EntityId = newEntity.Id,
            EntityName = GetEntityName(newEntity),
            Action = action,
            OldValues = oldValues.Any() ? JsonSerializer.Serialize(oldValues) : null,
            NewValues = newValues.Any() ? JsonSerializer.Serialize(newValues) : null,
            ChangedFields = changes.Any() ? string.Join(", ", changes.Keys) : null,
            PerformedByUserId = userId,
            PerformedByUserName = userName,
            Timestamp = DateTime.UtcNow
        };

        await auditLogRepository.LogAsync(auditLog);
    }

    private static string? GetEntityName<T>(T entity) where T : BaseEntity
    {
        // Try to get Name property
        var nameProp = typeof(T).GetProperty("Name");
        if (nameProp != null)
            return nameProp.GetValue(entity)?.ToString();

        // Try to get UserName for User entity
        var userNameProp = typeof(T).GetProperty("UserName");
        if (userNameProp != null)
            return userNameProp.GetValue(entity)?.ToString();

        // Try to get VehicleNo for VehicleMaster
        var vehicleNoProp = typeof(T).GetProperty("VehicleNo");
        if (vehicleNoProp != null)
            return vehicleNoProp.GetValue(entity)?.ToString();

        // Try to get TicketNo for Ticket
        var ticketNoProp = typeof(T).GetProperty("TicketNo");
        if (ticketNoProp != null)
            return ticketNoProp.GetValue(entity)?.ToString();

        return null;
    }
}