using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.VehicleMaster;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class VehicleMasterService : IVehicleMasterService
{
    private readonly IGenericRepository<VehicleMaster> _repository;
    private readonly IGenericRepository<Referencelist> _vehicleTypeRepository;
    private readonly IMapper _mapper;

    public VehicleMasterService(
        IGenericRepository<VehicleMaster> repository,
        IGenericRepository<Referencelist> vehicleTypeRepository,
        IMapper mapper)
    {
        _repository = repository;
        _vehicleTypeRepository = vehicleTypeRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<VehicleMasterResponseDto>> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<VehicleMasterResponseDto>.Fail($"Vehicle with ID {id} not found.");
        
        // Load VehicleType if needed
        if (entity.RefRlvehicleTypeId.HasValue && entity.VehicleType == null)
        {
            entity.VehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
        }
        
        var response = _mapper.Map<VehicleMasterResponseDto>(entity);
        return BaseResponse<VehicleMasterResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<VehicleMasterResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var entities = await _repository.GetPagedAsync(parameters);
        
        foreach (var entity in entities.Items)
        {
            if (entity.RefRlvehicleTypeId.HasValue && entity.VehicleType == null)
            {
                entity.VehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
            }
        }
        
        var dtos = _mapper.Map<List<VehicleMasterResponseDto>>(entities.Items);
        
        var result = new PaginatedResult<VehicleMasterResponseDto>
        {
            Items = dtos,
            TotalCount = entities.TotalCount,
            PageNumber = entities.PageNumber,
            PageSize = entities.PageSize
        };
        
        return BaseResponse<PaginatedResult<VehicleMasterResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<VehicleMasterResponseDto>> CreateAsync(VehicleMasterCreateDto createDto)
    {
        if (!string.IsNullOrEmpty(createDto.VehicleNo))
        {
            var exists = await _repository.ExistsAsync(v => v.VehicleNo == createDto.VehicleNo);
            if (exists)
                return BaseResponse<VehicleMasterResponseDto>.Fail($"Vehicle number '{createDto.VehicleNo}' already exists.");
        }
        
        var entity = _mapper.Map<VehicleMaster>(createDto);
        entity.CreatedDate = DateTime.UtcNow;
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsActive = true;
        entity.IsDeleted = false;
        
        await _repository.AddAsync(entity);
        
        // Load VehicleType for response
        if (entity.RefRlvehicleTypeId.HasValue)
        {
            entity.VehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
        }
        
        var response = _mapper.Map<VehicleMasterResponseDto>(entity);
        return BaseResponse<VehicleMasterResponseDto>.Ok(response, "Vehicle created successfully.");
    }

    public async Task<BaseResponse<VehicleMasterResponseDto>> UpdateAsync(VehicleMasterUpdateDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(updateDto.Id, true, true);
        if (entity == null)
            return BaseResponse<VehicleMasterResponseDto>.Fail($"Vehicle with ID {updateDto.Id} not found.");
        
        _mapper.Map(updateDto, entity);
        entity.ModifiedDate = DateTime.UtcNow;
        
        await _repository.UpdateAsync(entity);
        
        // Load VehicleType for response
        if (entity.RefRlvehicleTypeId.HasValue && entity.VehicleType == null)
        {
            entity.VehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
        }
        
        var response = _mapper.Map<VehicleMasterResponseDto>(entity);
        return BaseResponse<VehicleMasterResponseDto>.Ok(response, "Vehicle updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Vehicle with ID {id} not found.");
        
        await _repository.SoftDeleteAsync(entity);
        return BaseResponse<bool>.Ok(true, "Vehicle soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Vehicle with ID {id} not found.");
        
        await _repository.RestoreAsync(entity);
        return BaseResponse<bool>.Ok(true, "Vehicle restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.SoftDeleteAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} vehicles soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.RestoreAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} vehicles restored successfully.");
    }

    public async Task<BaseResponse<VehicleMasterResponseDto>> GetByVehicleNoAsync(string vehicleNo, bool includeDeleted = false)
    {
        var entities = await _repository.FindAsync(v => v.VehicleNo == vehicleNo, includeDeleted, true);
        var entity = entities.FirstOrDefault();
        
        if (entity == null)
            return BaseResponse<VehicleMasterResponseDto>.Fail($"Vehicle with number '{vehicleNo}' not found.");
        
        // Load VehicleType
        if (entity.RefRlvehicleTypeId.HasValue && entity.VehicleType == null)
        {
            entity.VehicleType = await _vehicleTypeRepository.GetByIdAsync(entity.RefRlvehicleTypeId.Value);
        }
        
        var response = _mapper.Map<VehicleMasterResponseDto>(entity);
        return BaseResponse<VehicleMasterResponseDto>.Ok(response);
    }
}