using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.RoleUserMapping;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class RoleUserMappingService : IRoleUserMappingService
{
    private readonly IGenericRepository<RoleUserMapping> _mappingRepository;
    private readonly IGenericRepository<Role> _roleRepository;
    private readonly IGenericRepository<User> _userRepository;
    private readonly IMapper _mapper;

    public RoleUserMappingService(
        IGenericRepository<RoleUserMapping> mappingRepository,
        IGenericRepository<Role> roleRepository,
        IGenericRepository<User> userRepository,
        IMapper mapper)
    {
        _mappingRepository = mappingRepository;
        _roleRepository = roleRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<RoleUserMappingResponseDto>> GetByIdAsync(int id)
    {
        var mapping = await _mappingRepository.GetByIdAsync(id);
        if (mapping == null)
            return BaseResponse<RoleUserMappingResponseDto>.Fail($"Role user mapping with ID {id} not found.");
        
        // Load navigation properties
        mapping.Role = await _roleRepository.GetByIdAsync(mapping.RefRoleId ?? 0);
        mapping.User = await _userRepository.GetByIdAsync(mapping.RefUserId ?? 0);
        
        var response = _mapper.Map<RoleUserMappingResponseDto>(mapping);
        return BaseResponse<RoleUserMappingResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<RoleUserMappingResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var mappings = await _mappingRepository.GetPagedAsync(parameters);
        
        // Load navigation properties for all mappings
        foreach (var mapping in mappings.Items)
        {
            if (mapping.RefRoleId.HasValue)
                mapping.Role = await _roleRepository.GetByIdAsync(mapping.RefRoleId.Value);
            if (mapping.RefUserId.HasValue)
                mapping.User = await _userRepository.GetByIdAsync(mapping.RefUserId.Value);
        }
        
        var dtos = _mapper.Map<List<RoleUserMappingResponseDto>>(mappings.Items);
        
        var result = new PaginatedResult<RoleUserMappingResponseDto>
        {
            Items = dtos,
            TotalCount = mappings.TotalCount,
            PageNumber = mappings.PageNumber,
            PageSize = mappings.PageSize
        };
        
        return BaseResponse<PaginatedResult<RoleUserMappingResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<RoleUserMappingResponseDto>> CreateAsync(int userId, int roleId)
    {
        // Validate user exists
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return BaseResponse<RoleUserMappingResponseDto>.Fail($"User with ID {userId} not found.");
        
        // Validate role exists
        var role = await _roleRepository.GetByIdAsync(roleId);
        if (role == null)
            return BaseResponse<RoleUserMappingResponseDto>.Fail($"Role with ID {roleId} not found.");
        
        // Check if mapping already exists
        var existingMappings = await _mappingRepository.FindAsync(rum => rum.RefUserId == userId && rum.RefRoleId == roleId);
        if (existingMappings.Any())
            return BaseResponse<RoleUserMappingResponseDto>.Fail($"User already has role '{role.RoleName}' assigned.");
        
        var mapping = new RoleUserMapping
        {
            RefUserId = userId,
            RefRoleId = roleId,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false
        };
        
        await _mappingRepository.AddAsync(mapping);
        
        mapping.Role = role;
        mapping.User = user;
        
        var response = _mapper.Map<RoleUserMappingResponseDto>(mapping);
        return BaseResponse<RoleUserMappingResponseDto>.Ok(response, $"Role '{role.RoleName}' assigned to user '{user.UserName}' successfully.");
    }

public async Task<BaseResponse<RoleUserMappingResponseDto>> UpdateAsync(int id, int userId, int roleId)
{
    // Get existing mapping
    var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
    if (mapping == null)
        return BaseResponse<RoleUserMappingResponseDto>.Fail($"Role user mapping with ID {id} not found.");
    
    // Validate new user exists
    var user = await _userRepository.GetByIdAsync(userId);
    if (user == null)
        return BaseResponse<RoleUserMappingResponseDto>.Fail($"User with ID {userId} not found.");
    
    // Validate new role exists
    var role = await _roleRepository.GetByIdAsync(roleId);
    if (role == null)
        return BaseResponse<RoleUserMappingResponseDto>.Fail($"Role with ID {roleId} not found.");
    
    // Check if new mapping would create duplicate
    var existingMappings = await _mappingRepository.FindAsync(rum => rum.RefUserId == userId && rum.RefRoleId == roleId && rum.Id != id);
    if (existingMappings.Any())
        return BaseResponse<RoleUserMappingResponseDto>.Fail($"User already has role '{role.RoleName}' assigned.");
    
    // Update mapping
    mapping.RefUserId = userId;
    mapping.RefRoleId = roleId;
    mapping.ModifiedDate = DateTime.UtcNow;
    
    await _mappingRepository.UpdateAsync(mapping);
    
    // Load fresh navigation properties
    mapping.User = user;
    mapping.Role = role;
    
    var response = _mapper.Map<RoleUserMappingResponseDto>(mapping);
    return BaseResponse<RoleUserMappingResponseDto>.Ok(response, "Role user mapping updated successfully.");
}

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
        if (mapping == null)
            return BaseResponse<bool>.Fail($"Role user mapping with ID {id} not found.");
        
        await _mappingRepository.SoftDeleteAsync(mapping);
        return BaseResponse<bool>.Ok(true, "Role user mapping removed successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
        if (mapping == null)
            return BaseResponse<bool>.Fail($"Role user mapping with ID {id} not found.");
        
        await _mappingRepository.RestoreAsync(mapping);
        return BaseResponse<bool>.Ok(true, "Role user mapping restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
            if (mapping != null)
                await _mappingRepository.SoftDeleteAsync(mapping);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} role user mappings removed successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
            if (mapping != null)
                await _mappingRepository.RestoreAsync(mapping);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} role user mappings restored successfully.");
    }
}