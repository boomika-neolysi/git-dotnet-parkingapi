using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ParkingAPI.Interfaces;
using ParkingAPI.Repositories;
using ParkingAPI.Services;
using ParkingAPI.Validators;
using ParkingAPI.Mappings;
using ParkingAPI.Helpers;
using ParkingAPI.Models;

namespace ParkingAPI;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // ========================================
        // Generic Repository
        // ========================================
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        
        // ========================================
        // Specific Repositories
        // ========================================
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOrgRepository, OrgRepository>();
        services.AddScoped<IHoldingRepository, HoldingRepository>();
        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IReferenceRepository, ReferenceRepository>();
        services.AddScoped<IReferencelistRepository, ReferencelistRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        
        // Generic repositories for all entities
        services.AddScoped<IGenericRepository<Holding>, GenericRepository<Holding>>();
        services.AddScoped<IGenericRepository<Location>, GenericRepository<Location>>();
        services.AddScoped<IGenericRepository<Role>, GenericRepository<Role>>();
        services.AddScoped<IGenericRepository<Reference>, GenericRepository<Reference>>();
        services.AddScoped<IGenericRepository<Referencelist>, GenericRepository<Referencelist>>();
        services.AddScoped<IGenericRepository<ParkingZoneMaster>, GenericRepository<ParkingZoneMaster>>();
        services.AddScoped<IGenericRepository<ParkingZoneCapacity>, GenericRepository<ParkingZoneCapacity>>();
        services.AddScoped<IGenericRepository<Tariff>, GenericRepository<Tariff>>();
        services.AddScoped<IGenericRepository<VehicleMaster>, GenericRepository<VehicleMaster>>();
        services.AddScoped<IGenericRepository<DriverMaster>, GenericRepository<DriverMaster>>();
        services.AddScoped<IGenericRepository<Ticket>, GenericRepository<Ticket>>();
        services.AddScoped<IGenericRepository<Payment>, GenericRepository<Payment>>();
        services.AddScoped<IGenericRepository<PaymentAdjustment>, GenericRepository<PaymentAdjustment>>();
        services.AddScoped<IGenericRepository<Refund>, GenericRepository<Refund>>();
        services.AddScoped<IGenericRepository<Device>, GenericRepository<Device>>();
        services.AddScoped<IGenericRepository<RoleUserMapping>, GenericRepository<RoleUserMapping>>();
        services.AddScoped<IGenericRepository<UserParkingZoneMapping>, GenericRepository<UserParkingZoneMapping>>();
        services.AddScoped<IGenericRepository<DeviceUserMapping>, GenericRepository<DeviceUserMapping>>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IGenericRepository<PaymentAdjustment>, GenericRepository<PaymentAdjustment>>();
        services.AddScoped<IGenericRepository<Refund>, GenericRepository<Refund>>();
        
        // ========================================
        // Services
        // ========================================
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IOrgService, OrgService>();
        services.AddScoped<IHoldingService, HoldingService>();
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IReferenceService, ReferenceService>();
        services.AddScoped<IReferencelistService, ReferencelistService>();
        services.AddScoped<IParkingZoneMasterService, ParkingZoneMasterService>();
        services.AddScoped<IParkingZoneCapacityService, ParkingZoneCapacityService>();
        services.AddScoped<ITariffService, TariffService>();
        services.AddScoped<IVehicleMasterService, VehicleMasterService>();
        services.AddScoped<IDriverMasterService, DriverMasterService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IPaymentAdjustmentService, PaymentAdjustmentService>();
        services.AddScoped<IRefundService, RefundService>();
        services.AddScoped<IDeviceService, DeviceService>();
        services.AddScoped<IRoleUserMappingService, RoleUserMappingService>();
        services.AddScoped<IUserParkingZoneMappingService, UserParkingZoneMappingService>();
        services.AddScoped<IDeviceUserMappingService, DeviceUserMappingService>();
        services.AddScoped<IOccupancyService, OccupancyService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        
        // ========================================
        // File Storage Service (ADD THIS!)
        // ========================================
        services.AddScoped<IFileStorageService, FileStorageService>();
        
        // ========================================
        // Validators
        // ========================================
        services.AddScoped<UserCreateValidator>();
        services.AddScoped<UserUpdateValidator>();
        services.AddScoped<OrgCreateValidator>();
        services.AddScoped<OrgUpdateValidator>();
        services.AddScoped<HoldingCreateValidator>();
        services.AddScoped<HoldingUpdateValidator>();
        services.AddScoped<ReferenceCreateValidator>();
        services.AddScoped<TariffCreateValidator>();
        services.AddScoped<EntryTicketValidator>();
        services.AddScoped<ExitTicketValidator>();
        services.AddScoped<DeviceCreateValidator>();
        services.AddScoped<PaymentAdjustmentCreateValidator>();
        services.AddScoped<RefundCreateValidator>();
        
        // ========================================
        // Helpers
        // ========================================
        services.AddScoped<PasswordHelper>();
        
        // ========================================
        // AutoMapper
        // ========================================
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>(), typeof(MappingProfile).Assembly);
        
        return services;
    }
}