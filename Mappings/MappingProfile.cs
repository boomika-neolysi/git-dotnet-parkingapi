// ==================================================
// ParkingAPI/Mappings/MappingProfile.cs 
// ==================================================
using AutoMapper;
using ParkingAPI.DTOs.Device;
using ParkingAPI.DTOs.DeviceUserMapping;
using ParkingAPI.DTOs.DriverMaster;
using ParkingAPI.DTOs.Holding;
using ParkingAPI.DTOs.Location;
using ParkingAPI.DTOs.Org;
using ParkingAPI.DTOs.ParkingZoneCapacity;
using ParkingAPI.DTOs.ParkingZoneMaster;
using ParkingAPI.DTOs.Payment;
using ParkingAPI.DTOs.PaymentAdjustment;
using ParkingAPI.DTOs.Reference;
using ParkingAPI.DTOs.Referencelist;
using ParkingAPI.DTOs.Refund;
using ParkingAPI.DTOs.Role;
using ParkingAPI.DTOs.RoleUserMapping;
using ParkingAPI.DTOs.Tariff;
using ParkingAPI.DTOs.Ticket;
using ParkingAPI.DTOs.User;
using ParkingAPI.DTOs.UserParkingZoneMapping;
using ParkingAPI.DTOs.VehicleMaster;
using ParkingAPI.Models;

namespace ParkingAPI.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        AllowNullDestinationValues = true;
        AllowNullCollections = true;

        // ========================================
        // USER MAPPINGS (User has audit navigation)
        // ========================================
        CreateMap<UserCreateDto, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedByUser, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedByUser, opt => opt.Ignore())
            .ForMember(dest => dest.Org, opt => opt.Ignore())
            .ForMember(dest => dest.Holding, opt => opt.Ignore())
            .ForMember(dest => dest.RoleUserMappings, opt => opt.Ignore())
            .ForMember(dest => dest.UserParkingZoneMappings, opt => opt.Ignore())
            .ForMember(dest => dest.DeviceUserMappings, opt => opt.Ignore());

        CreateMap<UserUpdateDto, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordSalt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedByUser, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedByUser, opt => opt.Ignore())
            .ForMember(dest => dest.Org, opt => opt.Ignore())
            .ForMember(dest => dest.Holding, opt => opt.Ignore())
            .ForMember(dest => dest.RoleUserMappings, opt => opt.Ignore())
            .ForMember(dest => dest.UserParkingZoneMappings, opt => opt.Ignore())
            .ForMember(dest => dest.DeviceUserMappings, opt => opt.Ignore());

        // Map Org to UserOrgDto
        CreateMap<Org, UserOrgDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.Mobile))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

        // Map Holding to UserHoldingDto
        CreateMap<Holding, UserHoldingDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.Mobile))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

        // Map User to UserCreatedByDto and UserModifiedByDto
        CreateMap<User, UserCreatedByDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));

        CreateMap<User, UserModifiedByDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));

        // Map Role to UserRoleDto
        CreateMap<Role, UserRoleDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.RoleName))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

        // Map ParkingZoneMaster to UserParkingZoneDto
        CreateMap<ParkingZoneMaster, UserParkingZoneDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

        // Map Device to UserDeviceDto
        CreateMap<Device, UserDeviceDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.DeviceNo, opt => opt.MapFrom(src => src.DeviceNo))
            .ForMember(dest => dest.DeviceName, opt => opt.MapFrom(src => src.DeviceName))
            .ForMember(dest => dest.IpAddress, opt => opt.MapFrom(src => src.IpAddress));

        // Main User to UserResponseDto mapping
        CreateMap<User, UserResponseDto>()
            .ForMember(dest => dest.Org, opt => opt.MapFrom(src => src.Org))
            .ForMember(dest => dest.Holding, opt => opt.MapFrom(src => src.Holding))
            .ForMember(dest => dest.CreatedByUser, opt => opt.MapFrom(src => src.CreatedByUser))
            .ForMember(dest => dest.ModifiedByUser, opt => opt.MapFrom(src => src.ModifiedByUser))
            .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.RoleUserMappings.Select(rum => rum.Role)))
            .ForMember(dest => dest.ParkingZones, opt => opt.MapFrom(src => src.UserParkingZoneMappings.Select(upzm => upzm.ParkingZoneMaster)))
            .ForMember(dest => dest.Devices, opt => opt.MapFrom(src => src.DeviceUserMappings.Select(dum => dum.Device)));

        CreateMap<User, UserListDto>()
            .ForMember(dest => dest.OrgName, opt => opt.MapFrom(src => src.Org != null ? src.Org.Name : null))
            .ForMember(dest => dest.HoldingName, opt => opt.MapFrom(src => src.Holding != null ? src.Holding.Name : null))
            .ForMember(dest => dest.RoleNames, opt => opt.MapFrom(src => src.RoleUserMappings.Where(rum => rum.Role != null).Select(rum => rum.Role!.RoleName)));

        CreateMap<User, UserDetailDto>().IncludeBase<User, UserResponseDto>();

        // ========================================
        // VEHICLE MASTER MAPPINGS - NO AUDIT USERS
        // ========================================
        CreateMap<VehicleMasterCreateDto, VehicleMaster>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Tickets, opt => opt.Ignore())
            .ForMember(dest => dest.VehicleType, opt => opt.Ignore());

        CreateMap<VehicleMasterUpdateDto, VehicleMaster>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        // Map Referencelist to VehicleMasterVehicleTypeDto
        CreateMap<Referencelist, VehicleMasterVehicleTypeDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

        // Main VehicleMaster to VehicleMasterResponseDto mapping - NO CreatedByUser/ModifiedByUser
        CreateMap<VehicleMaster, VehicleMasterResponseDto>()
            .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src => src.VehicleType));

        CreateMap<VehicleMaster, VehicleMasterListDto>()
            .ForMember(dest => dest.VehicleTypeName, opt => opt.MapFrom(src => src.VehicleType != null ? src.VehicleType.Name : null));

        // ========================================
        // ORG MAPPINGS
        // ========================================
        CreateMap<OrgCreateDto, Org>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Users, opt => opt.Ignore())
            .ForMember(dest => dest.ParkingZoneMasters, opt => opt.Ignore())
            .ForMember(dest => dest.Tickets, opt => opt.Ignore())
            .ForMember(dest => dest.Tariffs, opt => opt.Ignore());

        CreateMap<OrgUpdateDto, Org>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<Org, OrgResponseDto>()
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location))
            .ForMember(dest => dest.Holding, opt => opt.MapFrom(src => src.Holding))
            .ForMember(dest => dest.PlanType, opt => opt.MapFrom(src => src.PlanType));

        CreateMap<Org, OrgListDto>()
            .ForMember(dest => dest.HoldingName, opt => opt.MapFrom(src => src.Holding != null ? src.Holding.Name : null))
            .ForMember(dest => dest.LocationAddress, opt => opt.MapFrom(src => src.Location != null ? src.Location.Address1 : null))
            .ForMember(dest => dest.PlanTypeName, opt => opt.MapFrom(src => src.PlanType != null ? src.PlanType.Name : null));

        // ========================================
        // HOLDING MAPPINGS
        // ========================================
        CreateMap<HoldingCreateDto, Holding>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Orgs, opt => opt.Ignore())
            .ForMember(dest => dest.Users, opt => opt.Ignore())
            .ForMember(dest => dest.Tickets, opt => opt.Ignore())
            .ForMember(dest => dest.ParkingZoneMasters, opt => opt.Ignore())
            .ForMember(dest => dest.Tariffs, opt => opt.Ignore());

        CreateMap<HoldingUpdateDto, Holding>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<Holding, HoldingResponseDto>()
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location));

        CreateMap<Holding, HoldingListDto>()
            .ForMember(dest => dest.LocationAddress, opt => opt.MapFrom(src => src.Location != null ? src.Location.Address1 : null));

        // ========================================
        // LOCATION MAPPINGS
        // ========================================
        CreateMap<LocationCreateDto, Location>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Orgs, opt => opt.Ignore())
            .ForMember(dest => dest.ParkingZoneMasters, opt => opt.Ignore())
            .ForMember(dest => dest.Holdings, opt => opt.Ignore());

        CreateMap<LocationUpdateDto, Location>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<Location, LocationResponseDto>();
        CreateMap<Location, LocationListDto>();

        // ========================================
        // ROLE MAPPINGS
        // ========================================
        CreateMap<RoleCreateDto, Role>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RoleUserMappings, opt => opt.Ignore());

        CreateMap<RoleUpdateDto, Role>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<Role, RoleResponseDto>();
        CreateMap<Role, RoleListDto>();

        // ========================================
        // REFERENCE MAPPINGS
        // ========================================
        CreateMap<ReferenceCreateDto, Reference>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.ReferenceLists, opt => opt.Ignore());

        CreateMap<ReferenceUpdateDto, Reference>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        // ADD THIS MISSING MAPPING - Referencelist to ReferenceListChildDto
        CreateMap<Referencelist, ReferencelistChildDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

        CreateMap<Reference, ReferenceResponseDto>()
            .ForMember(dest => dest.ReferenceLists, opt => opt.MapFrom(src => src.ReferenceLists));

        CreateMap<Reference, ReferenceListDto>();

        // ========================================
        // REFERENCELIST MAPPINGS
        // ========================================
        CreateMap<ReferencelistCreateDto, Referencelist>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Children, opt => opt.Ignore())
            .ForMember(dest => dest.OrgsWithPlanType, opt => opt.Ignore())
            .ForMember(dest => dest.DevicesWithType, opt => opt.Ignore())
            .ForMember(dest => dest.ParkingZoneCapacitiesWithVehicleType, opt => opt.Ignore())
            .ForMember(dest => dest.ParkingZoneMastersWithPaymentType, opt => opt.Ignore())
            .ForMember(dest => dest.ParkingZoneMastersWithTariffType, opt => opt.Ignore())
            .ForMember(dest => dest.PaymentsWithMode, opt => opt.Ignore())
            .ForMember(dest => dest.PaymentAdjustmentsWithMode, opt => opt.Ignore())
            .ForMember(dest => dest.TariffsWithVehicleType, opt => opt.Ignore())
            .ForMember(dest => dest.TicketsWithModeOfBill, opt => opt.Ignore())
            .ForMember(dest => dest.TicketsWithExemptedType, opt => opt.Ignore())
            .ForMember(dest => dest.VehicleMastersWithType, opt => opt.Ignore());

        CreateMap<ReferencelistUpdateDto, Referencelist>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<Referencelist, ReferencelistResponseDto>()
            .ForMember(dest => dest.ParentReference, opt => opt.MapFrom(src => src.ParentReference))
            .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children))
            .ForMember(dest => dest.CreatedByUser, opt => opt.Ignore())  
            .ForMember(dest => dest.ModifiedByUser, opt => opt.Ignore());

        CreateMap<Referencelist, ReferencelistListDto>()
            .ForMember(dest => dest.ParentReferenceName, opt => opt.MapFrom(src => src.ParentReference != null ? src.ParentReference.Name : null));

        // ========================================
        // PARKINGZONEMASTER MAPPINGS
        // ========================================
        CreateMap<ParkingZoneMasterCreateDto, ParkingZoneMaster>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Capacities, opt => opt.Ignore())
            .ForMember(dest => dest.Tariffs, opt => opt.Ignore())
            .ForMember(dest => dest.Tickets, opt => opt.Ignore())
            .ForMember(dest => dest.UserMappings, opt => opt.Ignore());

        CreateMap<ParkingZoneMasterUpdateDto, ParkingZoneMaster>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<ParkingZoneMaster, ParkingZoneMasterResponseDto>()
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location))
            .ForMember(dest => dest.PaymentType, opt => opt.MapFrom(src => src.PaymentType))
            .ForMember(dest => dest.TariffType, opt => opt.MapFrom(src => src.TariffType));

        CreateMap<ParkingZoneMaster, ParkingZoneMasterListDto>()
            .ForMember(dest => dest.LocationAddress, opt => opt.MapFrom(src => src.Location != null ? src.Location.Address1 : null))
            .ForMember(dest => dest.PaymentTypeName, opt => opt.MapFrom(src => src.PaymentType != null ? src.PaymentType.Name : null))
            .ForMember(dest => dest.TariffTypeName, opt => opt.MapFrom(src => src.TariffType != null ? src.TariffType.Name : null));

        // ========================================
        // PARKINGZONECAPACITY MAPPINGS
        // ========================================
        CreateMap<ParkingZoneCapacityCreateDto, ParkingZoneCapacity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<ParkingZoneCapacityUpdateDto, ParkingZoneCapacity>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<ParkingZoneCapacity, ParkingZoneCapacityResponseDto>()
            .ForMember(dest => dest.ParkingZoneMaster, opt => opt.MapFrom(src => src.ParkingZoneMaster))
            .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src => src.VehicleType));

        CreateMap<ParkingZoneCapacity, ParkingZoneCapacityListDto>()
            .ForMember(dest => dest.ParkingZoneName, opt => opt.MapFrom(src => src.ParkingZoneMaster != null ? src.ParkingZoneMaster.Name : null))
            .ForMember(dest => dest.VehicleTypeName, opt => opt.MapFrom(src => src.VehicleType != null ? src.VehicleType.Name : null));

        // ========================================
        // TARIFF MAPPINGS
        // ========================================
        CreateMap<TariffCreateDto, Tariff>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Tickets, opt => opt.Ignore());

        CreateMap<TariffUpdateDto, Tariff>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<Tariff, TariffResponseDto>()
            .ForMember(dest => dest.ParkingZoneMaster, opt => opt.MapFrom(src => src.ParkingZoneMaster))
            .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src => src.VehicleType));

        CreateMap<Tariff, TariffListDto>()
            .ForMember(dest => dest.ParkingZoneName, opt => opt.MapFrom(src => src.ParkingZoneMaster != null ? src.ParkingZoneMaster.Name : null))
            .ForMember(dest => dest.VehicleTypeName, opt => opt.MapFrom(src => src.VehicleType != null ? src.VehicleType.Name : null));

        // ========================================
        // DRIVERMASTER MAPPINGS
        // ========================================
        CreateMap<DriverMasterCreateDto, DriverMaster>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Tickets, opt => opt.Ignore());

        CreateMap<DriverMasterUpdateDto, DriverMaster>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<DriverMaster, DriverMasterResponseDto>();
        CreateMap<DriverMaster, DriverMasterListDto>();

        // ========================================
        // TICKET MAPPINGS
        // ========================================
        CreateMap<EntryTicketRequestDto, Ticket>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TicketNo, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.PrintCount, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.FeeAmount, opt => opt.Ignore())
            .ForMember(dest => dest.IsAdjusted, opt => opt.Ignore())
            .ForMember(dest => dest.OutTime, opt => opt.Ignore())
            .ForMember(dest => dest.Payments, opt => opt.Ignore())
            .ForMember(dest => dest.PaymentAdjustments, opt => opt.Ignore())
            .ForMember(dest => dest.Refunds, opt => opt.Ignore())
            .ForMember(dest => dest.Org, opt => opt.Ignore())
            .ForMember(dest => dest.Holding, opt => opt.Ignore())
            .ForMember(dest => dest.RowVersion, opt => opt.Ignore())
            .ForMember(dest => dest.InTime, opt => opt.MapFrom(src => src.EntryTime ?? DateTime.UtcNow))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Notes))
            .ForMember(dest => dest.RefVehicleMasterId, opt => opt.Ignore())
            .ForMember(dest => dest.RefDriverMasterId, opt => opt.MapFrom(src => src.DriverId))
            .ForMember(dest => dest.RefParkingZoneMasterId, opt => opt.MapFrom(src => src.ParkingZoneId))
            .ForMember(dest => dest.RefTariffId, opt => opt.MapFrom(src => src.TariffId))
            .ForMember(dest => dest.IsExempted, opt => opt.MapFrom(src => src.IsExempted))
            .ForMember(dest => dest.RefRlexemptedTypeId, opt => opt.MapFrom(src => src.ExemptedTypeId))
            .ForMember(dest => dest.RefRlmodeOfBillId, opt => opt.MapFrom(src => src.ModeOfBillId));

        CreateMap<TicketUpdateDto, Ticket>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<Ticket, TicketResponseDto>()
            .ForMember(dest => dest.VehicleMaster, opt => opt.MapFrom(src => src.VehicleMaster))
            .ForMember(dest => dest.ParkingZoneMaster, opt => opt.MapFrom(src => src.ParkingZoneMaster))
            .ForMember(dest => dest.Tariff, opt => opt.MapFrom(src => src.Tariff))
            .ForMember(dest => dest.DriverMaster, opt => opt.MapFrom(src => src.DriverMaster))
            .ForMember(dest => dest.ModeOfBill, opt => opt.MapFrom(src => src.ModeOfBill))
            .ForMember(dest => dest.ExemptedType, opt => opt.MapFrom(src => src.ExemptedType))
            .ForMember(dest => dest.Org, opt => opt.MapFrom(src => src.Org))
            .ForMember(dest => dest.Holding, opt => opt.MapFrom(src => src.Holding))
            .ForMember(dest => dest.Payments, opt => opt.MapFrom(src => src.Payments))
            .ForMember(dest => dest.PaymentAdjustments, opt => opt.MapFrom(src => src.PaymentAdjustments))
            .ForMember(dest => dest.Refunds, opt => opt.MapFrom(src => src.Refunds));

        CreateMap<Ticket, TicketListDto>()
            .ForMember(dest => dest.VehicleNumber, opt => opt.MapFrom(src => src.VehicleMaster != null ? src.VehicleMaster.VehicleNo : null))
            .ForMember(dest => dest.ParkingZoneName, opt => opt.MapFrom(src => src.ParkingZoneMaster != null ? src.ParkingZoneMaster.Name : null))
            .ForMember(dest => dest.DriverName, opt => opt.MapFrom(src => src.DriverMaster != null ? src.DriverMaster.Name : null));

        // ========================================
        // PAYMENT MAPPINGS
        // ========================================
        CreateMap<PaymentCreateDto, Payment>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Ticket, opt => opt.Ignore());

        CreateMap<PaymentUpdateDto, Payment>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<Payment, PaymentResponseDto>()
            .ForMember(dest => dest.Ticket, opt => opt.MapFrom(src => src.Ticket))
            .ForMember(dest => dest.PaymentMode, opt => opt.MapFrom(src => src.PaymentMode));

        CreateMap<Payment, PaymentListDto>()
            .ForMember(dest => dest.TicketNumber, opt => opt.MapFrom(src => src.Ticket != null ? src.Ticket.TicketNo : null))
            .ForMember(dest => dest.PaymentModeName, opt => opt.MapFrom(src => src.PaymentMode != null ? src.PaymentMode.Name : null));

        // ========================================
        // DEVICE MAPPINGS
        // ========================================
        CreateMap<DeviceCreateDto, Device>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.DeviceType, opt => opt.Ignore())
            .ForMember(dest => dest.DeviceUserMappings, opt => opt.Ignore());

        CreateMap<DeviceUpdateDto, Device>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<Device, DeviceResponseDto>()
            .ForMember(dest => dest.DeviceType, opt => opt.MapFrom(src => src.DeviceType));

        CreateMap<Device, DeviceListDto>()
            .ForMember(dest => dest.DeviceTypeName, opt => opt.MapFrom(src => src.DeviceType != null ? src.DeviceType.Name : null));

        // ========================================
        // PAYMENTADJUSTMENT MAPPINGS
        // ========================================
        CreateMap<PaymentAdjustmentCreateDto, PaymentAdjustment>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Ticket, opt => opt.Ignore());

        CreateMap<PaymentAdjustmentUpdateDto, PaymentAdjustment>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<PaymentAdjustment, PaymentAdjustmentResponseDto>()
            .ForMember(dest => dest.Ticket, opt => opt.MapFrom(src => src.Ticket))
            .ForMember(dest => dest.PaymentMode, opt => opt.MapFrom(src => src.PaymentMode));

        CreateMap<PaymentAdjustment, PaymentAdjustmentListDto>()
            .ForMember(dest => dest.TicketNumber, opt => opt.MapFrom(src => src.Ticket != null ? src.Ticket.TicketNo : null))
            .ForMember(dest => dest.PaymentModeName, opt => opt.MapFrom(src => src.PaymentMode != null ? src.PaymentMode.Name : null));

        // ========================================
        // REFUND MAPPINGS
        // ========================================
        CreateMap<RefundCreateDto, Refund>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Ticket, opt => opt.Ignore());

        CreateMap<RefundUpdateDto, Refund>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RefCreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RefModifiedBy, opt => opt.Ignore());

        CreateMap<Refund, RefundResponseDto>()
            .ForMember(dest => dest.Ticket, opt => opt.MapFrom(src => src.Ticket));

        CreateMap<Refund, RefundListDto>()
            .ForMember(dest => dest.TicketNumber, opt => opt.MapFrom(src => src.Ticket != null ? src.Ticket.TicketNo : null));

        // ========================================
        // MAPPING ENTITY MAPPINGS (Many-to-Many)
        // ========================================
        CreateMap<RoleUserMapping, RoleUserMappingResponseDto>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User));

        CreateMap<UserParkingZoneMapping, UserParkingZoneMappingResponseDto>()
            .ForMember(dest => dest.ParkingZoneMaster, opt => opt.MapFrom(src => src.ParkingZoneMaster))
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User));

        CreateMap<DeviceUserMapping, DeviceUserMappingResponseDto>()
            .ForMember(dest => dest.Device, opt => opt.MapFrom(src => src.Device))
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User));

        // ========================================
        // NESTED OBJECT DTO MAPPINGS
        // ========================================
        CreateMap<Org, OrgHoldingDto>();
        CreateMap<Holding, OrgHoldingDto>();
        CreateMap<Location, OrgLocationDto>();
        CreateMap<Referencelist, OrgPlanTypeDto>();
        CreateMap<User, OrgUserDto>();
        CreateMap<Location, HoldingLocationDto>();
        CreateMap<User, HoldingUserDto>();
        CreateMap<User, LocationUserDto>();
        CreateMap<User, RoleUserDto>();
        CreateMap<Reference, ReferencelistReferenceDto>();
        CreateMap<Location, ParkingZoneMasterLocationDto>();
        CreateMap<Referencelist, ParkingZoneMasterPaymentTypeDto>();
        CreateMap<Referencelist, ParkingZoneMasterTariffTypeDto>();
        CreateMap<ParkingZoneMaster, ParkingZoneCapacityParkingZoneDto>();
        CreateMap<Referencelist, ParkingZoneCapacityVehicleTypeDto>();
        CreateMap<ParkingZoneMaster, TariffParkingZoneDto>();
        CreateMap<Referencelist, TariffVehicleTypeDto>();
        CreateMap<VehicleMaster, TicketVehicleMasterDto>();
        CreateMap<ParkingZoneMaster, TicketParkingZoneDto>();
        CreateMap<Tariff, TicketTariffDto>();
        CreateMap<DriverMaster, TicketDriverDto>();
        CreateMap<Referencelist, TicketModeOfBillDto>();
        CreateMap<Referencelist, TicketExemptedTypeDto>();
        CreateMap<Org, TicketOrgDto>();
        CreateMap<Holding, TicketHoldingDto>();
        CreateMap<User, TicketUserDto>();
        CreateMap<Payment, TicketPaymentDto>();
        CreateMap<PaymentAdjustment, TicketPaymentAdjustmentDto>();
        CreateMap<Refund, TicketRefundDto>();
        CreateMap<Ticket, PaymentTicketDto>();
        CreateMap<Referencelist, PaymentPaymentModeDto>();
        CreateMap<Referencelist, DeviceDeviceTypeDto>();
        CreateMap<Ticket, PaymentAdjustmentTicketDto>();
        CreateMap<Referencelist, PaymentAdjustmentPaymentModeDto>();
        CreateMap<User, PaymentAdjustmentUserDto>();
        CreateMap<Ticket, RefundTicketDto>();
        CreateMap<User, RefundUserDto>();
        CreateMap<Role, RoleUserMappingRoleDto>();
        CreateMap<User, RoleUserMappingUserDto>();
        CreateMap<ParkingZoneMaster, UserParkingZoneMappingParkingZoneDto>();
        CreateMap<User, UserParkingZoneMappingUserDto>();
        CreateMap<Device, DeviceUserMappingDeviceDto>();
        CreateMap<User, DeviceUserMappingUserDto>();
    }
}