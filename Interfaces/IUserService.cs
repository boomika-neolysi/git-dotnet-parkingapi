using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.User;

namespace ParkingAPI.Interfaces;

public interface IUserService
{
    Task<BaseResponse<UserResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<UserDetailDto>> GetDetailByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<UserResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<UserResponseDto>> CreateAsync(UserCreateDto createDto);
    Task<BaseResponse<UserResponseDto>> UpdateAsync(UserUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
}