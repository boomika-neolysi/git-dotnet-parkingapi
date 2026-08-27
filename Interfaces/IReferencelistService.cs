using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Referencelist;

namespace ParkingAPI.Interfaces;

public interface IReferencelistService
{
    Task<BaseResponse<ReferencelistResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<ReferencelistResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<ReferencelistResponseDto>> CreateAsync(ReferencelistCreateDto createDto);
    Task<BaseResponse<ReferencelistResponseDto>> UpdateAsync(ReferencelistUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    Task<BaseResponse<IEnumerable<ReferencelistResponseDto>>> GetByReferenceIdAsync(int referenceId, bool includeDeleted = false); 

    Task<BaseResponse<List<ReferencelistResponseDto>>> GetByApplicationRefListNameAsync(string? name = null);  
    Task<BaseResponse<List<ReferencelistResponseDto>>> GetReferenceListByReferenceNameAsync(string referenceName);
    Task<BaseResponse<ReferencelistResponseDto>> GetReferenceListByNameAsync(string name);
    Task<BaseResponse<List<ReferencelistResponseDto>>> GetReferenceListByDescriptionAsync(string description, bool exactMatch = false);  
    Task<BaseResponse<List<ReferencelistResponseDto>>> GetReferenceListByLikeAsync(string searchTerm); 
}