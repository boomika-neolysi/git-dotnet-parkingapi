using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.DeviceUserMapping;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class DeviceUserMappingService : IDeviceUserMappingService
{
    private readonly IGenericRepository<DeviceUserMapping> _mappingRepository;
    private readonly IGenericRepository<Device> _deviceRepository;
    private readonly IGenericRepository<User> _userRepository;
    private readonly IMapper _mapper;

    public DeviceUserMappingService(
        IGenericRepository<DeviceUserMapping> mappingRepository,
        IGenericRepository<Device> deviceRepository,
        IGenericRepository<User> userRepository,
        IMapper mapper)
    {
        _mappingRepository = mappingRepository;
        _deviceRepository = deviceRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<DeviceUserMappingResponseDto>> GetByIdAsync(int id)
    {
        var mapping = await _mappingRepository.GetByIdAsync(id);
        if (mapping == null)
            return BaseResponse<DeviceUserMappingResponseDto>.Fail($"Device user mapping with ID {id} not found.");
        
        // Load navigation properties
        if (mapping.RefDeviceId.HasValue)
            mapping.Device = await _deviceRepository.GetByIdAsync(mapping.RefDeviceId.Value);
        if (mapping.RefUserId.HasValue)
            mapping.User = await _userRepository.GetByIdAsync(mapping.RefUserId.Value);
        
        var response = _mapper.Map<DeviceUserMappingResponseDto>(mapping);
        return BaseResponse<DeviceUserMappingResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<DeviceUserMappingResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var mappings = await _mappingRepository.GetPagedAsync(parameters);
        
        // Load navigation properties for all mappings
        foreach (var mapping in mappings.Items)
        {
            if (mapping.RefDeviceId.HasValue)
                mapping.Device = await _deviceRepository.GetByIdAsync(mapping.RefDeviceId.Value);
            if (mapping.RefUserId.HasValue)
                mapping.User = await _userRepository.GetByIdAsync(mapping.RefUserId.Value);
        }
        
        var dtos = _mapper.Map<List<DeviceUserMappingResponseDto>>(mappings.Items);
        
        var result = new PaginatedResult<DeviceUserMappingResponseDto>
        {
            Items = dtos,
            TotalCount = mappings.TotalCount,
            PageNumber = mappings.PageNumber,
            PageSize = mappings.PageSize
        };
        
        return BaseResponse<PaginatedResult<DeviceUserMappingResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<DeviceUserMappingResponseDto>> CreateAsync(int deviceId, int userId)
    {
        // Validate device exists
        var device = await _deviceRepository.GetByIdAsync(deviceId);
        if (device == null)
            return BaseResponse<DeviceUserMappingResponseDto>.Fail($"Device with ID {deviceId} not found.");
        
        // Validate user exists
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return BaseResponse<DeviceUserMappingResponseDto>.Fail($"User with ID {userId} not found.");
        
        // Check if mapping already exists
        var existingMappings = await _mappingRepository.FindAsync(dum => dum.RefDeviceId == deviceId && dum.RefUserId == userId);
        if (existingMappings.Any())
            return BaseResponse<DeviceUserMappingResponseDto>.Fail($"User '{user.UserName}' already has access to device '{device.DeviceName ?? device.DeviceNo}'.");
        
        var mapping = new DeviceUserMapping
        {
            RefDeviceId = deviceId,
            RefUserId = userId,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false
        };
        
        await _mappingRepository.AddAsync(mapping);
        
        mapping.Device = device;
        mapping.User = user;
        
        var response = _mapper.Map<DeviceUserMappingResponseDto>(mapping);
        return BaseResponse<DeviceUserMappingResponseDto>.Ok(response, $"User '{user.UserName}' granted access to device '{device.DeviceName ?? device.DeviceNo}' successfully.");
    }

public async Task<BaseResponse<DeviceUserMappingResponseDto>> UpdateAsync(int id, int deviceId, int userId)
{
    // Get existing mapping
    var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
    if (mapping == null)
        return BaseResponse<DeviceUserMappingResponseDto>.Fail($"Device user mapping with ID {id} not found.");
    
    // Validate new device exists
    var device = await _deviceRepository.GetByIdAsync(deviceId);
    if (device == null)
        return BaseResponse<DeviceUserMappingResponseDto>.Fail($"Device with ID {deviceId} not found.");
    
    // Validate new user exists
    var user = await _userRepository.GetByIdAsync(userId);
    if (user == null)
        return BaseResponse<DeviceUserMappingResponseDto>.Fail($"User with ID {userId} not found.");
    
    // Check if new mapping would create duplicate (different id)
    var existingMappings = await _mappingRepository.FindAsync(dum => dum.RefDeviceId == deviceId && dum.RefUserId == userId && dum.Id != id);
    if (existingMappings.Any())
        return BaseResponse<DeviceUserMappingResponseDto>.Fail($"User '{user.UserName}' already has access to device '{device.DeviceName ?? device.DeviceNo}'.");
    
    // Update mapping
    mapping.RefDeviceId = deviceId;
    mapping.RefUserId = userId;
    mapping.ModifiedDate = DateTime.UtcNow;
    
    await _mappingRepository.UpdateAsync(mapping);
    
    // Load fresh navigation properties
    mapping.Device = device;
    mapping.User = user;
    
    var response = _mapper.Map<DeviceUserMappingResponseDto>(mapping);
    return BaseResponse<DeviceUserMappingResponseDto>.Ok(response, "Device user mapping updated successfully.");
}

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
        if (mapping == null)
            return BaseResponse<bool>.Fail($"Device user mapping with ID {id} not found.");
        
        await _mappingRepository.SoftDeleteAsync(mapping);
        return BaseResponse<bool>.Ok(true, "Device user access removed successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
        if (mapping == null)
            return BaseResponse<bool>.Fail($"Device user mapping with ID {id} not found.");
        
        await _mappingRepository.RestoreAsync(mapping);
        return BaseResponse<bool>.Ok(true, "Device user access restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
            if (mapping != null)
                await _mappingRepository.SoftDeleteAsync(mapping);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} device user mappings removed successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var mapping = await _mappingRepository.GetByIdAsync(id, true, true);
            if (mapping != null)
                await _mappingRepository.RestoreAsync(mapping);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} device user mappings restored successfully.");
    }

    public async Task<BaseResponse<IEnumerable<DeviceUserMappingResponseDto>>> GetByDeviceIdAsync(int deviceId, bool includeDeleted = false)
    {
        var mappings = await _mappingRepository.FindAsync(dum => dum.RefDeviceId == deviceId, includeDeleted, true);
        
        foreach (var mapping in mappings)
        {
            if (mapping.RefUserId.HasValue)
                mapping.User = await _userRepository.GetByIdAsync(mapping.RefUserId.Value);
        }
        
        var response = _mapper.Map<IEnumerable<DeviceUserMappingResponseDto>>(mappings);
        return BaseResponse<IEnumerable<DeviceUserMappingResponseDto>>.Ok(response);
    }

    public async Task<BaseResponse<IEnumerable<DeviceUserMappingResponseDto>>> GetByUserIdAsync(int userId, bool includeDeleted = false)
    {
        var mappings = await _mappingRepository.FindAsync(dum => dum.RefUserId == userId, includeDeleted, true);
        
        foreach (var mapping in mappings)
        {
            if (mapping.RefDeviceId.HasValue)
                mapping.Device = await _deviceRepository.GetByIdAsync(mapping.RefDeviceId.Value);
        }
        
        var response = _mapper.Map<IEnumerable<DeviceUserMappingResponseDto>>(mappings);
        return BaseResponse<IEnumerable<DeviceUserMappingResponseDto>>.Ok(response);
    }
}