using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.DeviceUserMapping;

namespace ParkingAPI.Interfaces;

public interface IDeviceUserMappingService
{
    Task<BaseResponse<DeviceUserMappingResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<DeviceUserMappingResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<DeviceUserMappingResponseDto>> CreateAsync(int deviceId, int userId);
    Task<BaseResponse<DeviceUserMappingResponseDto>> UpdateAsync(int id, int deviceId, int userId);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    
    // ADD THESE MISSING METHODS
    Task<BaseResponse<IEnumerable<DeviceUserMappingResponseDto>>> GetByDeviceIdAsync(int deviceId, bool includeDeleted = false);
    Task<BaseResponse<IEnumerable<DeviceUserMappingResponseDto>>> GetByUserIdAsync(int userId, bool includeDeleted = false);
}