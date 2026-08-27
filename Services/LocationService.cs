using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Location;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class LocationService : ILocationService
{
    private readonly IGenericRepository<Location> _locationRepository;
    private readonly IMapper _mapper;

    public LocationService(IGenericRepository<Location> locationRepository, IMapper mapper)
    {
        _locationRepository = locationRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<LocationResponseDto>> GetByIdAsync(int id)
    {
        var location = await _locationRepository.GetByIdAsync(id);
        if (location == null)
            return BaseResponse<LocationResponseDto>.Fail($"Location with ID {id} not found.");
        
        var response = _mapper.Map<LocationResponseDto>(location);
        return BaseResponse<LocationResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<LocationResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var locations = await _locationRepository.GetPagedAsync(parameters);
        var dtos = _mapper.Map<List<LocationResponseDto>>(locations.Items);
        
        var result = new PaginatedResult<LocationResponseDto>
        {
            Items = dtos,
            TotalCount = locations.TotalCount,
            PageNumber = locations.PageNumber,
            PageSize = locations.PageSize
        };
        
        return BaseResponse<PaginatedResult<LocationResponseDto>>.Ok(result);
    }


    public async Task<BaseResponse<LocationResponseDto>> CreateAsync(LocationCreateDto createDto)
    {
        var location = _mapper.Map<Location>(createDto);
        location.CreatedDate = DateTime.UtcNow;
        location.ModifiedDate = DateTime.UtcNow;
        location.IsActive = true;
        location.IsDeleted = false;
        
        await _locationRepository.AddAsync(location);
        
        var response = _mapper.Map<LocationResponseDto>(location);
        return BaseResponse<LocationResponseDto>.Ok(response, "Location created successfully.");
    }

    public async Task<BaseResponse<LocationResponseDto>> UpdateAsync(LocationUpdateDto updateDto)
    {
        var location = await _locationRepository.GetByIdAsync(updateDto.Id, true, true);
        if (location == null)
            return BaseResponse<LocationResponseDto>.Fail($"Location with ID {updateDto.Id} not found.");
        
        location.Address1 = updateDto.Address1 ?? location.Address1;
        location.Address2 = updateDto.Address2 ?? location.Address2;
        location.Address3 = updateDto.Address3 ?? location.Address3;
        location.Address4 = updateDto.Address4 ?? location.Address4;
        location.IsActive = updateDto.IsActive ?? location.IsActive;
        location.ModifiedDate = DateTime.UtcNow;
        
        await _locationRepository.UpdateAsync(location);
        
        var response = _mapper.Map<LocationResponseDto>(location);
        return BaseResponse<LocationResponseDto>.Ok(response, "Location updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var location = await _locationRepository.GetByIdAsync(id, true, true);
        if (location == null)
            return BaseResponse<bool>.Fail($"Location with ID {id} not found.");
        
        await _locationRepository.SoftDeleteAsync(location);
        return BaseResponse<bool>.Ok(true, "Location soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var location = await _locationRepository.GetByIdAsync(id, true, true);
        if (location == null)
            return BaseResponse<bool>.Fail($"Location with ID {id} not found.");
        
        await _locationRepository.RestoreAsync(location);
        return BaseResponse<bool>.Ok(true, "Location restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var location = await _locationRepository.GetByIdAsync(id, true, true);
            if (location != null)
                await _locationRepository.SoftDeleteAsync(location);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} locations soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var location = await _locationRepository.GetByIdAsync(id, true, true);
            if (location != null)
                await _locationRepository.RestoreAsync(location);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} locations restored successfully.");
    }
}