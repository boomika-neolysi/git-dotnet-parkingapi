// ==================================================
// ParkingAPI/Services/AuthService.cs - COMPLETE FIXED VERSION
// ==================================================
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using ParkingAPI.Data;
using ParkingAPI.DTOs.Auth;
using ParkingAPI.DTOs.Common;
using ParkingAPI.Helpers;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly PasswordHelper _passwordHelper;
    private readonly IConfiguration _configuration;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        AppDbContext context,
        PasswordHelper passwordHelper,
        IConfiguration configuration,
        IMapper mapper,
        ILogger<AuthService> logger)
    {
        _context = context;
        _passwordHelper = passwordHelper;
        _configuration = configuration;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<BaseResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request)
    {
        // Find user by username with ALL navigation properties
        var user = await _context.Users
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.CreatedByUser)
            .Include(u => u.ModifiedByUser)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
                    .ThenInclude(pzm => pzm!.Location)
            .Include(u => u.DeviceUserMappings)
                .ThenInclude(dum => dum.Device)
                    .ThenInclude(d => d!.DeviceType)
            .FirstOrDefaultAsync(u => u.UserName == request.UserName);
        
        if (user == null)
            return BaseResponse<LoginResponseDto>.Fail("Invalid username or password.");
        
        // Check if user is deleted
        if (user.IsDeleted)
            return BaseResponse<LoginResponseDto>.Fail("Account has been deactivated. Contact administrator.");
        
        // Check if user is active
        if (!user.IsActive)
            return BaseResponse<LoginResponseDto>.Fail("Account is inactive. Contact administrator.");
        
        // Verify password
        if (!_passwordHelper.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt))
            return BaseResponse<LoginResponseDto>.Fail("Invalid username or password.");
        
        // Generate tokens
        var token = GenerateJwtToken(user);
        var refreshToken = GenerateRefreshToken();
        
        // Save refresh token to user
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        user.LastLoginDate = DateTime.UtcNow;
        user.ModifiedDate = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        // Build response with FULL navigation data
        var response = new LoginResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            User = MapToAuthUserResponse(user)
        };
        
        return BaseResponse<LoginResponseDto>.Ok(response, "Login successful.");
    }

    public async Task<BaseResponse<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request)
    {
        // Find user by refresh token with ALL navigation properties
        var user = await _context.Users
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
            .Include(u => u.DeviceUserMappings)
                .ThenInclude(dum => dum.Device)
            .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);
        
        if (user == null)
            return BaseResponse<LoginResponseDto>.Fail("Invalid refresh token.");
        
        // Check if refresh token is expired
        if (user.RefreshTokenExpiry < DateTime.UtcNow)
            return BaseResponse<LoginResponseDto>.Fail("Refresh token expired. Please login again.");
        
        // Check if user is still valid
        if (user.IsDeleted || !user.IsActive)
            return BaseResponse<LoginResponseDto>.Fail("Account is no longer active.");
        
        // Generate new tokens
        var newToken = GenerateJwtToken(user);
        var newRefreshToken = GenerateRefreshToken();
        
        // Update refresh token
        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        user.ModifiedDate = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        var response = new LoginResponseDto
        {
            Token = newToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            User = MapToAuthUserResponse(user)
        };
        
        return BaseResponse<LoginResponseDto>.Ok(response, "Token refreshed successfully.");
    }

    public async Task<BaseResponse<bool>> ChangePasswordAsync(ChangePasswordDto request)
    {
        var user = await _context.Users.FindAsync(request.UserId);
        
        if (user == null)
            return BaseResponse<bool>.Fail("User not found.");
        
        if (!_passwordHelper.VerifyPassword(request.CurrentPassword, user.PasswordHash, user.PasswordSalt))
            return BaseResponse<bool>.Fail("Current password is incorrect.");
        
        var (newHash, newSalt) = _passwordHelper.HashPassword(request.NewPassword);
        user.PasswordHash = newHash;
        user.PasswordSalt = newSalt;
        user.ModifiedDate = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return BaseResponse<bool>.Ok(true, "Password changed successfully.");
    }

    public async Task<BaseResponse<bool>> LogoutAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        
        if (user == null)
            return BaseResponse<bool>.Fail("User not found.");
        
        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
        user.ModifiedDate = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return BaseResponse<bool>.Ok(true, "Logged out successfully.");
    }

    public async Task<BaseResponse<AuthUserResponseDto>> GetCurrentUserAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
            .Include(u => u.DeviceUserMappings)
                .ThenInclude(dum => dum.Device)
            .FirstOrDefaultAsync(u => u.Id == userId);
        
        if (user == null)
            return BaseResponse<AuthUserResponseDto>.Fail("User not found.");
        
        var response = MapToAuthUserResponse(user);
        return BaseResponse<AuthUserResponseDto>.Ok(response);
    }

    #region Private Methods

    private string GenerateJwtToken(User user)
    {
        var jwtKey = _configuration["Jwt:Key"] ?? "YourSuperSecretKeyForJWTTokenGenerationAtLeast64CharactersLong!!!!!!!!";
        var jwtIssuer = _configuration["Jwt:Issuer"] ?? "ParkingAPI";
        var jwtAudience = _configuration["Jwt:Audience"] ?? "ParkingAPIClient";
        
        if (jwtKey.Length < 64)
        {
            throw new InvalidOperationException($"JWT Key must be at least 64 characters for HS512 algorithm. Current length: {jwtKey.Length}");
        }
        
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512);
        
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("userId", user.Id.ToString()),
            new Claim("userName", user.UserName)
        };
        
        // Add role claims
        foreach (var roleMapping in user.RoleUserMappings)
        {
            if (roleMapping.Role != null)
            {
                claims.Add(new Claim(ClaimTypes.Role, roleMapping.Role.RoleName));
            }
        }
        
        // Add org claim if exists
        if (user.Org != null)
        {
            claims.Add(new Claim("orgId", user.Org.Id.ToString()));
            claims.Add(new Claim("orgName", user.Org.Name));
        }
        
        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: credentials
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    private AuthUserResponseDto MapToAuthUserResponse(User user)
    {
        return new AuthUserResponseDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            MobileNo = user.MobileNo,
            IsActive = user.IsActive,
            IsDeleted = user.IsDeleted,
            CreatedDate = user.CreatedDate,
            ModifiedDate = user.ModifiedDate,
            LastLoginDate = user.LastLoginDate,
            Comments = user.Comments,
            // Org with full details
            Org = user.Org != null ? new AuthOrgDto
            {
                Id = user.Org.Id,
                Name = user.Org.Name,
                Mobile = user.Org.Mobile,
                Email = user.Org.Email,
                Status = user.Org.Status,
                IsActive = user.Org.IsActive,
                Location = user.Org.Location != null ? new AuthLocationDto
                {
                    Id = user.Org.Location.Id,
                    Address1 = user.Org.Location.Address1,
                    Address2 = user.Org.Location.Address2,
                    Address3 = user.Org.Location.Address3,
                    Address4 = user.Org.Location.Address4
                } : null
            } : null,
            // Holding with full details
            Holding = user.Holding != null ? new AuthHoldingDto
            {
                Id = user.Holding.Id,
                Name = user.Holding.Name,
                Mobile = user.Holding.Mobile,
                Email = user.Holding.Email,
                IsActive = user.Holding.IsActive,
                Location = user.Holding.Location != null ? new AuthLocationDto
                {
                    Id = user.Holding.Location.Id,
                    Address1 = user.Holding.Location.Address1,
                    Address2 = user.Holding.Location.Address2,
                    Address3 = user.Holding.Location.Address3,
                    Address4 = user.Holding.Location.Address4
                } : null
            } : null,
            // Roles with full details
            Roles = user.RoleUserMappings
                .Where(rum => rum.Role != null)
                .Select(rum => new AuthRoleDto
                {
                    Id = rum.Role!.Id,
                    RoleName = rum.Role.RoleName,
                    Description = rum.Role.Description,
                    IsActive = rum.Role.IsActive
                }).ToList(),
            // Device Mappings with full device details
            DeviceUserMappings = user.DeviceUserMappings
                .Where(dm => dm.Device != null)
                .Select(dm => new AuthDeviceMappingDto
                {
                    Id = dm.Id,
                    RefDeviceId = dm.RefDeviceId,
                    IsActive = dm.IsActive,
                    Device = new AuthDeviceDto
                    {
                        Id = dm.Device!.Id,
                        DeviceNo = dm.Device.DeviceNo,
                        DeviceName = dm.Device.DeviceName,
                        Brand = dm.Device.Brand,
                        IpAddress = dm.Device.IpAddress,
                        DeviceType = dm.Device.DeviceType != null ? new AuthReferenceListDto
                        {
                            Id = dm.Device.DeviceType.Id,
                            Name = dm.Device.DeviceType.Name,
                            Description = dm.Device.DeviceType.Description
                        } : null,
                        IsActive = dm.Device.IsActive
                    }
                }).ToList(),
            // Parking Zone Mappings with full zone details
            UserParkingZoneMappings = user.UserParkingZoneMappings
                .Where(zm => zm.ParkingZoneMaster != null)
                .Select(zm => new AuthParkingZoneMappingDto
                {
                    Id = zm.Id,
                    RefParkingZoneMasterId = zm.RefParkingZoneMasterId,
                    IsActive = zm.IsActive,
                    ParkingZoneMaster = new AuthParkingZoneDto
                    {
                        Id = zm.ParkingZoneMaster!.Id,
                        Name = zm.ParkingZoneMaster.Name,
                        Description = zm.ParkingZoneMaster.Description,
                        IsActive = zm.ParkingZoneMaster.IsActive,
                        Location = zm.ParkingZoneMaster.Location != null ? new AuthLocationDto
                        {
                            Id = zm.ParkingZoneMaster.Location.Id,
                            Address1 = zm.ParkingZoneMaster.Location.Address1,
                            Address2 = zm.ParkingZoneMaster.Location.Address2,
                            Address3 = zm.ParkingZoneMaster.Location.Address3,
                            Address4 = zm.ParkingZoneMaster.Location.Address4
                        } : null,
                        PaymentType = zm.ParkingZoneMaster.PaymentType != null ? new AuthReferenceListDto
                        {
                            Id = zm.ParkingZoneMaster.PaymentType.Id,
                            Name = zm.ParkingZoneMaster.PaymentType.Name,
                            Description = zm.ParkingZoneMaster.PaymentType.Description
                        } : null,
                        TariffType = zm.ParkingZoneMaster.TariffType != null ? new AuthReferenceListDto
                        {
                            Id = zm.ParkingZoneMaster.TariffType.Id,
                            Name = zm.ParkingZoneMaster.TariffType.Name,
                            Description = zm.ParkingZoneMaster.TariffType.Description
                        } : null
                    }
                }).ToList(),
            // Audit users
            CreatedByUser = user.CreatedByUser != null ? new AuthUserBriefDto
            {
                Id = user.CreatedByUser.Id,
                UserName = user.CreatedByUser.UserName,
                Email = user.CreatedByUser.Email
            } : null,
            ModifiedByUser = user.ModifiedByUser != null ? new AuthUserBriefDto
            {
                Id = user.ModifiedByUser.Id,
                UserName = user.ModifiedByUser.UserName,
                Email = user.ModifiedByUser.Email
            } : null
        };
    }

    #endregion
}