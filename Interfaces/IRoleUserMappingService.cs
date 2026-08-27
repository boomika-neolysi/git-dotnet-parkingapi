using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.RoleUserMapping;

namespace ParkingAPI.Interfaces;

public interface IRoleUserMappingService
{
    Task<BaseResponse<RoleUserMappingResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<RoleUserMappingResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<RoleUserMappingResponseDto>> CreateAsync(int userId, int roleId);
    Task<BaseResponse<RoleUserMappingResponseDto>> UpdateAsync(int id, int userId, int roleId);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    
    // OPTIONAL: Add these if needed
    // Task<BaseResponse<IEnumerable<RoleUserMappingResponseDto>>> GetByUserIdAsync(int userId, bool includeDeleted = false);
    // Task<BaseResponse<IEnumerable<RoleUserMappingResponseDto>>> GetByRoleIdAsync(int roleId, bool includeDeleted = false);
}