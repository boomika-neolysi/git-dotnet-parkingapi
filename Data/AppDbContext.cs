using Microsoft.EntityFrameworkCore;
using ParkingAPI.Models;

namespace ParkingAPI.Data;

public class AppDbContext : DbContext
{
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor? httpContextAccessor = null)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    // Explicit table names - ALL LOWERCASE for Linux compatibility
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<RoleUserMapping> RoleUserMappings { get; set; }
    public DbSet<Org> Orgs { get; set; }
    public DbSet<Holding> Holdings { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Reference> References { get; set; }
    public DbSet<Referencelist> Referencelists { get; set; }
    public DbSet<ParkingZoneMaster> ParkingZoneMasters { get; set; }
    public DbSet<ParkingZoneCapacity> ParkingZoneCapacities { get; set; }
    public DbSet<Tariff> Tariffs { get; set; }
    public DbSet<VehicleMaster> VehicleMasters { get; set; }
    public DbSet<DriverMaster> DriverMasters { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<PaymentAdjustment> PaymentAdjustments { get; set; }
    public DbSet<Refund> Refunds { get; set; }
    public DbSet<Device> Devices { get; set; }
    public DbSet<DeviceUserMapping> DeviceUserMappings { get; set; }
    public DbSet<UserParkingZoneMapping> UserParkingZoneMappings { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    private int GetCurrentUserId()
    {
        if (_httpContextAccessor?.HttpContext?.User == null) return 0;
        var userIdClaim = _httpContextAccessor.HttpContext.User.FindFirst("userId") ?? 
                          _httpContextAccessor.HttpContext.User.FindFirst("sub");
        return userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId) ? userId : 0;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetAuditFields();
        return await base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        SetAuditFields();
        return base.SaveChanges();
    }

    private void SetAuditFields()
    {
        var currentUserId = GetCurrentUserId();
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedDate = now;
                entry.Entity.ModifiedDate = now;
                entry.Entity.IsActive = true;
                entry.Entity.IsDeleted = false;
                if (currentUserId > 0 && entry.Entity.RefCreatedBy == null)
                    entry.Entity.RefCreatedBy = currentUserId;
                if (currentUserId > 0 && entry.Entity.RefModifiedBy == null)
                    entry.Entity.RefModifiedBy = currentUserId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModifiedDate = now;
                if (currentUserId > 0)
                    entry.Entity.RefModifiedBy = currentUserId;
                
                entry.Property(x => x.CreatedDate).IsModified = false;
                entry.Property(x => x.RefCreatedBy).IsModified = false;
            }
        }

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is ISoftDelete softDelete && entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                softDelete.IsDeleted = true;
                
                if (entry.Entity is BaseEntity baseEntity)
                {
                    baseEntity.ModifiedDate = now;
                    if (currentUserId > 0)
                        baseEntity.RefModifiedBy = currentUserId;
                }
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // FORCE LOWERCASE TABLE NAMES FOR LINUX COMPATIBILITY
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<Role>().ToTable("roles");
        modelBuilder.Entity<RoleUserMapping>().ToTable("roleusermappings");
        modelBuilder.Entity<Org>().ToTable("orgs");
        modelBuilder.Entity<Holding>().ToTable("holdings");
        modelBuilder.Entity<Location>().ToTable("locations");
        modelBuilder.Entity<Reference>().ToTable("references");
        modelBuilder.Entity<Referencelist>().ToTable("referencelists");
        modelBuilder.Entity<ParkingZoneMaster>().ToTable("parkingzonemasters");
        modelBuilder.Entity<ParkingZoneCapacity>().ToTable("parkingzonecapacities");
        modelBuilder.Entity<Tariff>().ToTable("tariffs");
        modelBuilder.Entity<VehicleMaster>().ToTable("vehiclemasters");
        modelBuilder.Entity<DriverMaster>().ToTable("drivermasters");
        modelBuilder.Entity<Ticket>().ToTable("tickets");
        modelBuilder.Entity<Payment>().ToTable("payments");
        modelBuilder.Entity<PaymentAdjustment>().ToTable("paymentadjustments");
        modelBuilder.Entity<Refund>().ToTable("refunds");
        modelBuilder.Entity<Device>().ToTable("devices");
        modelBuilder.Entity<DeviceUserMapping>().ToTable("deviceusermappings");
        modelBuilder.Entity<UserParkingZoneMapping>().ToTable("userparkingzonemappings");

        // ========================================
        // USER CONFIGURATION
        // ========================================
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.UserName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.MobileNo).IsRequired().HasMaxLength(20);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.PasswordSalt).IsRequired();
            
            // Self-referential audit relationships
            entity.HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.RefCreatedBy)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.ModifiedByUser)
                .WithMany()
                .HasForeignKey(e => e.RefModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Org and Holding relationships
            entity.HasOne(e => e.Org)
                .WithMany(o => o.Users)
                .HasForeignKey(e => e.RefOrgId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.Holding)
                .WithMany(h => h.Users)
                .HasForeignKey(e => e.RefHoldingId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Indexes
            entity.HasIndex(e => e.UserName).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.MobileNo);
            entity.HasIndex(e => e.LastLoginDate);
        });

        // ========================================
        // ROLE CONFIGURATION
        // ========================================
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RoleName).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.RoleName).IsUnique();
        });

        // ========================================
        // ROLEUSERMAPPING CONFIGURATION
        // ========================================
        modelBuilder.Entity<RoleUserMapping>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.HasOne(e => e.Role)
                .WithMany(r => r.RoleUserMappings)
                .HasForeignKey(e => e.RefRoleId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.RoleUserMappings)
                .HasForeignKey(e => e.RefUserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(e => new { e.RefRoleId, e.RefUserId }).IsUnique();
        });

        // ========================================
        // ORG CONFIGURATION
        // ========================================
        modelBuilder.Entity<Org>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Mobile).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(50);
            
            entity.HasOne(e => e.Holding)
                .WithMany(h => h.Orgs)
                .HasForeignKey(e => e.RefHoldingId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.Location)
                .WithMany(l => l.Orgs)
                .HasForeignKey(e => e.RefLocationId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.PlanType)
                .WithMany(p => p.OrgsWithPlanType)
                .HasForeignKey(e => e.RefRlPlanTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.RefHoldingId);
            entity.HasIndex(e => e.RefLocationId);
        });

        // ========================================
        // HOLDING CONFIGURATION
        // ========================================
        modelBuilder.Entity<Holding>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Mobile).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(200);
            
            entity.HasOne(e => e.Location)
                .WithMany(l => l.Holdings)
                .HasForeignKey(e => e.RefLocationId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.RefLocationId);
        });

        // ========================================
        // LOCATION CONFIGURATION
        // ========================================
        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Address1).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Address2).HasMaxLength(500);
            entity.Property(e => e.Address3).HasMaxLength(500);
            entity.Property(e => e.Address4).HasMaxLength(500);
            
            entity.HasIndex(e => e.Address1);
        });

        // ========================================
        // REFERENCE CONFIGURATION
        // ========================================
        modelBuilder.Entity<Reference>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // ========================================
        // REFERENCELIST CONFIGURATION
        // ========================================
        modelBuilder.Entity<Referencelist>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            
            entity.HasOne(e => e.ParentReference)
                .WithMany(r => r.ReferenceLists)
                .HasForeignKey(e => e.RefReferenceId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.RefReferenceId);
            entity.HasIndex(e => new { e.Name, e.RefReferenceId }).IsUnique();
        });

        // ========================================
        // PARKINGZONEMASTER CONFIGURATION
        // ========================================
        modelBuilder.Entity<ParkingZoneMaster>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200);
            
            entity.HasOne(e => e.Location)
                .WithMany(l => l.ParkingZoneMasters)
                .HasForeignKey(e => e.RefLocationId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.PaymentType)
                .WithMany(p => p.ParkingZoneMastersWithPaymentType)
                .HasForeignKey(e => e.RefRlPaymentTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.TariffType)
                .WithMany(t => t.ParkingZoneMastersWithTariffType)
                .HasForeignKey(e => e.RefRlTariffTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.RefLocationId);
        });

        // ========================================
        // PARKINGZONECAPACITY CONFIGURATION
        // ========================================
        modelBuilder.Entity<ParkingZoneCapacity>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.HasOne(e => e.ParkingZoneMaster)
                .WithMany(p => p.Capacities)
                .HasForeignKey(e => e.RefParkingZoneMasterId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.VehicleType)
                .WithMany(v => v.ParkingZoneCapacitiesWithVehicleType)
                .HasForeignKey(e => e.RefRlvehicleTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => new { e.RefParkingZoneMasterId, e.RefRlvehicleTypeId }).IsUnique();
        });

        // ========================================
        // TARIFF CONFIGURATION
        // ========================================
        modelBuilder.Entity<Tariff>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Rate).HasColumnType("decimal(10,2)");
            entity.Property(e => e.DayOfWeek).HasMaxLength(20);
            
            entity.HasOne(e => e.ParkingZoneMaster)
                .WithMany(p => p.Tariffs)
                .HasForeignKey(e => e.RefParkingZoneMasterId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.VehicleType)
                .WithMany(v => v.TariffsWithVehicleType)
                .HasForeignKey(e => e.RefRlvehicleTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => new { e.RefParkingZoneMasterId, e.RefRlvehicleTypeId, e.FromHour, e.ToHour }).IsUnique();
        });

        // ========================================
        // VEHICLEMASTER CONFIGURATION
        // ========================================
        modelBuilder.Entity<VehicleMaster>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.VehicleNo).HasMaxLength(50);
            entity.Property(e => e.VehicleDesc).HasMaxLength(200);
            
            entity.HasOne(e => e.VehicleType)
                .WithMany(v => v.VehicleMastersWithType)
                .HasForeignKey(e => e.RefRlvehicleTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.VehicleNo).IsUnique();
        });

        // ========================================
        // DRIVERMASTER CONFIGURATION
        // ========================================
        modelBuilder.Entity<DriverMaster>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.PhoneNo1).IsRequired().HasMaxLength(20);
            entity.Property(e => e.PhoneNo2).HasMaxLength(20);
            
            entity.HasIndex(e => e.PhoneNo1);
            entity.HasIndex(e => e.Name);
        });

        // ========================================
        // TICKET CONFIGURATION
        // ========================================
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TicketNo).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.FeeAmount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.PrintCount).HasDefaultValue(0);
            
            entity.HasOne(e => e.VehicleMaster)
                .WithMany(v => v.Tickets)
                .HasForeignKey(e => e.RefVehicleMasterId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.ParkingZoneMaster)
                .WithMany(p => p.Tickets)
                .HasForeignKey(e => e.RefParkingZoneMasterId)
                .OnDelete(DeleteBehavior.SetNull);
            
            entity.HasOne(e => e.Tariff)
                .WithMany(t => t.Tickets)
                .HasForeignKey(e => e.RefTariffId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.DriverMaster)
                .WithMany(d => d.Tickets)
                .HasForeignKey(e => e.RefDriverMasterId)
                .OnDelete(DeleteBehavior.SetNull);
            
            entity.HasOne(e => e.Org)
                .WithMany(o => o.Tickets)
                .HasForeignKey(e => e.RefOrgId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.Holding)
                .WithMany(h => h.Tickets)
                .HasForeignKey(e => e.RefHoldingId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.ModeOfBill)
                .WithMany(m => m.TicketsWithModeOfBill)
                .HasForeignKey(e => e.RefRlmodeOfBillId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.ExemptedType)
                .WithMany(e => e.TicketsWithExemptedType)
                .HasForeignKey(e => e.RefRlexemptedTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.TicketNo).IsUnique();
            entity.HasIndex(e => e.InTime);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.RefVehicleMasterId);
            entity.HasIndex(e => e.RefParkingZoneMasterId);
        });

        // ========================================
        // PAYMENT CONFIGURATION
        // ========================================
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.TransactionRef).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(50);
            
            entity.HasOne(e => e.Ticket)
                .WithMany(t => t.Payments)
                .HasForeignKey(e => e.RefTicketId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.PaymentMode)
                .WithMany(p => p.PaymentsWithMode)
                .HasForeignKey(e => e.RefRlmodeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.TransactionRef);
            entity.HasIndex(e => e.RefTicketId);
        });

        // ========================================
        // PAYMENTADJUSTMENT CONFIGURATION
        // ========================================
        modelBuilder.Entity<PaymentAdjustment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AdjustedAmount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.PurchasedAmount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.PurchaseRefNo).HasMaxLength(200);
            
            entity.HasOne(e => e.Ticket)
                .WithMany(t => t.PaymentAdjustments)
                .HasForeignKey(e => e.RefTicketId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.PaymentMode)
                .WithMany(p => p.PaymentAdjustmentsWithMode)
                .HasForeignKey(e => e.RefRlmodeOfPaymentId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.RefTicketId);
            entity.HasIndex(e => e.PurchaseRefNo);
        });

        // ========================================
        // REFUND CONFIGURATION
        // ========================================
        modelBuilder.Entity<Refund>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Purpose).HasMaxLength(500);
            entity.Property(e => e.Mode).HasMaxLength(50);
            
            entity.HasOne(e => e.Ticket)
                .WithMany(t => t.Refunds)
                .HasForeignKey(e => e.RefTicketId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.RefTicketId);
        });

        // ========================================
        // DEVICE CONFIGURATION
        // ========================================
        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DeviceNo).HasMaxLength(100);
            entity.Property(e => e.DeviceName).HasMaxLength(200);
            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.PaperSize).HasMaxLength(50);
            
            entity.HasOne(e => e.DeviceType)
                .WithMany(d => d.DevicesWithType)
                .HasForeignKey(e => e.RefRldeviceTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.DeviceNo).IsUnique();
            entity.HasIndex(e => e.IpAddress);
        });

        // ========================================
        // DEVICEUSERMAPPING CONFIGURATION
        // ========================================
        modelBuilder.Entity<DeviceUserMapping>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.HasOne(e => e.Device)
                .WithMany(d => d.DeviceUserMappings)
                .HasForeignKey(e => e.RefDeviceId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.DeviceUserMappings)
                .HasForeignKey(e => e.RefUserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(e => new { e.RefDeviceId, e.RefUserId }).IsUnique();
        });

        // ========================================
        // USERPARKINGZONEMAPPING CONFIGURATION
        // ========================================
        modelBuilder.Entity<UserParkingZoneMapping>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.HasOne(e => e.ParkingZoneMaster)
                .WithMany(p => p.UserMappings)
                .HasForeignKey(e => e.RefParkingZoneMasterId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.UserParkingZoneMappings)
                .HasForeignKey(e => e.RefUserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(e => new { e.RefParkingZoneMasterId, e.RefUserId }).IsUnique();
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EntityType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
            entity.Property(e => e.EntityName).HasMaxLength(500);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.ChangedFields).HasMaxLength(500);
            entity.Property(e => e.OldValues).HasColumnType("json");
            entity.Property(e => e.NewValues).HasColumnType("json");
            
            entity.HasOne(e => e.PerformedByUser)
                .WithMany()
                .HasForeignKey(e => e.PerformedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
            
            entity.HasIndex(e => e.EntityType);
            entity.HasIndex(e => e.EntityId);
            entity.HasIndex(e => e.Action);
            entity.HasIndex(e => e.PerformedByUserId);
            entity.HasIndex(e => e.Timestamp);
        });        
    }
}