using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.DriverMaster;

namespace ParkingAPI.Interfaces;

public interface IDriverMasterService
{
    Task<BaseResponse<DriverMasterResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<DriverMasterResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<DriverMasterResponseDto>> CreateAsync(DriverMasterCreateDto createDto);
    Task<BaseResponse<DriverMasterResponseDto>> UpdateAsync(DriverMasterUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
}