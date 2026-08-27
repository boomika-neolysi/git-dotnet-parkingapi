// IRefundService.cs
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Refund;

namespace ParkingAPI.Interfaces;

public interface IRefundService
{
    Task<BaseResponse<RefundResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<RefundResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<RefundResponseDto>> CreateAsync(RefundCreateDto createDto);
    Task<BaseResponse<RefundResponseDto>> UpdateAsync(RefundUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
}