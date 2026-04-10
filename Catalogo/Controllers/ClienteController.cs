using Catalogo.Application.Dtos.Cliente;
using Catalogo.Application.Interface;
using Catalogo.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catalogo.Controllers;

[ApiController]
[Route("[controller]")]
public class ClienteController : ControllerBase
{
    private readonly IClienteService _handler;
    
    public ClienteController(IClienteService handler)
    {
        _handler = handler;
    }
    
    [Authorize]
    [HttpGet("/cliente/{id}", Name = "GetById")]
    public async Task<IActionResult> GetByIdAsync([FromRoute] Guid id)
    {
        var result = await _handler.GetByIdAsync(id);

        if (!result.IsSuccess || result is { IsSuccess: true, Value: null })
            return NotFound();
        
        return Ok(result.Value);
    }
    
    [Authorize]
    [HttpGet("/cliente")]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _handler.GetAllAsync();
        return Ok(result);
    }

    [Authorize]
    [HttpPost("/cliente")]
    public async Task<IActionResult> PostAsync([FromBody] ClientePostRequest request)
    {
        var result = await _handler.PostAsync(request);
        return CreatedAtRoute("GetById", new { id = result.Id }, result);
    }

    [Authorize]
    [HttpPut("/cliente/{id}")]
    public async Task<IActionResult> PutAsync([FromRoute] Guid id, [FromBody] ClientePutRequest request)
    {
        var result = await _handler.PutAsync(id, request);

        if (!result.IsSuccess)
            NotFound();
        
        return NoContent();
    }
}