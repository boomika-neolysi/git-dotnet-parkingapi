using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Role;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class RoleService : IRoleService
{
    private readonly IGenericRepository<Role> _roleRepository;
    private readonly IMapper _mapper;

    public RoleService(IGenericRepository<Role> roleRepository, IMapper mapper)
    {
        _roleRepository = roleRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<RoleResponseDto>> GetByIdAsync(int id)
    {
        var role = await _roleRepository.GetByIdAsync(id);
        if (role == null)
            return BaseResponse<RoleResponseDto>.Fail($"Role with ID {id} not found.");
        
        var response = _mapper.Map<RoleResponseDto>(role);
        return BaseResponse<RoleResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<RoleResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var roles = await _roleRepository.GetPagedAsync(parameters);
        var dtos = _mapper.Map<List<RoleResponseDto>>(roles.Items);
        
        var result = new PaginatedResult<RoleResponseDto>
        {
            Items = dtos,
            TotalCount = roles.TotalCount,
            PageNumber = roles.PageNumber,
            PageSize = roles.PageSize
        };
        
        return BaseResponse<PaginatedResult<RoleResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<RoleResponseDto>> CreateAsync(RoleCreateDto createDto)
    {
        // Check for duplicate role name
        var existing = await _roleRepository.FindAsync(r => r.RoleName == createDto.RoleName);
        if (existing.Any())
            return BaseResponse<RoleResponseDto>.Fail($"Role name '{createDto.RoleName}' already exists.");
        
        var role = _mapper.Map<Role>(createDto);
        role.CreatedDate = DateTime.UtcNow;
        role.ModifiedDate = DateTime.UtcNow;
        role.IsActive = true;
        role.IsDeleted = false;
        
        await _roleRepository.AddAsync(role);
        
        var response = _mapper.Map<RoleResponseDto>(role);
        return BaseResponse<RoleResponseDto>.Ok(response, "Role created successfully.");
    }

    public async Task<BaseResponse<RoleResponseDto>> UpdateAsync(RoleUpdateDto updateDto)
    {
        var role = await _roleRepository.GetByIdAsync(updateDto.Id, true, true);
        if (role == null)
            return BaseResponse<RoleResponseDto>.Fail($"Role with ID {updateDto.Id} not found.");
        
        // Check for duplicate role name if changed
        if (!string.IsNullOrEmpty(updateDto.RoleName) && updateDto.RoleName != role.RoleName)
        {
            var existing = await _roleRepository.FindAsync(r => r.RoleName == updateDto.RoleName && r.Id != updateDto.Id);
            if (existing.Any())
                return BaseResponse<RoleResponseDto>.Fail($"Role name '{updateDto.RoleName}' already exists.");
            role.RoleName = updateDto.RoleName;
        }
        
        role.Description = updateDto.Description ?? role.Description;
        role.IsActive = updateDto.IsActive ?? role.IsActive;
        role.ModifiedDate = DateTime.UtcNow;
        
        await _roleRepository.UpdateAsync(role);
        
        var response = _mapper.Map<RoleResponseDto>(role);
        return BaseResponse<RoleResponseDto>.Ok(response, "Role updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var role = await _roleRepository.GetByIdAsync(id, true, true);
        if (role == null)
            return BaseResponse<bool>.Fail($"Role with ID {id} not found.");
        
        await _roleRepository.SoftDeleteAsync(role);
        return BaseResponse<bool>.Ok(true, "Role soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var role = await _roleRepository.GetByIdAsync(id, true, true);
        if (role == null)
            return BaseResponse<bool>.Fail($"Role with ID {id} not found.");
        
        await _roleRepository.RestoreAsync(role);
        return BaseResponse<bool>.Ok(true, "Role restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var role = await _roleRepository.GetByIdAsync(id, true, true);
            if (role != null)
                await _roleRepository.SoftDeleteAsync(role);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} roles soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var role = await _roleRepository.GetByIdAsync(id, true, true);
            if (role != null)
                await _roleRepository.RestoreAsync(role);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} roles restored successfully.");
    }
}