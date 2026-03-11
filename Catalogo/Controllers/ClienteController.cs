using Catalogo.Application.Dtos.Cliente;
using Catalogo.Application.Extensions;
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
    
    [HttpGet("/cliente/{id}")]
    public async Task<IResult> GetByIdAsync([FromRoute] Guid id)
    {
        var cliente = _handler.GetById(id).Result;
        return cliente.Match(
            c => Results.Ok(c),
            Results.NotFound);
    }
    
    [HttpGet("/cliente")]
    public async Task<IResult> GetAllAsync()
    {
        var clientes = await _handler.GetAll();
        return Results.Ok(clientes);
    }

    [HttpPost("/cliente")]
    public async Task<IResult> PostAsync([FromBody] ClientePostRequest request)
    {
        var result = await _handler.AddServices(request);
        return Results.CreatedAtRoute();
    }
}