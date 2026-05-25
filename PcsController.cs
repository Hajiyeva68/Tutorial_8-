using Microsoft.AspNetCore.Mvc;
using Tutorial7Solution.Dtos;
using Tutorial7Solution.Services;

namespace Tutorial7Solution.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PcResponseDto>>> GetAll()
    {
        return Ok(await _pcService.GetAllAsync());
    }

    [HttpGet("{id:int}/components")]
    public async Task<ActionResult<PcComponentsResponseDto>> GetComponents(int id)
    {
        var result = await _pcService.GetComponentsAsync(id);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<PcResponseDto>> Create(PcRequestDto request)
    {
        var result = await _pcService.CreateAsync(request);
        return Created($"/api/pcs/{result.Id}", result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PcResponseDto>> Update(int id, PcRequestDto request)
    {
        var result = await _pcService.UpdateAsync(id, request);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
