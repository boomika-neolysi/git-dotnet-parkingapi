using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Holding;

namespace ParkingAPI.Interfaces;

public interface IHoldingService
{
    Task<BaseResponse<HoldingResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<HoldingResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<HoldingResponseDto>> CreateAsync(HoldingCreateDto createDto);
    Task<BaseResponse<HoldingResponseDto>> UpdateAsync(HoldingUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
}