using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.UserParkingZoneMapping;

namespace ParkingAPI.Interfaces;

public interface IUserParkingZoneMappingService
{
    Task<BaseResponse<UserParkingZoneMappingResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<UserParkingZoneMappingResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<UserParkingZoneMappingResponseDto>> CreateAsync(int userId, int zoneId);
    Task<BaseResponse<UserParkingZoneMappingResponseDto>> UpdateAsync(int id, int userId, int zoneId); 
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    
    // ADD THESE MISSING METHODS
    Task<BaseResponse<IEnumerable<UserParkingZoneMappingResponseDto>>> GetByUserIdAsync(int userId, bool includeDeleted = false);
    Task<BaseResponse<IEnumerable<UserParkingZoneMappingResponseDto>>> GetByZoneIdAsync(int zoneId, bool includeDeleted = false);
}