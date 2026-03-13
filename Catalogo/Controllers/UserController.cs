using Catalogo.Application.Dtos.User;
using Catalogo.Application.Extensions;
using Catalogo.Application.Handlers.User;
using Catalogo.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catalogo.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly UserHandler _handler;

    public UserController(UserHandler handler)
    {
        _handler = handler;
    }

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
    
    [HttpPost("login")]
    public async Task<IResult> LoginAsync([FromBody] UserLoginRequest request)
    {
        var result = await _handler.LoginAsync(request);

        if (!result.IsSuccess)
            return Results.NotFound(result.Erro);
        
        return Results.Ok(result.Value);
    }
    
    [HttpPatch("change-role")]
    public async Task<IResult> ChangeRole([FromBody] UserChangeRoleRequest request)
    {
        var result = await _handler.ChangeRoleAsync(request);
    
        if (!result.IsSuccess)
            return result?.Erro?.Code switch
            {
                ErrorType.BadRequest => Results.BadRequest(result.Erro),
                ErrorType.Conflict => Results.Conflict(result.Erro),
                ErrorType.NotFound => Results.NotFound(result.Erro),
                _ => Results.InternalServerError(result?.Erro)
            };
        
        return Results.NoContent();
    }

    [HttpPost("refresh-token")]
    public async Task<IResult> RefreshToken([FromBody] UserLoginRefreshRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return Results.BadRequest();
        
        var result = await _handler.RefreshTokenAsync(request);
        return Results.Ok(result.Value);
    }
}