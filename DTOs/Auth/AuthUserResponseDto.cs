// ==================================================
// ParkingAPI/DTOs/Auth/AuthUserResponseDto.cs
// ==================================================
using System;
using System.Collections.Generic;

namespace ParkingAPI.DTOs.Auth;

public class AuthUserResponseDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MobileNo { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public string? Comments { get; set; }
    public AuthOrgDto? Org { get; set; }
    public AuthHoldingDto? Holding { get; set; }
    public List<AuthRoleDto> Roles { get; set; } = new();
    public List<AuthDeviceMappingDto> DeviceUserMappings { get; set; } = new();
    public List<AuthParkingZoneMappingDto> UserParkingZoneMappings { get; set; } = new();
    public AuthUserBriefDto? CreatedByUser { get; set; }
    public AuthUserBriefDto? ModifiedByUser { get; set; }
}

public class AuthOrgDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Status { get; set; }
    public bool IsActive { get; set; }
    public AuthLocationDto? Location { get; set; }
}

public class AuthHoldingDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public AuthLocationDto? Location { get; set; }
}

public class AuthLocationDto
{
    public int Id { get; set; }
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string? Address3 { get; set; }
    public string? Address4 { get; set; }
}

public class AuthRoleDto
{
    public int Id { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

public class AuthReferenceListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class AuthDeviceDto
{
    public int Id { get; set; }
    public string? DeviceNo { get; set; }
    public string? DeviceName { get; set; }
    public string? Brand { get; set; }
    public string? IpAddress { get; set; }
    public AuthReferenceListDto? DeviceType { get; set; }
    public bool IsActive { get; set; }
}

public class AuthDeviceMappingDto
{
    public int Id { get; set; }
    public int? RefDeviceId { get; set; }
    public bool IsActive { get; set; }
    public AuthDeviceDto? Device { get; set; }
}

public class AuthParkingZoneDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public AuthLocationDto? Location { get; set; }
    public AuthReferenceListDto? PaymentType { get; set; }
    public AuthReferenceListDto? TariffType { get; set; }
}

public class AuthParkingZoneMappingDto
{
    public int Id { get; set; }
    public int? RefParkingZoneMasterId { get; set; }
    public bool IsActive { get; set; }
    public AuthParkingZoneDto? ParkingZoneMaster { get; set; }
}

public class AuthUserBriefDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}