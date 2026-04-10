using Catalogo.Application.Dtos.User;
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
    
    [Authorize]
    [HttpGet("get-user")]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _handler.GetAllAsync();
        return Ok(result);
    }

    [Authorize]
    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsync([FromBody] UserRegisterRequest request)
    {
        var result = await _handler.RegisterAsync(request);

        if (!result.IsSuccess)
            return result?.Erro?.Code switch
            {
                ErrorType.BadRequest => BadRequest(result.Erro),
                ErrorType.Conflict => Conflict(result.Erro),
                _ => StatusCode(StatusCodes.Status500InternalServerError, result?.Erro)
            };
        
        return Ok(result.Value);
    }
}
