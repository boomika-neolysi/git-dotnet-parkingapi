using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.VehicleMaster;

namespace ParkingAPI.Interfaces;

public interface IVehicleMasterService
{
    Task<BaseResponse<VehicleMasterResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<VehicleMasterResponseDto>>> GetAllAsync(QueryParameters parameters);  
    Task<BaseResponse<VehicleMasterResponseDto>> CreateAsync(VehicleMasterCreateDto createDto);
    Task<BaseResponse<VehicleMasterResponseDto>> UpdateAsync(VehicleMasterUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    
    // Get by vehicle number
    Task<BaseResponse<VehicleMasterResponseDto>> GetByVehicleNoAsync(string vehicleNo, bool includeDeleted = false);
}