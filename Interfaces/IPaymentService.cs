using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Payment;

namespace ParkingAPI.Interfaces;

public interface IPaymentService
{
    Task<BaseResponse<PaymentResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<PaymentResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<PaymentResponseDto>> CreateAsync(PaymentCreateDto createDto);
    Task<BaseResponse<PaymentResponseDto>> UpdateAsync(PaymentUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    
    // ADDED MISSING METHODS
    Task<BaseResponse<List<PaymentResponseDto>>> GetByTicketIdAsync(int ticketId, bool includeDeleted = false);
}