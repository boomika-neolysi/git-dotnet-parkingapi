using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.ParkingZoneCapacity;

namespace ParkingAPI.Interfaces;

public interface IParkingZoneCapacityService
{
    Task<BaseResponse<ParkingZoneCapacityResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<ParkingZoneCapacityResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<ParkingZoneCapacityResponseDto>> CreateAsync(ParkingZoneCapacityCreateDto createDto);
    Task<BaseResponse<ParkingZoneCapacityResponseDto>> UpdateAsync(ParkingZoneCapacityUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    Task<BaseResponse<List<ParkingZoneCapacityListDto>>> GetByZoneIdAsync(int zoneId, bool includeDeleted = false);
}