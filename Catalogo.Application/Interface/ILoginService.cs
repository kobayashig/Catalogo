using Catalogo.Application.Dtos.User;
using Catalogo.Domain.Errors;

namespace Catalogo.Application.Interface;

public interface ILoginService
{
    Task<Result<UserLoginResponse>> LoginAsync(UserLoginRequest request);
    Task<Result<UserLoginRefreshResponse>> RefreshTokenAsync(UserLoginRefreshRequest request);
}