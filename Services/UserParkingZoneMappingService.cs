using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.UserParkingZoneMapping;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class UserParkingZoneMappingService : IUserParkingZoneMappingService
{
    private readonly IGenericRepository<UserParkingZoneMapping> _mappingRepository;
    private readonly IGenericRepository<User> _userRepository;
    private readonly IGenericRepository<ParkingZoneMaster> _zoneRepository;
    private readonly IMapper _mapper;

    public UserParkingZoneMappingService(
        IGenericRepository<UserParkingZoneMapping> mappingRepository,
        IGenericRepository<User> userRepository,
        IGenericRepository<ParkingZoneMaster> zoneRepository,
        IMapper mapper)
    {
        _mappingRepository = mappingRepository;
        _userRepository = userRepository;
        _zoneRepository = zoneRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<UserParkingZoneMappingResponseDto>> GetByIdAsync(int id)
    {
        var mapping = await _mappingRepository.GetByIdAsync(id);
        if (mapping == null)
            return BaseResponse<UserParkingZoneMappingResponseDto>.Fail($"User parking zone mapping with ID {id} not found.");
        
        // Load navigation properties
        if (mapping.RefUserId.HasValue)
            mapping.User = await _userRepository.GetByIdAsync(mapping.RefUserId.Value);
        if (mapping.RefParkingZoneMasterId.HasValue)
            mapping.ParkingZoneMaster = await _zoneRepository.GetByIdAsync(mapping.RefParkingZoneMasterId.Value);
        
        var response = _mapper.Map<UserParkingZoneMappingResponseDto>(mapping);
        return BaseResponse<UserParkingZoneMappingResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<UserParkingZoneMappingResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var mappings = await _mappingRepository.GetPagedAsync(parameters);
        
        // Load navigation properties for all mappings
        foreach (var mapping in mappings.Items)
        {
            if (mapping.RefUserId.HasValue)
                mapping.User = await _userRepository.GetByIdAsync(mapping.RefUserId.Value);
            if (mapping.RefParkingZoneMasterId.HasValue)
                mapping.ParkingZoneMaster = await _zoneRepository.GetByIdAsync(mapping.RefParkingZoneMasterId.Value);
        }
        
        var dtos = _mapper.Map<List<UserParkingZoneMappingResponseDto>>(mappings.Items);
        
        var result = new PaginatedResult<UserParkingZoneMappingResponseDto>
        {
            Items = dtos,
            TotalCount = mappings.TotalCount,
            PageNumber = mappings.PageNumber,
            PageSize = mappings.PageSize
        };
        
        return BaseResponse<PaginatedResult<UserParkingZoneMappingResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<UserParkingZoneMappingResponseDto>> CreateAsync(int userId, int zoneId)
    {
        // Validate user exists
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return BaseResponse<UserParkingZoneMappingResponseDto>.Fail($"User with ID {userId} not found.");
        
        // Validate zone exists
        var zone = await _zoneRepository.GetByIdAsync(zoneId);
        if (zone == null)
            return BaseResponse<UserParkingZoneMappingResponseDto>.Fail($"Parking zone with ID {zoneId} not found.");
        
        // Check if mapping already exists
        var existingMappings = await _mappingRepository.FindAsync(upzm => upzm.RefUserId == userId && upzm.RefParkingZoneMasterId == zoneId);
        if (existingMappings.Any())
            return BaseResponse<UserParkingZoneMappingResponseDto>.Fail($"User already has access to parking zone '{zone.Name}'.");
        
        var mapping = new UserParkingZoneMapping
        {
            RefUserId = userId,
            RefParkingZoneMasterId = zoneId,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false
        };
        
        await _mappingRepository.AddAsync(mapping);
        
        mapping.User = user;
        mapping.ParkingZoneMaster = zone;
        
        var response = _mapper.Map<UserParkingZoneMappingResponseDto>(mapping);
        return BaseResponse<UserParkingZoneMappingResponseDto>.Ok(response, $"User '{user.UserName}' granted access to parking zone '{zone.Name}' successfully.");
    }

public async Task<BaseResponse<UserParkingZoneMappingResponseDto>> UpdateAsync(int id, int userId, int zoneId)
{
    // Get existing mapping
    var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
    if (mapping == null)
        return BaseResponse<UserParkingZoneMappingResponseDto>.Fail($"User parking zone mapping with ID {id} not found.");
    
    // Validate new user exists
    var user = await _userRepository.GetByIdAsync(userId);
    if (user == null)
        return BaseResponse<UserParkingZoneMappingResponseDto>.Fail($"User with ID {userId} not found.");
    
    // Validate new zone exists
    var zone = await _zoneRepository.GetByIdAsync(zoneId);
    if (zone == null)
        return BaseResponse<UserParkingZoneMappingResponseDto>.Fail($"Parking zone with ID {zoneId} not found.");
    
    // Check if new mapping would create duplicate
    var existingMappings = await _mappingRepository.FindAsync(upzm => upzm.RefUserId == userId && upzm.RefParkingZoneMasterId == zoneId && upzm.Id != id);
    if (existingMappings.Any())
        return BaseResponse<UserParkingZoneMappingResponseDto>.Fail($"User already has access to parking zone '{zone.Name}'.");
    
    // Update mapping
    mapping.RefUserId = userId;
    mapping.RefParkingZoneMasterId = zoneId;
    mapping.ModifiedDate = DateTime.UtcNow;
    
    await _mappingRepository.UpdateAsync(mapping);
    
    // Load fresh navigation properties
    mapping.User = user;
    mapping.ParkingZoneMaster = zone;
    
    var response = _mapper.Map<UserParkingZoneMappingResponseDto>(mapping);
    return BaseResponse<UserParkingZoneMappingResponseDto>.Ok(response, "User parking zone mapping updated successfully.");
}

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
        if (mapping == null)
            return BaseResponse<bool>.Fail($"User parking zone mapping with ID {id} not found.");
        
        await _mappingRepository.SoftDeleteAsync(mapping);
        return BaseResponse<bool>.Ok(true, "User parking zone access removed successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
        if (mapping == null)
            return BaseResponse<bool>.Fail($"User parking zone mapping with ID {id} not found.");
        
        await _mappingRepository.RestoreAsync(mapping);
        return BaseResponse<bool>.Ok(true, "User parking zone access restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
            if (mapping != null)
                await _mappingRepository.SoftDeleteAsync(mapping);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} user parking zone mappings removed successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
            if (mapping != null)
                await _mappingRepository.RestoreAsync(mapping);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} user parking zone mappings restored successfully.");
    }

    public async Task<BaseResponse<IEnumerable<UserParkingZoneMappingResponseDto>>> GetByUserIdAsync(int userId, bool includeDeleted = false)
    {
        var mappings = await _mappingRepository.FindAsync(upzm => upzm.RefUserId == userId, includeDeleted, true);
        
        foreach (var mapping in mappings)
        {
            if (mapping.RefParkingZoneMasterId.HasValue)
                mapping.ParkingZoneMaster = await _zoneRepository.GetByIdAsync(mapping.RefParkingZoneMasterId.Value);
        }
        
        var response = _mapper.Map<IEnumerable<UserParkingZoneMappingResponseDto>>(mappings);
        return BaseResponse<IEnumerable<UserParkingZoneMappingResponseDto>>.Ok(response);
    }

    public async Task<BaseResponse<IEnumerable<UserParkingZoneMappingResponseDto>>> GetByZoneIdAsync(int zoneId, bool includeDeleted = false)
    {
        var mappings = await _mappingRepository.FindAsync(upzm => upzm.RefParkingZoneMasterId == zoneId, includeDeleted, true);
        
        foreach (var mapping in mappings)
        {
            if (mapping.RefUserId.HasValue)
                mapping.User = await _userRepository.GetByIdAsync(mapping.RefUserId.Value);
        }
        
        var response = _mapper.Map<IEnumerable<UserParkingZoneMappingResponseDto>>(mappings);
        return BaseResponse<IEnumerable<UserParkingZoneMappingResponseDto>>.Ok(response);
    }
}