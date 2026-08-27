using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.ParkingZoneMaster;

namespace ParkingAPI.Interfaces;

public interface IParkingZoneMasterService
{
    Task<BaseResponse<ParkingZoneMasterResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<ParkingZoneMasterResponseDto>>> GetAllAsync(QueryParameters parameters); 
    Task<BaseResponse<ParkingZoneMasterResponseDto>> CreateAsync(ParkingZoneMasterCreateDto createDto);
    Task<BaseResponse<ParkingZoneMasterResponseDto>> UpdateAsync(ParkingZoneMasterUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
}