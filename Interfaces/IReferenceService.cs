using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Reference;
using ParkingAPI.DTOs.Referencelist;

namespace ParkingAPI.Interfaces;

public interface IReferenceService
{
    Task<BaseResponse<ReferenceResponseDto>> GetByIdAsync(int id);
    Task<BaseResponse<PaginatedResult<ReferenceResponseDto>>> GetAllAsync(QueryParameters parameters);
    Task<BaseResponse<ReferenceResponseDto>> CreateAsync(ReferenceCreateDto createDto);
    Task<BaseResponse<ReferenceResponseDto>> UpdateAsync(ReferenceUpdateDto updateDto);
    Task<BaseResponse<bool>> DeleteAsync(int id);
    Task<BaseResponse<bool>> RestoreAsync(int id);
    Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids);
    Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids);
    Task<BaseResponse<IEnumerable<ReferenceResponseDto>>> GetActiveReferencesAsync();

    Task<BaseResponse<ReferenceResponseDto>> GetByNameAsync(string name);
    Task<BaseResponse<List<ReferenceHierarchyDto>>> GetFullCategoryHierarchyAsync();
    Task<BaseResponse<List<ReferencelistListDto>>> GetSubcategoriesAsync(string parentName);
    Task<BaseResponse<List<ReferenceSearchResultDto>>> SearchCategoriesAsync(string searchTerm, bool includeDeleted = false);    
}