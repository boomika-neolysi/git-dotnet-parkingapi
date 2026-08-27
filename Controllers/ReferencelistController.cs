using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Referencelist;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class ReferencelistController : ControllerBase
{
    private readonly IReferencelistService _referencelistService;

    public ReferencelistController(IReferencelistService referencelistService)
    {
        _referencelistService = referencelistService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(BaseResponse<PaginatedResult<ReferencelistResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
    {
        var result = await _referencelistService.GetAllAsync(parameters);
        return Ok(result);
    }

    [HttpGet("by-reference/{referenceId}")]
    [ProducesResponseType(typeof(BaseResponse<IEnumerable<ReferencelistResponseDto>>), 200)]
    public async Task<IActionResult> GetByReferenceId(int referenceId, [FromQuery] bool includeDeleted = false)
    {
        var result = await _referencelistService.GetByReferenceIdAsync(referenceId, includeDeleted);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BaseResponse<ReferencelistResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _referencelistService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BaseResponse<ReferencelistResponseDto>), 201)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    public async Task<IActionResult> Create([FromBody] ReferencelistCreateDto createDto)
    {
        var result = await _referencelistService.CreateAsync(createDto);
        if (!result.Success)
            return BadRequest(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(BaseResponse<ReferencelistResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Update(int id, [FromBody] ReferencelistUpdateDto updateDto)
    {
        if (id != updateDto.Id)
            return BadRequest(BaseResponse<object>.Fail("ID mismatch"));
        
        var result = await _referencelistService.UpdateAsync(updateDto);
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
        var result = await _referencelistService.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost("{id}/restore")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _referencelistService.RestoreAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost("bulk-delete")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkDelete([FromBody] List<int> ids)
    {
        var result = await _referencelistService.BulkDeleteAsync(ids);
        return Ok(result);
    }

    [HttpPost("bulk-restore")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkRestore([FromBody] List<int> ids)
    {
        var result = await _referencelistService.BulkRestoreAsync(ids);
        return Ok(result);
    }

    [HttpGet("ApplictaionRefListName")]
    [ProducesResponseType(typeof(BaseResponse<List<ReferencelistResponseDto>>), 200)]
    public async Task<IActionResult> GetByApplicationRefListName([FromQuery] string? name = null)
    {
        var result = await _referencelistService.GetByApplicationRefListNameAsync(name);
        return Ok(result);
    }

    [HttpGet("GetReferenceListByRefernceName/{referenceName}")]
    [ProducesResponseType(typeof(BaseResponse<List<ReferencelistResponseDto>>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetReferenceListByReferenceName(string referenceName)
    {
        var result = await _referencelistService.GetReferenceListByReferenceNameAsync(referenceName);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpGet("GetReferenceListByName/{name}")]
    [ProducesResponseType(typeof(BaseResponse<ReferencelistResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetReferenceListByName(string name)
    {
        var result = await _referencelistService.GetReferenceListByNameAsync(name);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpGet("GetReferenceListByDescription/{description}")]
    [ProducesResponseType(typeof(BaseResponse<List<ReferencelistResponseDto>>), 200)]
    public async Task<IActionResult> GetReferenceListByDescription(string description, [FromQuery] bool exactMatch = false)
    {
        var result = await _referencelistService.GetReferenceListByDescriptionAsync(description, exactMatch);
        return Ok(result);
    }

    [HttpGet("GetReferenceListByLike")]
    [ProducesResponseType(typeof(BaseResponse<List<ReferencelistResponseDto>>), 200)]
    public async Task<IActionResult> GetReferenceListByLike([FromQuery] string searchTerm)
    {
        var result = await _referencelistService.GetReferenceListByLikeAsync(searchTerm);
        return Ok(result);
    }
}