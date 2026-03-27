using Catalogo.Application.Dtos.User;
using Catalogo.Application.Handlers.User;
using Catalogo.Application.Interface;
using Catalogo.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catalogo.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _handler;

    public UserController(IUserService handler)
    {
        _handler = handler;
    }

    [Authorize(Roles = nameof(Roles.Admin))]
    [Authorize(Roles = nameof(Roles.User))]
    [HttpGet("get-user")]
    public async Task<IResult> GetAllAsync()
    {
        var result = await _handler.GetAllAsync();
        return Results.Ok(result);
    }

    [Authorize(Roles = nameof(Roles.Admin))]
    [HttpPost("register")]
    public async Task<IResult> RegisterAsync([FromBody] UserRegisterRequest request)
    {
        var result = await _handler.RegisterAsync(request);

        if (!result.IsSuccess)
            return result?.Erro?.Code switch
            {
                ErrorType.BadRequest => Results.BadRequest(result.Erro),
                ErrorType.Conflict => Results.Conflict(result.Erro),
                _ => Results.InternalServerError(result?.Erro)
            };
        
        return Results.Ok(result.Value);
    }
}
