// ==================================================
// Services/ReferenceService.cs - FIXED
// ==================================================
using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Reference;
using ParkingAPI.DTOs.Referencelist;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class ReferenceService : IReferenceService
{
    private readonly IReferenceRepository _referenceRepository;  
    private readonly IReferencelistRepository _referencelistRepository;
    private readonly IMapper _mapper;

    public ReferenceService(
        IReferenceRepository referenceRepository,  
        IReferencelistRepository referencelistRepository,
        IMapper mapper)
    {
        _referenceRepository = referenceRepository;
        _referencelistRepository = referencelistRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<ReferenceResponseDto>> GetByIdAsync(int id)
    {
        var reference = await _referenceRepository.GetByIdAsync(id);
        if (reference == null)
            return BaseResponse<ReferenceResponseDto>.Fail($"Reference with ID {id} not found.");
        
        var response = _mapper.Map<ReferenceResponseDto>(reference);
        return BaseResponse<ReferenceResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<ReferenceResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var references = await _referenceRepository.GetPagedAsync(parameters);
        
        // Load ReferenceLists for each reference
        foreach (var reference in references.Items)
        {
            var referenceLists = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == reference.Id, false);
            reference.ReferenceLists = referenceLists.ToList();
        }
        
        var dtos = _mapper.Map<List<ReferenceResponseDto>>(references.Items);
        
        var result = new PaginatedResult<ReferenceResponseDto>
        {
            Items = dtos,
            TotalCount = references.TotalCount,
            PageNumber = references.PageNumber,
            PageSize = references.PageSize
        };
        
        return BaseResponse<PaginatedResult<ReferenceResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<ReferenceResponseDto>> CreateAsync(ReferenceCreateDto createDto)
    {
        // Check for duplicate name
        var existing = await _referenceRepository.FindAsync(r => r.Name == createDto.Name);
        if (existing.Any())
            return BaseResponse<ReferenceResponseDto>.Fail($"Reference name '{createDto.Name}' already exists.");
        
        var reference = _mapper.Map<Reference>(createDto);
        reference.CreatedDate = DateTime.UtcNow;
        reference.ModifiedDate = DateTime.UtcNow;
        reference.IsActive = true;
        reference.IsDeleted = false;
        
        await _referenceRepository.AddAsync(reference);
        
        var response = _mapper.Map<ReferenceResponseDto>(reference);
        return BaseResponse<ReferenceResponseDto>.Ok(response, "Reference created successfully.");
    }

    public async Task<BaseResponse<ReferenceResponseDto>> UpdateAsync(ReferenceUpdateDto updateDto)
    {
        var reference = await _referenceRepository.GetByIdAsync(updateDto.Id, true, true);
        if (reference == null)
            return BaseResponse<ReferenceResponseDto>.Fail($"Reference with ID {updateDto.Id} not found.");
        
        // Check for duplicate name if changed
        if (!string.IsNullOrEmpty(updateDto.Name) && updateDto.Name != reference.Name)
        {
            var existing = await _referenceRepository.FindAsync(r => r.Name == updateDto.Name && r.Id != updateDto.Id);
            if (existing.Any())
                return BaseResponse<ReferenceResponseDto>.Fail($"Reference name '{updateDto.Name}' already exists.");
            reference.Name = updateDto.Name;
        }
        
        reference.Description = updateDto.Description ?? reference.Description;
        reference.IsActive = updateDto.IsActive ?? reference.IsActive;
        reference.ModifiedDate = DateTime.UtcNow;
        
        await _referenceRepository.UpdateAsync(reference);
        
        var response = _mapper.Map<ReferenceResponseDto>(reference);
        return BaseResponse<ReferenceResponseDto>.Ok(response, "Reference updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var reference = await _referenceRepository.GetByIdAsync(id, true, true);
        if (reference == null)
            return BaseResponse<bool>.Fail($"Reference with ID {id} not found.");
        
        await _referenceRepository.SoftDeleteAsync(reference);
        return BaseResponse<bool>.Ok(true, "Reference soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var reference = await _referenceRepository.GetByIdAsync(id, true, true);
        if (reference == null)
            return BaseResponse<bool>.Fail($"Reference with ID {id} not found.");
        
        await _referenceRepository.RestoreAsync(reference);
        return BaseResponse<bool>.Ok(true, "Reference restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var reference = await _referenceRepository.GetByIdAsync(id, true, true);
            if (reference != null)
                await _referenceRepository.SoftDeleteAsync(reference);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} references soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var reference = await _referenceRepository.GetByIdAsync(id, true, true);
            if (reference != null)
                await _referenceRepository.RestoreAsync(reference);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} references restored successfully.");
    }

    public async Task<BaseResponse<IEnumerable<ReferenceResponseDto>>> GetActiveReferencesAsync()
    {
        var references = await _referenceRepository.FindAsync(r => r.IsActive == true && r.IsDeleted == false);
        
        foreach (var reference in references)
        {
            var referenceLists = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == reference.Id, false);
            reference.ReferenceLists = referenceLists.ToList();
        }
        
        var dtos = _mapper.Map<IEnumerable<ReferenceResponseDto>>(references);
        return BaseResponse<IEnumerable<ReferenceResponseDto>>.Ok(dtos);
    }

public async Task<BaseResponse<ReferenceResponseDto>> GetByNameAsync(string name)
{
    // Use IReferenceRepository which has GetByNameAsync
    var reference = await _referenceRepository.GetByNameAsync(name);
    if (reference == null)
        return BaseResponse<ReferenceResponseDto>.Fail($"Reference with name '{name}' not found.");
    
    // Load ReferenceLists
    var referenceLists = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == reference.Id, false);
    reference.ReferenceLists = referenceLists.ToList();
    
    var response = _mapper.Map<ReferenceResponseDto>(reference);
    return BaseResponse<ReferenceResponseDto>.Ok(response);
}

    public async Task<BaseResponse<List<ReferenceHierarchyDto>>> GetFullCategoryHierarchyAsync()
    {
        var references = await _referenceRepository.FindAsync(r => r.IsActive && !r.IsDeleted);
        var result = new List<ReferenceHierarchyDto>();
        
        foreach (var reference in references)
        {
            var referenceLists = await _referencelistRepository
                .GetByReferenceIdAsync(reference.Id, false);
            
            result.Add(new ReferenceHierarchyDto
            {
                Id = reference.Id,
                Name = reference.Name,
                Description = reference.Description,
                IsActive = reference.IsActive,
                Items = referenceLists.Select(rl => new ReferenceListItemDto
                {
                    Id = rl.Id,
                    Name = rl.Name,
                    Description = rl.Description,
                    IsActive = rl.IsActive
                }).ToList()
            });
        }
        
        return BaseResponse<List<ReferenceHierarchyDto>>.Ok(result);
    }

    public async Task<BaseResponse<List<ReferencelistListDto>>> GetSubcategoriesAsync(string parentName)
    {
        // FIXED: Use IReferenceRepository which has GetByNameAsync
        var parentReference = await _referenceRepository.GetByNameAsync(parentName);
        if (parentReference == null)
            return BaseResponse<List<ReferencelistListDto>>.Fail($"Reference '{parentName}' not found.");
        
        var subcategories = await _referencelistRepository
            .GetByReferenceIdAsync(parentReference.Id, false);
        
        var dtos = _mapper.Map<List<ReferencelistListDto>>(subcategories);
        return BaseResponse<List<ReferencelistListDto>>.Ok(dtos);
    }

    public async Task<BaseResponse<List<ReferenceSearchResultDto>>> SearchCategoriesAsync(string searchTerm, bool includeDeleted = false)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return BaseResponse<List<ReferenceSearchResultDto>>.Ok(new List<ReferenceSearchResultDto>());
        
        var references = await _referenceRepository.FindAsync(r => 
            (r.Name.Contains(searchTerm) || 
             (r.Description != null && r.Description.Contains(searchTerm))) &&
            (includeDeleted || !r.IsDeleted));
        
        var result = new List<ReferenceSearchResultDto>();
        
        foreach (var reference in references)
        {
            var referenceListCount = await _referencelistRepository
                .CountAsync(rl => rl.RefReferenceId == reference.Id && (includeDeleted || !rl.IsDeleted));
            
            result.Add(new ReferenceSearchResultDto
            {
                Id = reference.Id,
                Name = reference.Name,
                Description = reference.Description,
                ReferenceListCount = referenceListCount,
                IsActive = reference.IsActive
            });
        }
        
        return BaseResponse<List<ReferenceSearchResultDto>>.Ok(result);
    }
}