using Catalogo.Application.Dtos.User;
using Catalogo.Application.Interface;
using Catalogo.Domain.Errors;
using Catalogo.Domain.Interfaces;

namespace Catalogo.Application.Handlers.User;

public class LoginHandler : ILoginService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenManager _tokenManager;
    private readonly IPasswordHasherService _passwordHasherService;
    
    public LoginHandler(IUserRepository userRepository, ITokenManager tokenManager, IPasswordHasherService passwordHasherService) 
    {
        _userRepository = userRepository;
        _tokenManager = tokenManager;
        _passwordHasherService = passwordHasherService;
    }
    
    public async Task<Result<UserLoginResponse>> LoginAsync(UserLoginRequest request)
    {
        var user = await _userRepository.GetUserByUsernameAsync(request.Username);
        if (user is null || !_passwordHasherService.VerifyPassword(user, user.Password, request.Password))
            return Errors.UserUnauthorized;
        
        var token = _tokenManager.GenerateToken(user);
        var refreshToken = _tokenManager.GenerateRefreshToken(user);
        
        return new UserLoginResponse(token, refreshToken);
    }

    public async Task<Result<UserLoginRefreshResponse>> RefreshTokenAsync(UserLoginRefreshRequest request)
    {
        var isValidTokenResult = await _tokenManager.ValidateToken(request.RefreshToken);

        if (!isValidTokenResult.isValid)
            return Errors.UserUnauthorized;

        var username = isValidTokenResult.user;
        if (username is null)
            return Errors.UserNotFound;
        
        var user = await _userRepository.GetUserByUsernameAsync(username);
        
        var token = _tokenManager.GenerateToken(user);
        var refresh = _tokenManager.GenerateRefreshToken(user);
        return new UserLoginRefreshResponse(token, refresh);
    }
}