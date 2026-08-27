// ==================================================
// ParkingAPI/Services/UserService.cs - COMPLETE FIXED VERSION
// ==================================================
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.User;
using ParkingAPI.Helpers;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly PasswordHelper _passwordHelper;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(
        AppDbContext context,
        PasswordHelper passwordHelper,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _passwordHelper = passwordHelper;
        _mapper = mapper;
        _httpContextAccessor = httpContextAccessor;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("userId") ?? 
                          _httpContextAccessor.HttpContext?.User?.FindFirst("sub");
        
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            return 0;
        
        return userId;
    }

    public async Task<BaseResponse<UserResponseDto>> GetByIdAsync(int id)
    {
        var user = await _context.Users
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.CreatedByUser)
            .Include(u => u.ModifiedByUser)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
            .Include(u => u.DeviceUserMappings)
                .ThenInclude(dum => dum.Device)
            .FirstOrDefaultAsync(u => u.Id == id);
        
        if (user == null)
            return BaseResponse<UserResponseDto>.Fail($"User with ID {id} not found.");
        
        var response = _mapper.Map<UserResponseDto>(user);
        return BaseResponse<UserResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<UserDetailDto>> GetDetailByIdAsync(int id)
    {
        var user = await _context.Users
            .Include(u => u.Org)
                .ThenInclude(o => o!.Location)
            .Include(u => u.Holding)
                .ThenInclude(h => h!.Location)
            .Include(u => u.CreatedByUser)
            .Include(u => u.ModifiedByUser)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
                    .ThenInclude(pzm => pzm!.Location)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
                    .ThenInclude(pzm => pzm!.PaymentType)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
                    .ThenInclude(pzm => pzm!.TariffType)
            .Include(u => u.DeviceUserMappings)
                .ThenInclude(dum => dum.Device)
                    .ThenInclude(d => d!.DeviceType)
            .FirstOrDefaultAsync(u => u.Id == id);
        
        if (user == null)
            return BaseResponse<UserDetailDto>.Fail($"User with ID {id} not found.");
        
        var response = _mapper.Map<UserDetailDto>(user);
        return BaseResponse<UserDetailDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<UserResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var query = _context.Users
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.CreatedByUser)
            .Include(u => u.ModifiedByUser)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
            .Include(u => u.DeviceUserMappings)
                .ThenInclude(dum => dum.Device)
            .AsQueryable();
        
        // Apply active/inactive filters
        if (parameters.IsActive.HasValue)
            query = query.Where(u => u.IsActive == parameters.IsActive.Value);
        
        if (parameters.IsDeleted.HasValue)
            query = query.Where(u => u.IsDeleted == parameters.IsDeleted.Value);
        else
            query = query.Where(u => !u.IsDeleted);
        
        // Apply search
        if (!string.IsNullOrEmpty(parameters.SearchTerm))
        {
            query = query.Where(u => u.UserName.Contains(parameters.SearchTerm) || 
                                      u.Email.Contains(parameters.SearchTerm) ||
                                      u.MobileNo.Contains(parameters.SearchTerm));
        }
        
        // Apply sorting
        if (!string.IsNullOrEmpty(parameters.SortBy))
        {
            query = parameters.SortDescending 
                ? query.OrderByDescending(u => EF.Property<object>(u, parameters.SortBy))
                : query.OrderBy(u => EF.Property<object>(u, parameters.SortBy));
        }
        else
        {
            query = query.OrderByDescending(u => u.Id);
        }
        
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();
        
        var dtos = _mapper.Map<List<UserResponseDto>>(items);
        
        var result = new PaginatedResult<UserResponseDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
        
        return BaseResponse<PaginatedResult<UserResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<UserResponseDto>> CreateAsync(UserCreateDto createDto)
    {
        var currentUserId = GetCurrentUserId();
        
        // Validate unique username
        if (await _context.Users.AnyAsync(u => u.UserName == createDto.UserName))
            return BaseResponse<UserResponseDto>.Fail($"Username '{createDto.UserName}' already exists.");
        
        // Validate unique email
        if (await _context.Users.AnyAsync(u => u.Email == createDto.Email))
            return BaseResponse<UserResponseDto>.Fail($"Email '{createDto.Email}' already exists.");
        
        // Hash password
        var (hash, salt) = _passwordHelper.HashPassword(createDto.Password);
        
        var user = _mapper.Map<User>(createDto);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        user.CreatedDate = DateTime.UtcNow;
        user.ModifiedDate = DateTime.UtcNow;
        user.RefCreatedBy = currentUserId > 0 ? currentUserId : null;
        user.IsActive = true;
        user.IsDeleted = false;
        
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        
        // Assign roles
        if (createDto.RoleIds != null && createDto.RoleIds.Any())
        {
            foreach (var roleId in createDto.RoleIds)
            {
                var role = await _context.Roles.FindAsync(roleId);
                if (role != null)
                {
                    _context.RoleUserMappings.Add(new RoleUserMapping
                    {
                        RefUserId = user.Id,
                        RefRoleId = roleId,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow,
                        RefCreatedBy = currentUserId > 0 ? currentUserId : null,
                        IsActive = true,
                        IsDeleted = false
                    });
                }
            }
            await _context.SaveChangesAsync();
        }
        
        // Assign parking zones
        if (createDto.ParkingZoneIds != null && createDto.ParkingZoneIds.Any())
        {
            foreach (var zoneId in createDto.ParkingZoneIds)
            {
                var zone = await _context.ParkingZoneMasters.FindAsync(zoneId);
                if (zone != null)
                {
                    _context.UserParkingZoneMappings.Add(new UserParkingZoneMapping
                    {
                        RefUserId = user.Id,
                        RefParkingZoneMasterId = zoneId,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow,
                        RefCreatedBy = currentUserId > 0 ? currentUserId : null,
                        IsActive = true,
                        IsDeleted = false
                    });
                }
            }
            await _context.SaveChangesAsync();
        }
        
        // Reload with navigation properties
        var createdUser = await _context.Users
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
            .Include(u => u.DeviceUserMappings)
                .ThenInclude(dum => dum.Device)
            .FirstOrDefaultAsync(u => u.Id == user.Id);
        
        var response = _mapper.Map<UserResponseDto>(createdUser);
        return BaseResponse<UserResponseDto>.Ok(response, "User created successfully.");
    }

    public async Task<BaseResponse<UserResponseDto>> UpdateAsync(UserUpdateDto updateDto)
    {
        var currentUserId = GetCurrentUserId();
        
        var user = await _context.Users
            .Include(u => u.RoleUserMappings)
            .Include(u => u.UserParkingZoneMappings)
            .FirstOrDefaultAsync(u => u.Id == updateDto.Id);
        
        if (user == null)
            return BaseResponse<UserResponseDto>.Fail($"User with ID {updateDto.Id} not found.");
        
        // Check unique username
        if (!string.IsNullOrEmpty(updateDto.UserName) && updateDto.UserName != user.UserName)
        {
            if (await _context.Users.AnyAsync(u => u.UserName == updateDto.UserName && u.Id != updateDto.Id))
                return BaseResponse<UserResponseDto>.Fail($"Username '{updateDto.UserName}' already exists.");
            user.UserName = updateDto.UserName;
        }
        
        // Check unique email
        if (!string.IsNullOrEmpty(updateDto.Email) && updateDto.Email != user.Email)
        {
            if (await _context.Users.AnyAsync(u => u.Email == updateDto.Email && u.Id != updateDto.Id))
                return BaseResponse<UserResponseDto>.Fail($"Email '{updateDto.Email}' already exists.");
            user.Email = updateDto.Email;
        }
        
        // Update password if provided
        if (!string.IsNullOrEmpty(updateDto.Password))
        {
            var (hash, salt) = _passwordHelper.HashPassword(updateDto.Password);
            user.PasswordHash = hash;
            user.PasswordSalt = salt;
        }
        
        // Update other fields
        user.MobileNo = updateDto.MobileNo ?? user.MobileNo;
        user.Comments = updateDto.Comments ?? user.Comments;
        user.RefOrgId = updateDto.RefOrgId ?? user.RefOrgId;
        user.RefHoldingId = updateDto.RefHoldingId ?? user.RefHoldingId;
        user.IsActive = updateDto.IsActive ?? user.IsActive;
        user.ModifiedDate = DateTime.UtcNow;
        user.RefModifiedBy = currentUserId > 0 ? currentUserId : null;
        
        // Update role mappings
        if (updateDto.RoleIds != null)
        {
            // Remove old mappings (soft delete)
            foreach (var mapping in user.RoleUserMappings)
            {
                mapping.IsDeleted = true;
                mapping.ModifiedDate = DateTime.UtcNow;
                mapping.RefModifiedBy = currentUserId > 0 ? currentUserId : null;
            }
            
            // Add new mappings
            foreach (var roleId in updateDto.RoleIds)
            {
                var role = await _context.Roles.FindAsync(roleId);
                if (role != null && !user.RoleUserMappings.Any(rum => rum.RefRoleId == roleId && !rum.IsDeleted))
                {
                    _context.RoleUserMappings.Add(new RoleUserMapping
                    {
                        RefUserId = user.Id,
                        RefRoleId = roleId,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow,
                        RefCreatedBy = currentUserId > 0 ? currentUserId : null,
                        IsActive = true,
                        IsDeleted = false
                    });
                }
            }
        }
        
        // Update parking zone mappings
        if (updateDto.ParkingZoneIds != null)
        {
            // Remove old mappings (soft delete)
            foreach (var mapping in user.UserParkingZoneMappings)
            {
                mapping.IsDeleted = true;
                mapping.ModifiedDate = DateTime.UtcNow;
                mapping.RefModifiedBy = currentUserId > 0 ? currentUserId : null;
            }
            
            // Add new mappings
            foreach (var zoneId in updateDto.ParkingZoneIds)
            {
                var zone = await _context.ParkingZoneMasters.FindAsync(zoneId);
                if (zone != null && !user.UserParkingZoneMappings.Any(upzm => upzm.RefParkingZoneMasterId == zoneId && !upzm.IsDeleted))
                {
                    _context.UserParkingZoneMappings.Add(new UserParkingZoneMapping
                    {
                        RefUserId = user.Id,
                        RefParkingZoneMasterId = zoneId,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow,
                        RefCreatedBy = currentUserId > 0 ? currentUserId : null,
                        IsActive = true,
                        IsDeleted = false
                    });
                }
            }
        }
        
        await _context.SaveChangesAsync();
        
        // Reload with navigation properties
        var updatedUser = await _context.Users
            .Include(u => u.Org)
            .Include(u => u.Holding)
            .Include(u => u.RoleUserMappings)
                .ThenInclude(rum => rum.Role)
            .Include(u => u.UserParkingZoneMappings)
                .ThenInclude(upzm => upzm.ParkingZoneMaster)
            .Include(u => u.DeviceUserMappings)
                .ThenInclude(dum => dum.Device)
            .FirstOrDefaultAsync(u => u.Id == user.Id);
        
        var response = _mapper.Map<UserResponseDto>(updatedUser);
        return BaseResponse<UserResponseDto>.Ok(response, "User updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var currentUserId = GetCurrentUserId();
        
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return BaseResponse<bool>.Fail($"User with ID {id} not found.");
        
        user.IsDeleted = true;
        user.IsActive = false;
        user.ModifiedDate = DateTime.UtcNow;
        user.RefModifiedBy = currentUserId > 0 ? currentUserId : null;
        
        await _context.SaveChangesAsync();
        return BaseResponse<bool>.Ok(true, "User soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var currentUserId = GetCurrentUserId();
        
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return BaseResponse<bool>.Fail($"User with ID {id} not found.");
        
        user.IsDeleted = false;
        user.IsActive = true;
        user.ModifiedDate = DateTime.UtcNow;
        user.RefModifiedBy = currentUserId > 0 ? currentUserId : null;
        
        await _context.SaveChangesAsync();
        return BaseResponse<bool>.Ok(true, "User restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        var currentUserId = GetCurrentUserId();
        
        foreach (var id in ids)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.IsDeleted = true;
                user.IsActive = false;
                user.ModifiedDate = DateTime.UtcNow;
                user.RefModifiedBy = currentUserId > 0 ? currentUserId : null;
            }
        }
        await _context.SaveChangesAsync();
        return BaseResponse<bool>.Ok(true, $"{ids.Count} users soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        var currentUserId = GetCurrentUserId();
        
        foreach (var id in ids)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.IsDeleted = false;
                user.IsActive = true;
                user.ModifiedDate = DateTime.UtcNow;
                user.RefModifiedBy = currentUserId > 0 ? currentUserId : null;
            }
        }
        await _context.SaveChangesAsync();
        return BaseResponse<bool>.Ok(true, $"{ids.Count} users restored successfully.");
    }
}