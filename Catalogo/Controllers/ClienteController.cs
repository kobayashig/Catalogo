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
    
    [Authorize(Roles = nameof(Roles.Admin))]
    [Authorize(Roles = nameof(Roles.User))]
    [HttpGet("/cliente/{id}", Name = "GetById")]
    public async Task<IResult> GetByIdAsync([FromRoute] Guid id)
    {
        var result = await _handler.GetByIdAsync(id);

        if (!result.IsSuccess)
            return Results.NotFound(result.Erro);
        
        return Results.Ok(result.Value);
    }
    
    [Authorize(Roles = nameof(Roles.Admin))]
    [Authorize(Roles = nameof(Roles.User))]
    [HttpGet("/cliente")]
    public async Task<IResult> GetAllAsync()
    {
        var result = await _handler.GetAllAsync();
        return Results.Ok(result);
    }

    [Authorize(Roles = nameof(Roles.Admin))]
    [HttpPost("/cliente")]
    public async Task<IResult> PostAsync([FromBody] ClientePostRequest request)
    {
        var result = await _handler.PostAsync(request);
        return Results.CreatedAtRoute("GetById", new { id = result.Id }, result);
    }

    [Authorize(Roles = nameof(Roles.Admin))]
    [HttpPut("/cliente/{id}")]
    public async Task<IResult> PutAsync([FromRoute] Guid id, [FromBody] ClientePutRequest request)
    {
        await _handler.PutAsync(id, request);
        return Results.NoContent();
    }
}