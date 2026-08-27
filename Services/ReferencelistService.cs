using AutoMapper;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Referencelist;
using ParkingAPI.Interfaces;
using ParkingAPI.Models;

namespace ParkingAPI.Services;

public class ReferencelistService : IReferencelistService
{
    private readonly IReferencelistRepository _referencelistRepository;
    private readonly IReferenceRepository _referenceRepository;
    private readonly IMapper _mapper;

    public ReferencelistService(
        IReferencelistRepository referencelistRepository,
        IReferenceRepository referenceRepository,
        IMapper mapper)
    {
        _referencelistRepository = referencelistRepository;
        _referenceRepository = referenceRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<ReferencelistResponseDto>> GetByIdAsync(int id)
    {
        var item = await _referencelistRepository.GetByIdAsync(id);
        if (item == null)
            return BaseResponse<ReferencelistResponseDto>.Fail($"Reference list item with ID {id} not found.");

        // Load children if needed
        if (item != null)
        {
            var children = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == item.Id, false);
            item.Children = children.ToList();
        }
        
        var response = _mapper.Map<ReferencelistResponseDto>(item);
        return BaseResponse<ReferencelistResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<PaginatedResult<ReferencelistResponseDto>>> GetAllAsync(QueryParameters parameters)
    {
        var items = await _referencelistRepository.GetPagedAsync(parameters);
        
        // Load ParentReference and Children for each item
        foreach (var item in items.Items)
        {
            if (item.RefReferenceId.HasValue)
                item.ParentReference = await _referenceRepository.GetByIdAsync(item.RefReferenceId.Value);
            
            var children = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == item.Id, false);
            item.Children = children.ToList();
        }
        
        var dtos = _mapper.Map<List<ReferencelistResponseDto>>(items.Items);
        
        var result = new PaginatedResult<ReferencelistResponseDto>
        {
            Items = dtos,
            TotalCount = items.TotalCount,
            PageNumber = items.PageNumber,
            PageSize = items.PageSize
        };
        
        return BaseResponse<PaginatedResult<ReferencelistResponseDto>>.Ok(result);
    }

    public async Task<BaseResponse<ReferencelistResponseDto>> CreateAsync(ReferencelistCreateDto createDto)
    {
        // Validate parent reference exists if provided
        if (createDto.RefReferenceId.HasValue)
        {
            var parentRef = await _referenceRepository.GetByIdAsync(createDto.RefReferenceId.Value);
            if (parentRef == null)
                return BaseResponse<ReferencelistResponseDto>.Fail($"Parent reference with ID {createDto.RefReferenceId} not found.");
        }
        
        var item = _mapper.Map<Referencelist>(createDto);
        item.CreatedDate = DateTime.UtcNow;
        item.ModifiedDate = DateTime.UtcNow;
        item.IsActive = true;
        item.IsDeleted = false;
        
        await _referencelistRepository.AddAsync(item);
        
        var response = _mapper.Map<ReferencelistResponseDto>(item);
        return BaseResponse<ReferencelistResponseDto>.Ok(response, "Reference list item created successfully.");
    }

    public async Task<BaseResponse<ReferencelistResponseDto>> UpdateAsync(ReferencelistUpdateDto updateDto)
    {
        var item = await _referencelistRepository.GetByIdAsync(updateDto.Id, true, true);
        if (item == null)
            return BaseResponse<ReferencelistResponseDto>.Fail($"Reference list item with ID {updateDto.Id} not found.");
        
        // Validate parent reference exists if provided
        if (updateDto.RefReferenceId.HasValue)
        {
            var parentRef = await _referenceRepository.GetByIdAsync(updateDto.RefReferenceId.Value);
            if (parentRef == null)
                return BaseResponse<ReferencelistResponseDto>.Fail($"Parent reference with ID {updateDto.RefReferenceId} not found.");
        }
        
        item.Name = updateDto.Name ?? item.Name;
        item.Description = updateDto.Description ?? item.Description;
        item.RefReferenceId = updateDto.RefReferenceId ?? item.RefReferenceId;
        item.IsActive = updateDto.IsActive ?? item.IsActive;
        item.ModifiedDate = DateTime.UtcNow;
        
        await _referencelistRepository.UpdateAsync(item);
        
        var response = _mapper.Map<ReferencelistResponseDto>(item);
        return BaseResponse<ReferencelistResponseDto>.Ok(response, "Reference list item updated successfully.");
    }

    public async Task<BaseResponse<bool>> DeleteAsync(int id)
    {
        var item = await _referencelistRepository.GetByIdAsync(id, true, true);
        if (item == null)
            return BaseResponse<bool>.Fail($"Reference list item with ID {id} not found.");
        
        await _referencelistRepository.SoftDeleteAsync(item);
        return BaseResponse<bool>.Ok(true, "Reference list item soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> RestoreAsync(int id)
    {
        var item = await _referencelistRepository.GetByIdAsync(id, true, true);
        if (item == null)
            return BaseResponse<bool>.Fail($"Reference list item with ID {id} not found.");
        
        await _referencelistRepository.RestoreAsync(item);
        return BaseResponse<bool>.Ok(true, "Reference list item restored successfully.");
    }

    public async Task<BaseResponse<bool>> BulkDeleteAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var item = await _referencelistRepository.GetByIdAsync(id, true, true);
            if (item != null)
                await _referencelistRepository.SoftDeleteAsync(item);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} reference list items soft deleted successfully.");
    }

    public async Task<BaseResponse<bool>> BulkRestoreAsync(List<int> ids)
    {
        foreach (var id in ids)
        {
            var item = await _referencelistRepository.GetByIdAsync(id, true, true);
            if (item != null)
                await _referencelistRepository.RestoreAsync(item);
        }
        return BaseResponse<bool>.Ok(true, $"{ids.Count} reference list items restored successfully.");
    }

    public async Task<BaseResponse<IEnumerable<ReferencelistResponseDto>>> GetByReferenceIdAsync(int referenceId, bool includeDeleted = false)
    {
        var items = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == referenceId, includeDeleted);
        
        var resultItems = new List<Referencelist>();
        foreach (var item in items)
        {
            if (item.RefReferenceId.HasValue)
                item.ParentReference = await _referenceRepository.GetByIdAsync(item.RefReferenceId.Value);
            
            var children = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == item.Id, false);
            item.Children = children.ToList();
            
            resultItems.Add(item);
        }
        
        var dtos = _mapper.Map<IEnumerable<ReferencelistResponseDto>>(resultItems);
        return BaseResponse<IEnumerable<ReferencelistResponseDto>>.Ok(dtos);
    }

    public async Task<BaseResponse<List<ReferencelistResponseDto>>> GetByApplicationRefListNameAsync(string? name = null)
    {
        var query = await _referencelistRepository.FindAsync(rl => rl.IsActive && !rl.IsDeleted);
        
        if (!string.IsNullOrEmpty(name))
        {
            query = query.Where(rl => rl.Name.Contains(name));
        }
        
        var resultItems = new List<Referencelist>();
        foreach (var item in query)
        {
            if (item.RefReferenceId.HasValue)
                item.ParentReference = await _referenceRepository.GetByIdAsync(item.RefReferenceId.Value);
            
            var children = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == item.Id, false);
            item.Children = children.ToList();
            
            resultItems.Add(item);
        }
        
        var dtos = _mapper.Map<List<ReferencelistResponseDto>>(resultItems);
        return BaseResponse<List<ReferencelistResponseDto>>.Ok(dtos);
    }

    public async Task<BaseResponse<List<ReferencelistResponseDto>>> GetReferenceListByReferenceNameAsync(string referenceName)
    {
        var reference = await _referenceRepository.GetByNameAsync(referenceName);
        if (reference == null)
            return BaseResponse<List<ReferencelistResponseDto>>.Fail($"Reference '{referenceName}' not found.");
        
        var items = await _referencelistRepository.GetByReferenceIdAsync(reference.Id, false);
        
        // Create a list to hold results with loaded data
        var resultItems = new List<Referencelist>();
        foreach (var item in items)
        {
            // Load parent reference
            if (item.RefReferenceId.HasValue)
                item.ParentReference = await _referenceRepository.GetByIdAsync(item.RefReferenceId.Value);
            
            // Load children
            var children = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == item.Id, false);
            item.Children = children.ToList();
            
            resultItems.Add(item);
        }
        
        // Map the fully loaded items
        var dtos = _mapper.Map<List<ReferencelistResponseDto>>(resultItems);
        return BaseResponse<List<ReferencelistResponseDto>>.Ok(dtos);
    }

    public async Task<BaseResponse<ReferencelistResponseDto>> GetReferenceListByNameAsync(string name)
    {
        var referenceLists = await _referencelistRepository.FindAsync(rl => rl.Name == name && rl.IsActive && !rl.IsDeleted);
        var referenceList = referenceLists.FirstOrDefault();
        
        if (referenceList == null)
            return BaseResponse<ReferencelistResponseDto>.Fail($"Reference list item with name '{name}' not found.");
        
        if (referenceList.RefReferenceId.HasValue)
            referenceList.ParentReference = await _referenceRepository.GetByIdAsync(referenceList.RefReferenceId.Value);
        
        var children = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == referenceList.Id, false);
        referenceList.Children = children.ToList();
        
        var response = _mapper.Map<ReferencelistResponseDto>(referenceList);
        return BaseResponse<ReferencelistResponseDto>.Ok(response);
    }

    public async Task<BaseResponse<List<ReferencelistResponseDto>>> GetReferenceListByDescriptionAsync(string description, bool exactMatch = false)
    {
        var query = await _referencelistRepository.FindAsync(rl => rl.IsActive && !rl.IsDeleted);
        
        if (exactMatch)
        {
            query = query.Where(rl => rl.Description == description);
        }
        else
        {
            query = query.Where(rl => rl.Description != null && rl.Description.Contains(description));
        }
        
        var resultItems = new List<Referencelist>();
        foreach (var item in query)
        {
            if (item.RefReferenceId.HasValue)
                item.ParentReference = await _referenceRepository.GetByIdAsync(item.RefReferenceId.Value);
            
            var children = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == item.Id, false);
            item.Children = children.ToList();
            
            resultItems.Add(item);
        }
        
        var dtos = _mapper.Map<List<ReferencelistResponseDto>>(resultItems);
        return BaseResponse<List<ReferencelistResponseDto>>.Ok(dtos);
    }

    public async Task<BaseResponse<List<ReferencelistResponseDto>>> GetReferenceListByLikeAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return BaseResponse<List<ReferencelistResponseDto>>.Ok(new List<ReferencelistResponseDto>());
        
        var referenceLists = await _referencelistRepository.FindAsync(rl => 
            (rl.Name.Contains(searchTerm) || 
             (rl.Description != null && rl.Description.Contains(searchTerm))) &&
            rl.IsActive && !rl.IsDeleted);
        
        var resultItems = new List<Referencelist>();
        foreach (var item in referenceLists)
        {
            if (item.RefReferenceId.HasValue)
                item.ParentReference = await _referenceRepository.GetByIdAsync(item.RefReferenceId.Value);
            
            var children = await _referencelistRepository.FindAsync(rl => rl.RefReferenceId == item.Id, false);
            item.Children = children.ToList();
            
            resultItems.Add(item);
        }
        
        var dtos = _mapper.Map<List<ReferencelistResponseDto>>(resultItems);
        return BaseResponse<List<ReferencelistResponseDto>>.Ok(dtos);
    }
}