using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.ParkingZoneCapacity;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class ParkingZoneCapacityService : IParkingZoneCapacityService
{
    private readonly IGenericRepository<ParkingZoneCapacity> _repository;
    private readonly IGenericRepository<ParkingZoneMaster> _zoneRepository;
    private readonly IGenericRepository<Referencelist> _vehicleTypeRepository;
    private readonly IMapper _mapper;

    public ParkingZoneCapacityService(
        IGenericRepository<ParkingZoneCapacity> repository,
        IGenericRepository<ParkingZoneMaster> zoneRepository,
        IGenericRepository<Referencelist> vehicleTypeRepository,
        IMapper mapper)
    {
        _repository = repository;
        _zoneRepository = zoneRepository;
        _vehicleTypeRepository = vehicleTypeRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<ParkingZoneCapacityResponseDto>> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return BaseResponse<ParkingZoneCapacityResponseDto>.Fail($"Parking zone capacity with ID {id} not found.");
        
        // Load navigation properties - FIXED with null checks
        var zone = await _zoneRepository.GetByIdAsync(entity.RefParkingZoneMasterId);
        if (zone != null)
            entity.ParkingZoneMaster = zone;
            
        if (entity.RefRlvehicleTypeId.HasValue)
        {
            var vehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
            if (vehicleType != null)
                entity.VehicleType = vehicleType;
        }
        
        var response = _mapper.Map<ParkingZoneCapacityResponseDto>(entity);
        return BaseResponse<ParkingZoneCapacityResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<ParkingZoneCapacityResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var entities = await _repository.GetPagedAsync(parameters);
        
        foreach (var entity in entities.Items)
        {
            var zone = await _zoneRepository.GetByIdAsync(entity.RefParkingZoneMasterId);
            if (zone != null)
                entity.ParkingZoneMaster = zone;
                
            if (entity.RefRlvehicleTypeId.HasValue)
            {
                var vehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
                if (vehicleType != null)
                    entity.VehicleType = vehicleType;
            }
        }
        
        var dtos = _mapper.Map<List<ParkingZoneCapacityResponseDto>>(entities.Items);
        
        var result = new PaginatedResult<ParkingZoneCapacityResponseDto>
        {
            Items = dtos,
            TotalCount = entities.TotalCount,
            PageNumber = entities.PageNumber,
            PageSize = entities.PageSize
        };
        
        return BaseResponse<PaginatedResult<ParkingZoneCapacityResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<ParkingZoneCapacityResponseDto>> CreateAsync(ParkingZoneCapacityCreateDto createDto)
    {
        // Validate zone exists
        var zone = await _zoneRepository.GetByIdAsync(createDto.RefParkingZoneMasterId);
        if (zone == null)
            return BaseResponse<ParkingZoneCapacityResponseDto>.Fail($"Parking zone with ID {createDto.RefParkingZoneMasterId} not found.");
        
        var entity = _mapper.Map<ParkingZoneCapacity>(createDto);
        entity.CreatedDate = DateTime.UtcNow;
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsActive = true;
        entity.IsDeleted = false;
        
        await _repository.AddAsync(entity);
        
        var response = _mapper.Map<ParkingZoneCapacityResponseDto>(entity);
        return BaseResponse<ParkingZoneCapacityResponseDto>.Ok(response, "Parking zone capacity created successfully.");
    }

    public async Task<BaseResponse<ParkingZoneCapacityResponseDto>> UpdateAsync(ParkingZoneCapacityUpdateDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(updateDto.Id, true, true);
        if (entity == null)
            return BaseResponse<ParkingZoneCapacityResponseDto>.Fail($"Parking zone capacity with ID {updateDto.Id} not found.");
        
        _mapper.Map(updateDto, entity);
        entity.ModifiedDate = DateTime.UtcNow;
        
        await _repository.UpdateAsync(entity);
        
        var response = _mapper.Map<ParkingZoneCapacityResponseDto>(entity);
        return BaseResponse<ParkingZoneCapacityResponseDto>.Ok(response, "Parking zone capacity updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Parking zone capacity with ID {id} not found.");
        
        await _repository.SoftDeleteAsync(entity);
        return BaseResponse<bool>.Ok(true, "Parking zone capacity soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Parking zone capacity with ID {id} not found.");
        
        await _repository.RestoreAsync(entity);
        return BaseResponse<bool>.Ok(true, "Parking zone capacity restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.SoftDeleteAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} parking zone capacities soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.RestoreAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} parking zone capacities restored successfully.");
    }

    public async Task<BaseResponse<List<ParkingZoneCapacityListDto>>> GetByZoneIdAsync(int zoneId, bool includeDeleted = false)
    {
        var entities = await _repository.FindAsync(pzc => pzc.RefParkingZoneMasterId == zoneId, includeDeleted, true);
        
        foreach (var entity in entities)
        {
            var zone = await _zoneRepository.GetByIdAsync(entity.RefParkingZoneMasterId);
            if (zone != null)
                entity.ParkingZoneMaster = zone;
                
            if (entity.RefRlvehicleTypeId.HasValue)
            {
                var vehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
                if (vehicleType != null)
                    entity.VehicleType = vehicleType;
            }
        }
        
        var dtos = _mapper.Map<List<ParkingZoneCapacityListDto>>(entities);
        return BaseResponse<List<ParkingZoneCapacityListDto>>.Ok(dtos);
    }
}