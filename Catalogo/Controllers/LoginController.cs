using Catalogo.Application.Dtos.User;
using Catalogo.Application.Interface;
using Catalogo.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Catalogo.Controllers;

[ApiController]
[Route("[controller]")]
public class LoginController : ControllerBase
{
    private readonly ILoginService _handler;

    public LoginController(ILoginService handler)
    {
        _handler = handler;
    }
    
    [HttpPost("refresh-token")]
    public async Task<IResult> RefreshToken([FromBody] UserLoginRefreshRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return Results.BadRequest();
        
        var result = await _handler.RefreshTokenAsync(request);
        return Results.Ok(result.Value);
    }
    
    
    
    [HttpPost("login")]
    public async Task<IResult> LoginAsync([FromBody] UserLoginRequest request)
    {
        var result = await _handler.LoginAsync(request);

        if (!result.IsSuccess)
            return result?.Erro?.Code switch
            {
                ErrorType.Unauthorized => Results.Problem(
                    "Credenciais inválidas",
                    "Usuário ou senha inválidos",
                    StatusCodes.Status401Unauthorized),
                _ => Results.InternalServerError(result?.Erro)
            };
        
        return Results.Ok(result.Value);
    }
}
