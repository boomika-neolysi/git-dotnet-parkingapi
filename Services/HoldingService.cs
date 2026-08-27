using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Holding;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class HoldingService : IHoldingService
{
    private readonly IGenericRepository<Holding> _holdingRepository;
    private readonly IMapper _mapper;

    public HoldingService(IGenericRepository<Holding> holdingRepository, IMapper mapper)
    {
        _holdingRepository = holdingRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<HoldingResponseDto>> GetByIdAsync(int id)
    {
        var holding = await _holdingRepository.GetByIdAsync(id);
        if (holding == null)
            return BaseResponse<HoldingResponseDto>.Fail($"Holding with ID {id} not found.");
        
        var response = _mapper.Map<HoldingResponseDto>(holding);
        return BaseResponse<HoldingResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<HoldingResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var holdings = await _holdingRepository.GetPagedAsync(parameters);
        var dtos = _mapper.Map<List<HoldingResponseDto>>(holdings.Items);
        
        var result = new PaginatedResult<HoldingResponseDto>
        {
            Items = dtos,
            TotalCount = holdings.TotalCount,
            PageNumber = holdings.PageNumber,
            PageSize = holdings.PageSize
        };
        
        return BaseResponse<PaginatedResult<HoldingResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<HoldingResponseDto>> CreateAsync(HoldingCreateDto createDto)
    {
        // Check for duplicate name
        var existing = await _holdingRepository.FindAsync(h => h.Name == createDto.Name);
        if (existing.Any())
            return BaseResponse<HoldingResponseDto>.Fail($"Holding name '{createDto.Name}' already exists.");
        
        var holding = _mapper.Map<Holding>(createDto);
        holding.CreatedDate = DateTime.UtcNow;
        holding.ModifiedDate = DateTime.UtcNow;
        holding.IsActive = true;
        holding.IsDeleted = false;
        
        await _holdingRepository.AddAsync(holding);
        
        var response = _mapper.Map<HoldingResponseDto>(holding);
        return BaseResponse<HoldingResponseDto>.Ok(response, "Holding created successfully.");
    }

    public async Task<BaseResponse<HoldingResponseDto>> UpdateAsync(HoldingUpdateDto updateDto)
    {
        var holding = await _holdingRepository.GetByIdAsync(updateDto.Id, true, true);
        if (holding == null)
            return BaseResponse<HoldingResponseDto>.Fail($"Holding with ID {updateDto.Id} not found.");
        
        // Check for duplicate name if changed
        if (!string.IsNullOrEmpty(updateDto.Name) && updateDto.Name != holding.Name)
        {
            var existing = await _holdingRepository.FindAsync(h => h.Name == updateDto.Name && h.Id != updateDto.Id);
            if (existing.Any())
                return BaseResponse<HoldingResponseDto>.Fail($"Holding name '{updateDto.Name}' already exists.");
            holding.Name = updateDto.Name;
        }
        
        holding.Mobile = updateDto.Mobile ?? holding.Mobile;
        holding.Email = updateDto.Email ?? holding.Email;
        holding.Description = updateDto.Description ?? holding.Description;
        holding.RefLocationId = updateDto.RefLocationId ?? holding.RefLocationId;
        holding.IsActive = updateDto.IsActive ?? holding.IsActive;
        holding.ModifiedDate = DateTime.UtcNow;
        
        await _holdingRepository.UpdateAsync(holding);
        
        var response = _mapper.Map<HoldingResponseDto>(holding);
        return BaseResponse<HoldingResponseDto>.Ok(response, "Holding updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var holding = await _holdingRepository.GetByIdAsync(id, true, true);
        if (holding == null)
            return BaseResponse<bool>.Fail($"Holding with ID {id} not found.");
        
        await _holdingRepository.SoftDeleteAsync(holding);
        return BaseResponse<bool>.Ok(true, "Holding soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var holding = await _holdingRepository.GetByIdAsync(id, true, true);
        if (holding == null)
            return BaseResponse<bool>.Fail($"Holding with ID {id} not found.");
        
        await _holdingRepository.RestoreAsync(holding);
        return BaseResponse<bool>.Ok(true, "Holding restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var holding = await _holdingRepository.GetByIdAsync(id, true, true);
            if (holding != null)
                await _holdingRepository.SoftDeleteAsync(holding);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} holdings soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var holding = await _holdingRepository.GetByIdAsync(id, true, true);
            if (holding != null)
                await _holdingRepository.RestoreAsync(holding);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} holdings restored successfully.");
    }
}