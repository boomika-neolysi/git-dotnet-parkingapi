using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.Org;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrgController : ControllerBase
{
    private readonly IOrgService _orgService;

    public OrgController(IOrgService orgService)
    {
        _orgService = orgService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(BaseResponse<PaginatedResult<OrgResponseDto>>), 200)] 
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
    {
        var result = await _orgService.GetAllAsync(parameters);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BaseResponse<OrgResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _orgService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpGet("{id}/logo")]
    [ProducesResponseType(typeof(BaseResponse<OrgLogoResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetLogo(int id)
    {
        var result = await _orgService.GetLogoAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BaseResponse<OrgResponseDto>), 201)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    public async Task<IActionResult> Create([FromBody] OrgCreateDto createDto)
    {
        var result = await _orgService.CreateAsync(createDto);
        if (!result.Success)
            return BadRequest(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(BaseResponse<OrgResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Update(int id, [FromForm] OrgUpdateDto updateDto)
    {
        if (id != updateDto.Id)
            return BadRequest(BaseResponse<object>.Fail("ID mismatch"));
        
        var result = await _orgService.UpdateAsync(updateDto);
        if (!result.Success && result.Message.Contains("not found"))
            return NotFound(result);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPost("{id}/logo")]
    [ProducesResponseType(typeof(BaseResponse<OrgLogoResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> UploadLogo(int id, IFormFile file)
    {
        var result = await _orgService.UploadLogoAsync(id, file);
        if (!result.Success && result.Message.Contains("not found"))
            return NotFound(result);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("{id}/logo")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> DeleteLogo(int id)
    {
        var result = await _orgService.DeleteLogoAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _orgService.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost("{id}/restore")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _orgService.RestoreAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost("bulk-delete")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkDelete([FromBody] List<int> ids)
    {
        var result = await _orgService.BulkDeleteAsync(ids);
        return Ok(result);
    }

    [HttpPost("bulk-restore")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkRestore([FromBody] List<int> ids)
    {
        var result = await _orgService.BulkRestoreAsync(ids);
        return Ok(result);
    }
}