using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.DriverMaster;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class DriverMasterService : IDriverMasterService
{
    private readonly IGenericRepository<DriverMaster> _repository;
    private readonly IMapper _mapper;

    public DriverMasterService(IGenericRepository<DriverMaster> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<DriverMasterResponseDto>> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return BaseResponse<DriverMasterResponseDto>.Fail($"Driver with ID {id} not found.");
        
        var response = _mapper.Map<DriverMasterResponseDto>(entity);
        return BaseResponse<DriverMasterResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<DriverMasterResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var entities = await _repository.GetPagedAsync(parameters);
        var dtos = _mapper.Map<List<DriverMasterResponseDto>>(entities.Items);
        
        var result = new PaginatedResult<DriverMasterResponseDto>
        {
            Items = dtos,
            TotalCount = entities.TotalCount,
            PageNumber = entities.PageNumber,
            PageSize = entities.PageSize
        };
        
        return BaseResponse<PaginatedResult<DriverMasterResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<DriverMasterResponseDto>> CreateAsync(DriverMasterCreateDto createDto)
    {
        var entity = _mapper.Map<DriverMaster>(createDto);
        entity.CreatedDate = DateTime.UtcNow;
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsActive = true;
        entity.IsDeleted = false;
        
        await _repository.AddAsync(entity);
        
        var response = _mapper.Map<DriverMasterResponseDto>(entity);
        return BaseResponse<DriverMasterResponseDto>.Ok(response, "Driver created successfully.");
    }

    public async Task<BaseResponse<DriverMasterResponseDto>> UpdateAsync(DriverMasterUpdateDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(updateDto.Id, true, true);
        if (entity == null)
            return BaseResponse<DriverMasterResponseDto>.Fail($"Driver with ID {updateDto.Id} not found.");
        
        _mapper.Map(updateDto, entity);
        entity.ModifiedDate = DateTime.UtcNow;
        
        await _repository.UpdateAsync(entity);
        
        var response = _mapper.Map<DriverMasterResponseDto>(entity);
        return BaseResponse<DriverMasterResponseDto>.Ok(response, "Driver updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Driver with ID {id} not found.");
        
        await _repository.SoftDeleteAsync(entity);
        return BaseResponse<bool>.Ok(true, "Driver soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Driver with ID {id} not found.");
        
        await _repository.RestoreAsync(entity);
        return BaseResponse<bool>.Ok(true, "Driver restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.SoftDeleteAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} drivers soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.RestoreAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} drivers restored successfully.");
    }
}