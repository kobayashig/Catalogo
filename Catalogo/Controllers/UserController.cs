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
    private readonly UserHandler _userHandler;

    public UserController(UserHandler userHandler)
    {
        _userHandler = userHandler;
    }

    [HttpPost("register")]
    public async Task<IResult> Register([FromBody] UserRegisterRequest request)
    {
        var result = await _userHandler.Register(request);

        if (result.IsSuccess())
            return Results.Ok(result.GetSuccessResult());

        switch (result.GetError().ErrorType)
        {
            case ErrorType.BadRequest:
                return Results.BadRequest(result.GetError());
            case ErrorType.Conflict:
                return Results.Conflict(result.GetError());
            default:
                return Results.InternalServerError(result.GetError());
        }
    }
    
    [HttpPost("login")]
    public async Task<IResult> Login([FromBody] UserLoginRequest request)
    {
        var token = await _userHandler.Login(request);
        if (!token.IsSuccess()) return Results.NotFound();
        
        return Results.Ok(token.GetSuccessResult());
    }

    [HttpPost("refresh-token")]
    public async Task<IResult> RefreshToken([FromBody] UserLoginRefreshRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return Results.BadRequest();
        
        var refreshToken = await _userHandler.Refresh(request);
        return Results.Ok(refreshToken);
    }
}