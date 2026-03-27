using Catalogo.Application.Dtos.User;
using Catalogo.Domain.Errors;

namespace Catalogo.Application.Interface;

public interface ILoginHandler
{
    Task<Result<UserRegisterResponse>> RegisterAsync(UserRegisterRequest request);
    Task<Result<UserLoginResponse>> LoginAsync(UserLoginRequest request);
    Task<Result<UserLoginRefreshResponse>> RefreshTokenAsync(UserLoginRefreshRequest request);
}