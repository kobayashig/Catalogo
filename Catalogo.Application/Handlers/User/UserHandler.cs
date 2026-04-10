using Catalogo.Application.Dtos.User;
using Catalogo.Application.Extensions;
using Catalogo.Application.Interface;
using Catalogo.Domain.Enums;
using Catalogo.Domain.Errors;
using Catalogo.Domain.Interfaces;

namespace Catalogo.Application.Handlers.User;

public class UserHandler : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasherService _passwordHasherService;
    
    public UserHandler(IUserRepository userRepository, IPasswordHasherService passwordHasherService) 
    {
        _userRepository = userRepository;
        _passwordHasherService = passwordHasherService;
    }

    public async Task<Result<UserRegisterResponse>> RegisterAsync(UserRegisterRequest request)
    {
        if (!request.Role.Equals(nameof(Roles.Admin), StringComparison.InvariantCultureIgnoreCase)
            && !request.Role.Equals(nameof(Roles.User), StringComparison.InvariantCultureIgnoreCase))
            return new Error(ErrorType.BadRequest, nameof(ErrorType.BadRequest), $"Perfil '{request.Role}' Inválido.");
        
        var user = await _userRepository.GetUserByUsernameAsync(request.Username);
        
        if (user is not null)
            return Errors.UserConflict;
        
        var newUser = request.AsUsers();
        
        newUser.Password = _passwordHasherService.HashPassword(newUser, request.Password);

        await _userRepository.RegisterAsync(newUser);
        
        return new UserRegisterResponse(request.Username);
    }

    public async Task<IEnumerable<UserGetResponse>> GetAllAsync()
    {
        var result = await _userRepository.GetAllAsync();
        return result.AsIEnumerableGetResponseDto();
    }

    public Task<Result<UserGetResponse>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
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