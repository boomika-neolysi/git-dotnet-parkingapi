using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Location;

namespace ParkingAPI.Interfaces;

public interface ILocationService
{
    Task<BaseResponse<LocationResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<LocationResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<LocationResponseDto>> CreateAsync(LocationCreateDto createDto);
    Task<BaseResponse<LocationResponseDto>> UpdateAsync(LocationUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
}