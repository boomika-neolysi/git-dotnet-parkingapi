using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.ParkingZoneMaster;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class ParkingZoneMasterService : IParkingZoneMasterService
{
    private readonly IGenericRepository<ParkingZoneMaster> _repository;
    private readonly IGenericRepository<Location> _locationRepository;
    private readonly IGenericRepository<Referencelist> _referencelistRepository;
    private readonly IMapper _mapper;

    public ParkingZoneMasterService(
        IGenericRepository<ParkingZoneMaster> repository,
        IGenericRepository<Location> locationRepository,
        IGenericRepository<Referencelist> referencelistRepository,
        IMapper mapper)
    {
        _repository = repository;
        _locationRepository = locationRepository;
        _referencelistRepository = referencelistRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<ParkingZoneMasterResponseDto>> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return BaseResponse<ParkingZoneMasterResponseDto>.Fail($"Parking zone with ID {id} not found.");
        
        // Load navigation properties
        if (entity.RefLocationId.HasValue)
            entity.Location = await _locationRepository.GetByIdAsync(entity.RefLocationId.Value);
        if (entity.RefRlPaymentTypeId.HasValue)
            entity.PaymentType = await _referencelistRepository.GetByIdAsync(entity.RefRlPaymentTypeId.Value);
        if (entity.RefRlTariffTypeId.HasValue)
            entity.TariffType = await _referencelistRepository.GetByIdAsync(entity.RefRlTariffTypeId.Value);
        
        var response = _mapper.Map<ParkingZoneMasterResponseDto>(entity);
        return BaseResponse<ParkingZoneMasterResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<ParkingZoneMasterResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var entities = await _repository.GetPagedAsync(parameters);
        
        foreach (var entity in entities.Items)
        {
            if (entity.RefLocationId.HasValue)
                entity.Location = await _locationRepository.GetByIdAsync(entity.RefLocationId.Value);
            if (entity.RefRlPaymentTypeId.HasValue)
                entity.PaymentType = await _referencelistRepository.GetByIdAsync(entity.RefRlPaymentTypeId.Value);
            if (entity.RefRlTariffTypeId.HasValue)
                entity.TariffType = await _referencelistRepository.GetByIdAsync(entity.RefRlTariffTypeId.Value);
        }
        
        var dtos = _mapper.Map<List<ParkingZoneMasterResponseDto>>(entities.Items);
        
        var result = new PaginatedResult<ParkingZoneMasterResponseDto>
        {
            Items = dtos,
            TotalCount = entities.TotalCount,
            PageNumber = entities.PageNumber,
            PageSize = entities.PageSize
        };
        
        return BaseResponse<PaginatedResult<ParkingZoneMasterResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<ParkingZoneMasterResponseDto>> CreateAsync(ParkingZoneMasterCreateDto createDto)
    {
        var entity = _mapper.Map<ParkingZoneMaster>(createDto);
        entity.CreatedDate = DateTime.UtcNow;
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsActive = true;
        entity.IsDeleted = false;
        
        await _repository.AddAsync(entity);
        
        var response = _mapper.Map<ParkingZoneMasterResponseDto>(entity);
        return BaseResponse<ParkingZoneMasterResponseDto>.Ok(response, "Parking zone created successfully.");
    }

    public async Task<BaseResponse<ParkingZoneMasterResponseDto>> UpdateAsync(ParkingZoneMasterUpdateDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(updateDto.Id, true, true);
        if (entity == null)
            return BaseResponse<ParkingZoneMasterResponseDto>.Fail($"Parking zone with ID {updateDto.Id} not found.");
        
        _mapper.Map(updateDto, entity);
        entity.ModifiedDate = DateTime.UtcNow;
        
        await _repository.UpdateAsync(entity);
        
        var response = _mapper.Map<ParkingZoneMasterResponseDto>(entity);
        return BaseResponse<ParkingZoneMasterResponseDto>.Ok(response, "Parking zone updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Parking zone with ID {id} not found.");
        
        await _repository.SoftDeleteAsync(entity);
        return BaseResponse<bool>.Ok(true, "Parking zone soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Parking zone with ID {id} not found.");
        
        await _repository.RestoreAsync(entity);
        return BaseResponse<bool>.Ok(true, "Parking zone restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.SoftDeleteAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} parking zones soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.RestoreAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} parking zones restored successfully.");
    }
}