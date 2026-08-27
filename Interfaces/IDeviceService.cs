using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Device;

namespace ParkingAPI.Interfaces;

public interface IDeviceService
{
    Task<BaseResponse<DeviceResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<DeviceResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<DeviceResponseDto>> CreateAsync(DeviceCreateDto createDto);
    Task<BaseResponse<DeviceResponseDto>> UpdateAsync(DeviceUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    Task<BaseResponse<DeviceResponseDto>> GetByDeviceNoAsync(string deviceNo, bool includeDeleted = false);
}