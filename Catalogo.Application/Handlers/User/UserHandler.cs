using Catalogo.Application.Dtos.User;
using Catalogo.Application.Extensions;
using Catalogo.Domain.Enums;
using Catalogo.Domain.Errors;
using Catalogo.Domain.Interfaces;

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

    public async Task<Result<UserRegisterResponse>> RegisterAsync(UserRegisterRequest request)
    {
        if (!request.Role.Equals(nameof(Roles.Admin), StringComparison.InvariantCultureIgnoreCase)
            && !request.Role.Equals(nameof(Roles.User), StringComparison.InvariantCultureIgnoreCase))
            return new Error(ErrorType.BadRequest, nameof(ErrorType.BadRequest), $"Perfil '{request.Role}' Inválido.");
        
        var user = await _userRepository.GetUserByUsernameAsync(request.Username);
        
        if (user is not null)
            return Errors.UserConflict;

        await _userRepository.RegisterAsync(request.AsUsers());
        
        return new UserRegisterResponse(request.Username);
    }

    public async Task<Result<UserLoginResponse>> LoginAsync(UserLoginRequest request)
    {
        var user = await _userRepository.GetUserByUsernameAsync(request.Username);
        if (user is null) return Errors.UserNotFound;

        var token = _tokenManager.GenerateToken(user);
        var refreshToken = _tokenManager.GenerateToken(user);
        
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

    public async Task<Result<bool>> ChangeRoleAsync(UserChangeRoleRequest request)
    {
        var existingUser = await _userRepository.GetUserByUsernameAsync(request.Username);
                
        if (existingUser is null)
            return Errors.UserNotFound;

        if (existingUser.Role == request.Role)
            return Errors.UserConflict;

        existingUser.Role = request.Role;

        await _userRepository.ChangeRoleAsync(existingUser);

        return true;
    }
}