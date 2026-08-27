using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Tariff;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class TariffService : ITariffService
{
    private readonly IGenericRepository<Tariff> _repository;
    private readonly IGenericRepository<ParkingZoneMaster> _zoneRepository;
    private readonly IGenericRepository<Referencelist> _vehicleTypeRepository;
    private readonly IMapper _mapper;

    public TariffService(
        IGenericRepository<Tariff> repository,
        IGenericRepository<ParkingZoneMaster> zoneRepository,
        IGenericRepository<Referencelist> vehicleTypeRepository,
        IMapper mapper)
    {
        _repository = repository;
        _zoneRepository = zoneRepository;
        _vehicleTypeRepository = vehicleTypeRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<TariffResponseDto>> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return BaseResponse<TariffResponseDto>.Fail($"Tariff with ID {id} not found.");
        
        if (entity.RefParkingZoneMasterId.HasValue)
            entity.ParkingZoneMaster = await _zoneRepository.GetByIdAsync(entity.RefParkingZoneMasterId.Value);
        if (entity.RefRlvehicleTypeId.HasValue)
            entity.VehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
        
        var response = _mapper.Map<TariffResponseDto>(entity);
        return BaseResponse<TariffResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<TariffResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var entities = await _repository.GetPagedAsync(parameters);
        
        foreach (var entity in entities.Items)
        {
            if (entity.RefParkingZoneMasterId.HasValue)
                entity.ParkingZoneMaster = await _zoneRepository.GetByIdAsync(entity.RefParkingZoneMasterId.Value);
            if (entity.RefRlvehicleTypeId.HasValue)
                entity.VehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
        }
        
        var dtos = _mapper.Map<List<TariffResponseDto>>(entities.Items);
        
        var result = new PaginatedResult<TariffResponseDto>
        {
            Items = dtos,
            TotalCount = entities.TotalCount,
            PageNumber = entities.PageNumber,
            PageSize = entities.PageSize
        };
        
        return BaseResponse<PaginatedResult<TariffResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<TariffResponseDto>> CreateAsync(TariffCreateDto createDto)
    {
        var entity = _mapper.Map<Tariff>(createDto);
        entity.CreatedDate = DateTime.UtcNow;
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsActive = true;
        entity.IsDeleted = false;
        
        await _repository.AddAsync(entity);
        
        var response = _mapper.Map<TariffResponseDto>(entity);
        return BaseResponse<TariffResponseDto>.Ok(response, "Tariff created successfully.");
    }

    public async Task<BaseResponse<TariffResponseDto>> UpdateAsync(TariffUpdateDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(updateDto.Id, true, true);
        if (entity == null)
            return BaseResponse<TariffResponseDto>.Fail($"Tariff with ID {updateDto.Id} not found.");
        
        _mapper.Map(updateDto, entity);
        entity.ModifiedDate = DateTime.UtcNow;
        
        await _repository.UpdateAsync(entity);
        
        var response = _mapper.Map<TariffResponseDto>(entity);
        return BaseResponse<TariffResponseDto>.Ok(response, "Tariff updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Tariff with ID {id} not found.");
        
        await _repository.SoftDeleteAsync(entity);
        return BaseResponse<bool>.Ok(true, "Tariff soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Tariff with ID {id} not found.");
        
        await _repository.RestoreAsync(entity);
        return BaseResponse<bool>.Ok(true, "Tariff restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.SoftDeleteAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} tariffs soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.RestoreAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} tariffs restored successfully.");
    }

    public async Task<BaseResponse<List<TariffResponseDto>>> GetByZoneIdAsync(int zoneId, bool includeDeleted = false)
    {
        var entities = await _repository.FindAsync(t => t.RefParkingZoneMasterId == zoneId, includeDeleted, true);
        
        foreach (var entity in entities)
        {
            if (entity.RefParkingZoneMasterId.HasValue)
                entity.ParkingZoneMaster = await _zoneRepository.GetByIdAsync(entity.RefParkingZoneMasterId.Value);
            if (entity.RefRlvehicleTypeId.HasValue)
                entity.VehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
        }
        
        var dtos = _mapper.Map<List<TariffResponseDto>>(entities);
        return BaseResponse<List<TariffResponseDto>>.Ok(dtos);
    }

    public async Task<BaseResponse<List<TariffResponseDto>>> GetByVehicleTypeIdAsync(int vehicleTypeId, bool includeDeleted = false)
    {
        var entities = await _repository.FindAsync(t => t.RefRlvehicleTypeId == vehicleTypeId, includeDeleted, true);
        
        foreach (var entity in entities)
        {
            if (entity.RefParkingZoneMasterId.HasValue)
                entity.ParkingZoneMaster = await _zoneRepository.GetByIdAsync(entity.RefParkingZoneMasterId.Value);
            if (entity.RefRlvehicleTypeId.HasValue)
                entity.VehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
        }
        
        var dtos = _mapper.Map<List<TariffResponseDto>>(entities);
        return BaseResponse<List<TariffResponseDto>>.Ok(dtos);
    }
}