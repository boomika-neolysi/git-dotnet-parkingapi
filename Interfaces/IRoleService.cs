using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Role;

namespace ParkingAPI.Interfaces;

public interface IRoleService
{
    Task<BaseResponse<RoleResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<RoleResponseDto>>> GetAllAsync(QueryParameters parameters); 
    Task<BaseResponse<RoleResponseDto>> CreateAsync(RoleCreateDto createDto);
    Task<BaseResponse<RoleResponseDto>> UpdateAsync(RoleUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
}