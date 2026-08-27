using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Refund;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class RefundService : IRefundService
{
    private readonly IGenericRepository<Refund> _refundRepository;
    private readonly IMapper _mapper;

    public RefundService(IGenericRepository<Refund> refundRepository, IMapper mapper)
    {
        _refundRepository = refundRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<RefundResponseDto>> GetByIdAsync(int id)
    {
        var entity = await _refundRepository.GetByIdAsync(id);
        if (entity == null)
            return BaseResponse<RefundResponseDto>.Fail($"Refund with ID {id} not found.");
        
        var response = _mapper.Map<RefundResponseDto>(entity);
        return BaseResponse<RefundResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<RefundResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var entities = await _refundRepository.GetPagedAsync(parameters);
        var dtos = _mapper.Map<List<RefundResponseDto>>(entities.Items);
        
        var result = new PaginatedResult<RefundResponseDto>
        {
            Items = dtos,
            TotalCount = entities.TotalCount,
            PageNumber = entities.PageNumber,
            PageSize = entities.PageSize
        };
        
        return BaseResponse<PaginatedResult<RefundResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<RefundResponseDto>> CreateAsync(RefundCreateDto createDto)
    {
        var entity = _mapper.Map<Refund>(createDto);
        entity.CreatedDate = DateTime.UtcNow;
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsActive = true;
        entity.IsDeleted = false;
        
        await _refundRepository.AddAsync(entity);
        
        var response = _mapper.Map<RefundResponseDto>(entity);
        return BaseResponse<RefundResponseDto>.Ok(response, "Refund created successfully.");
    }

    public async Task<BaseResponse<RefundResponseDto>> UpdateAsync(RefundUpdateDto updateDto)
    {
        var entity = await _refundRepository.GetByIdAsync(updateDto.Id, true, true);
        if (entity == null)
            return BaseResponse<RefundResponseDto>.Fail($"Refund with ID {updateDto.Id} not found.");
        
        _mapper.Map(updateDto, entity);
        entity.ModifiedDate = DateTime.UtcNow;
        
        await _refundRepository.UpdateAsync(entity);
        
        var response = _mapper.Map<RefundResponseDto>(entity);
        return BaseResponse<RefundResponseDto>.Ok(response, "Refund updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var entity = await _refundRepository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Refund with ID {id} not found.");
        
        await _refundRepository.SoftDeleteAsync(entity);
        return BaseResponse<bool>.Ok(true, "Refund soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var entity = await _refundRepository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Refund with ID {id} not found.");
        
        await _refundRepository.RestoreAsync(entity);
        return BaseResponse<bool>.Ok(true, "Refund restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _refundRepository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _refundRepository.SoftDeleteAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} refunds soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _refundRepository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _refundRepository.RestoreAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} refunds restored successfully.");
    }
}