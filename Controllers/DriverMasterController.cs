using Microsoft.AspNetCore.Mvc;
using ParkingAPI.DTOs.Common;
using ParkingAPI.DTOs.DriverMaster;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DriverMasterController : ControllerBase
{
    private readonly IDriverMasterService _service;

    public DriverMasterController(IDriverMasterService service)
    {
        _service = service;
    }


    [HttpGet]
    [ProducesResponseType(typeof(BaseResponse<PaginatedResult<DriverMasterResponseDto>>), 200)] 
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
    {
        var result = await _service.GetAllAsync(parameters);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BaseResponse<DriverMasterResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BaseResponse<DriverMasterResponseDto>), 201)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    public async Task<IActionResult> Create([FromBody] DriverMasterCreateDto createDto)
    {
        var result = await _service.CreateAsync(createDto);
        if (!result.Success)
            return BadRequest(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(BaseResponse<DriverMasterResponseDto>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 400)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Update(int id, [FromBody] DriverMasterUpdateDto updateDto)
    {
        if (id != updateDto.Id)
            return BadRequest(BaseResponse<object>.Fail("ID mismatch"));
        
        var result = await _service.UpdateAsync(updateDto);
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
        var result = await _service.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost("{id}/restore")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    [ProducesResponseType(typeof(BaseResponse<object>), 404)]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _service.RestoreAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    [HttpPost("bulk-delete")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkDelete([FromBody] List<int> ids)
    {
        var result = await _service.BulkDeleteAsync(ids);
        return Ok(result);
    }

    [HttpPost("bulk-restore")]
    [ProducesResponseType(typeof(BaseResponse<bool>), 200)]
    public async Task<IActionResult> BulkRestore([FromBody] List<int> ids)
    {
        var result = await _service.BulkRestoreAsync(ids);
        return Ok(result);
    }
}