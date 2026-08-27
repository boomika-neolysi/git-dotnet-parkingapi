// IPaymentAdjustmentService.cs
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.PaymentAdjustment;

namespace ParkingAPI.Interfaces;

public interface IPaymentAdjustmentService
{
    Task<BaseResponse<PaymentAdjustmentResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<PaymentAdjustmentResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<PaymentAdjustmentResponseDto>> CreateAsync(PaymentAdjustmentCreateDto createDto);
    Task<BaseResponse<PaymentAdjustmentResponseDto>> UpdateAsync(PaymentAdjustmentUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
}