using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Reference;
using ParkingAPI.Interfaces;
using ParkingAPI.DTOs.Referencelist;

namespace ParkingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class ReferenceController : ControllerBase
{
    private readonly IReferenceService _referenceService;

    public ReferenceController(IReferenceService referenceService)
    {
        _referenceService = referenceService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(BaseResponse<PaginatedResult<ReferenceResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
    {
        var result = await _referenceService.GetAllAsync(parameters);
        return Ok(result);
    }

    [HttpGet("active")]
    [ProducesResponseType(typeof(BaseResponse<IEnumerable<ReferenceResponseDto>>), 200)] 
    public async Task<IActionResult> GetActive()
    {
        var result = await _referenceService.GetActiveReferencesAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BaseResponse<ReferenceResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _referenceService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BaseResponse<ReferenceResponseDto>), 201)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    public async Task<IActionResult> Create([FromBody] ReferenceCreateDto createDto)
    {
        var result = await _referenceService.CreateAsync(createDto);
        if (!result.Success)
            return BadRequest(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(BaseResponse<ReferenceResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Update(int id, [FromBody] ReferenceUpdateDto updateDto)
    {
        if (id != updateDto.Id)
            return BadRequest(BaseResponse<object>.Fail("ID mismatch"));
        
        var result = await _referenceService.UpdateAsync(updateDto);
        if (!result.Success && result.Message.Contains("not found"))
            return NotFound(result);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _referenceService.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost("{id}/restore")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _referenceService.RestoreAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost("bulk-delete")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkDelete([FromBody] List<int> ids)
    {
        var result = await _referenceService.BulkDeleteAsync(ids);
        return Ok(result);
    }

    [HttpPost("bulk-restore")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkRestore([FromBody] List<int> ids)
    {
        var result = await _referenceService.BulkRestoreAsync(ids);
        return Ok(result);
    }

    [HttpGet("GetByReferenceName/{name}")]
    [ProducesResponseType(typeof(BaseResponse<ReferenceResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetByReferenceName(string name)
    {
        var result = await _referenceService.GetByNameAsync(name);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpGet("GetFullCategoryHierarchy")]
    [ProducesResponseType(typeof(BaseResponse<List<ReferenceHierarchyDto>>), 200)]
    public async Task<IActionResult> GetFullCategoryHierarchy()
    {
        var result = await _referenceService.GetFullCategoryHierarchyAsync();
        return Ok(result);
    }

    [HttpGet("GetSubcategories/{parentName}")]
    [ProducesResponseType(typeof(BaseResponse<List<ReferencelistListDto>>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetSubcategories(string parentName)
    {
        var result = await _referenceService.GetSubcategoriesAsync(parentName);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpGet("SearchCategories")]
    [ProducesResponseType(typeof(BaseResponse<List<ReferenceSearchResultDto>>), 200)]
    public async Task<IActionResult> SearchCategories([FromQuery] string searchTerm, [FromQuery] bool includeDeleted = false)
    {
        var result = await _referenceService.SearchCategoriesAsync(searchTerm, includeDeleted);
        return Ok(result);
    }    
}