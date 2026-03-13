using Catalogo.Application.Dtos.Cliente;
using Catalogo.Application.Handlers.Cliente;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catalogo.Controllers;

[ApiController]
[Route("[controller]")]
public class ClienteController : ControllerBase
{
    private readonly ClienteHandler _handler;
    
    public ClienteController(ClienteHandler handler)
    {
        _handler = handler;
    }
    
    [HttpGet("/cliente/{id}", Name = "GetById")]
    public async Task<IResult> GetByIdAsync([FromRoute] Guid id)
    {
        var result = _handler.GetByIdAsync(id).Result;

        if (!result.IsSuccess)
            return Results.NotFound(result.Erro);
        
        return Results.Ok(result.Value);
    }
    
    [HttpGet("/cliente")]
    public async Task<IResult> GetAllAsync()
    {
        var result = await _handler.GetAllAsync();
        return Results.Ok(result);
    }

    [HttpPost("/cliente")]
    public async Task<IResult> PostAsync([FromBody] ClientePostRequest request)
    {
        var result = await _handler.PostAsync(request);
        return Results.CreatedAtRoute("GetById", new { id = result.Id }, result);
    }
}