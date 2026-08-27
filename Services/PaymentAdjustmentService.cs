// PaymentAdjustmentService.cs
using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.PaymentAdjustment;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class PaymentAdjustmentService : IPaymentAdjustmentService
{
    private readonly IGenericRepository<PaymentAdjustment> _repository;
    private readonly IMapper _mapper;

    public PaymentAdjustmentService(IGenericRepository<PaymentAdjustment> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<PaymentAdjustmentResponseDto>> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            return BaseResponse<PaymentAdjustmentResponseDto>.Fail($"Payment adjustment with ID {id} not found.");
        
        return BaseResponse<PaymentAdjustmentResponseDto>.Ok(_mapper.Map<PaymentAdjustmentResponseDto>(entity));
    }

    public async Task<BaseResponse<PaginatedResult<PaymentAdjustmentResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var entities = await _repository.GetPagedAsync(parameters);
        var dtos = _mapper.Map<List<PaymentAdjustmentResponseDto>>(entities.Items);
        
        var result = new PaginatedResult<PaymentAdjustmentResponseDto>
        {
            Items = dtos,
            TotalCount = entities.TotalCount,
            PageNumber = entities.PageNumber,
            PageSize = entities.PageSize
        };
        
        return BaseResponse<PaginatedResult<PaymentAdjustmentResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<PaymentAdjustmentResponseDto>> CreateAsync(PaymentAdjustmentCreateDto createDto)
    {
        var entity = _mapper.Map<PaymentAdjustment>(createDto);
        entity.CreatedDate = DateTime.UtcNow;
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsActive = true;
        entity.IsDeleted = false;
        
        await _repository.AddAsync(entity);
        
        return BaseResponse<PaymentAdjustmentResponseDto>.Ok(_mapper.Map<PaymentAdjustmentResponseDto>(entity), "Payment adjustment created successfully.");
    }

    public async Task<BaseResponse<PaymentAdjustmentResponseDto>> UpdateAsync(PaymentAdjustmentUpdateDto updateDto)
    {
        var entity = await _repository.GetByIdAsync(updateDto.Id, true, true);
        if (entity == null)
            return BaseResponse<PaymentAdjustmentResponseDto>.Fail($"Payment adjustment with ID {updateDto.Id} not found.");
        
        _mapper.Map(updateDto, entity);
        entity.ModifiedDate = DateTime.UtcNow;
        
        await _repository.UpdateAsync(entity);
        
        return BaseResponse<PaymentAdjustmentResponseDto>.Ok(_mapper.Map<PaymentAdjustmentResponseDto>(entity), "Payment adjustment updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Payment adjustment with ID {id} not found.");
        
        await _repository.SoftDeleteAsync(entity);
        return BaseResponse<bool>.Ok(true, "Payment adjustment soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id, true, true);
        if (entity == null)
            return BaseResponse<bool>.Fail($"Payment adjustment with ID {id} not found.");
        
        await _repository.RestoreAsync(entity);
        return BaseResponse<bool>.Ok(true, "Payment adjustment restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.SoftDeleteAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} payment adjustments soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var entity = await _repository.GetByIdAsync(id, true, true);
            if (entity != null)
                await _repository.RestoreAsync(entity);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} payment adjustments restored successfully.");
    }
}
