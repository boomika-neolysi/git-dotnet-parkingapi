using Microsoft.AspNetCore.Http;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Org;

namespace ParkingAPI.Interfaces;

public interface IOrgService
{
    Task<BaseResponse<OrgResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<OrgResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<OrgResponseDto>> CreateAsync(OrgCreateDto createDto);
    Task<BaseResponse<OrgResponseDto>> UpdateAsync(OrgUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    
    // Logo-specific methods
    Task<BaseResponse<OrgLogoResponseDto>> UploadLogoAsync(int id, IFormFile file);
    Task<BaseResponse<OrgLogoResponseDto>> GetLogoAsync(int id);
    Task<BaseResponse<bool>> DeleteLogoAsync(int id);
}