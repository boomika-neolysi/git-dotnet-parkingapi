using ParkingAPI.DTOs.Auth;
using ParkingAPI.DTOs.Common;

namespace ParkingAPI.Interfaces;

public interface IAuthService
{
    Task<BaseResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request);
    Task<BaseResponse<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request);
    Task<BaseResponse<bool>> ChangePasswordAsync(ChangePasswordDto request);
    Task<BaseResponse<bool>> LogoutAsync(int userId);
    Task<BaseResponse<AuthUserResponseDto>> GetCurrentUserAsync(int userId);
}