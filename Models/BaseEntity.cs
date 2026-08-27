using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingAPI.Models;

public interface IAuditable
{
    DateTime CreatedDate { get; set; }
    int? RefCreatedBy { get; set; }
    DateTime ModifiedDate { get; set; }
    int? RefModifiedBy { get; set; }
    bool IsActive { get; set; }
}

public interface ISoftDelete
{
    bool IsDeleted { get; set; }
}

public abstract class BaseEntity : IAuditable, ISoftDelete
{
    [Key]
    public int Id { get; set; }
    
    // Multi-tenancy support
    public int? RefOrgId { get; set; }
    public int? RefHoldingId { get; set; }
    
    public DateTime CreatedDate { get; set; }
    public int? RefCreatedBy { get; set; }
    
    public DateTime ModifiedDate { get; set; }
    public int? RefModifiedBy { get; set; }
    
    // Status fields
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    
    // Concurrency token
    [Timestamp]
    public byte[]? RowVersion { get; set; }
}