using Catalogo.Application.Dtos.User;
using Catalogo.Application.Extensions;
using Catalogo.Domain.Errors;
using Catalogo.Domain.Interfaces;
using OneOf;

namespace Catalogo.Application.Handlers.User;

public class UserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenManager _tokenManager;
    
    public UserHandler(IUserRepository userRepository, ITokenManager tokenManager) 
    {
        _userRepository = userRepository;
        _tokenManager = tokenManager;
    }

    public async Task<OneOf<UserRegisterResponse, ErrorBase>> Register(UserRegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return new UserBadRequest();
        
        var user = await _userRepository.GetUserByUsernameAsync(request.Username);
        
        if (user is not null)
            return new UserConflict();

        await _userRepository.RegisterAsync(request.AsUsers());
        return new UserRegisterResponse(request.Username);
    }

    public async Task<OneOf<UserLoginResponse, ErrorBase>> Login(UserLoginRequest request)
    {
        var user = await _userRepository.GetUserByUsernameAsync(request.Usuario);
        if (user is null) return new UserNotFound();

        var token = _tokenManager.GenerateToken(user);
        var refreshToken = _tokenManager.GenerateToken(user);
        
        return new UserLoginResponse(token, refreshToken);
    }

    public async Task<OneOf<UserLoginRefreshResponse, ErrorBase>> Refresh(UserLoginRefreshRequest request)
    {
        var isValidTokenResult = await _tokenManager.ValidateToken(request.RefreshToken);

        if (!isValidTokenResult.isValid)
            return new UserUnauthorized();

        var username = isValidTokenResult.user;
        if (username is null)
            return new UserNotFound();
        
        var user = await _userRepository.GetUserByUsernameAsync(username);
        
        var token = _tokenManager.GenerateToken(user);
        var refresh = _tokenManager.GenerateRefreshToken(user);
        return new UserLoginRefreshResponse(token, refresh);
    }
}