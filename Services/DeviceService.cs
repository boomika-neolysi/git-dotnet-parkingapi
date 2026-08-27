using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Device;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class DeviceService : IDeviceService
{
    private readonly IGenericRepository<Device> _repository;
    private readonly IGenericRepository<Referencelist> _deviceTypeRepository;
    private readonly IMapper _mapper;

    public DeviceService(
        IGenericRepository<Device> repository,
        IGenericRepository<Referencelist> deviceTypeRepository,
        IMapper mapper)
    {
        _repository = repository;
        _deviceTypeRepository = deviceTypeRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<DeviceResponseDto>> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return BaseResponse<DeviceResponseDto>.Fail($"Device with ID {id} not found.");
        
        if (entity.RefRldeviceTypeId.HasValue)
            entity.DeviceType = await _deviceTypeRepository.GetByIdAsync(entity.RefRldeviceTypeId.Value);
        
        var response = _mapper.Map<DeviceResponseDto>(entity);
        return BaseResponse<DeviceResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<DeviceResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var entities = await _repository.GetPagedAsync(parameters);
        
        // Load navigation properties for all entities
        foreach (var entity in entities.Items)
        {
            if (entity.RefRldeviceTypeId.HasValue)
                entity.DeviceType = await _deviceTypeRepository.GetByIdAsync(entity.RefRldeviceTypeId.Value);
        }
        
        var dtos = _mapper.Map<List<DeviceResponseDto>>(entities.Items);
        
        var result = new PaginatedResult<DeviceResponseDto>
        {
            Items = dtos,
            TotalCount = entities.TotalCount,
            PageNumber = entities.PageNumber,
            PageSize = entities.PageSize
        };
        
        return BaseResponse<PaginatedResult<DeviceResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<DeviceResponseDto>> CreateAsync(DeviceCreateDto createDto)
    {
        // Check for duplicate device number
        if (!string.IsNullOrEmpty(createDto.DeviceNo))
        {
            var exists = await _repository.ExistsAsync(d => d.DeviceNo == createDto.DeviceNo);
            if (exists)
                return BaseResponse<DeviceResponseDto>.Fail($"Device number '{createDto.DeviceNo}' already exists.");
        }
        
        var entity = _mapper.Map<Device>(createDto);
        entity.CreatedDate = DateTime.UtcNow;
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsActive = true;
        entity.IsDeleted = false;
        
        await _repository.AddAsync(entity);
        
        var response = _mapper.Map<DeviceResponseDto>(entity);
        return BaseResponse<DeviceResponseDto>.Ok(response, "Device created successfully.");
    }

    public async Task<BaseResponse<DeviceResponseDto>> UpdateAsync(DeviceUpdateDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(updateDto.Id, true, true);
        if (entity == null)
            return BaseResponse<DeviceResponseDto>.Fail($"Device with ID {updateDto.Id} not found.");
        
        _mapper.Map(updateDto, entity);
        entity.ModifiedDate = DateTime.UtcNow;
        
        await _repository.UpdateAsync(entity);
        
        var response = _mapper.Map<DeviceResponseDto>(entity);
        return BaseResponse<DeviceResponseDto>.Ok(response, "Device updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Device with ID {id} not found.");
        
        await _repository.SoftDeleteAsync(entity);
        return BaseResponse<bool>.Ok(true, "Device soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Device with ID {id} not found.");
        
        await _repository.RestoreAsync(entity);
        return BaseResponse<bool>.Ok(true, "Device restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.SoftDeleteAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} devices soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.RestoreAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} devices restored successfully.");
    }

    // ADDED MISSING METHOD
    public async Task<BaseResponse<DeviceResponseDto>> GetByDeviceNoAsync(string deviceNo, bool includeDeleted = false)
    {
        var entities = await _repository.FindAsync(d => d.DeviceNo == deviceNo, includeDeleted, true);
        var entity = entities.FirstOrDefault();
        
        if (entity == null)
            return BaseResponse<DeviceResponseDto>.Fail($"Device with number '{deviceNo}' not found.");
        
        if (entity.RefRldeviceTypeId.HasValue)
            entity.DeviceType = await _deviceTypeRepository.GetByIdAsync(entity.RefRldeviceTypeId.Value);
        
        var response = _mapper.Map<DeviceResponseDto>(entity);
        return BaseResponse<DeviceResponseDto>.Ok(response);
    }
}