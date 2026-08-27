using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Tariff;

namespace ParkingAPI.Interfaces;

public interface ITariffService
{
    Task<BaseResponse<TariffResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<TariffResponseDto>>> GetAllAsync(QueryParameters parameters); 
    Task<BaseResponse<TariffResponseDto>> CreateAsync(TariffCreateDto createDto);
    Task<BaseResponse<TariffResponseDto>> UpdateAsync(TariffUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    
    // ADDED MISSING METHODS
    Task<BaseResponse<List<TariffResponseDto>>> GetByZoneIdAsync(int zoneId, bool includeDeleted = false);  
    Task<BaseResponse<List<TariffResponseDto>>> GetByVehicleTypeIdAsync(int vehicleTypeId, bool includeDeleted = false);  
}