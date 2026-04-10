using Catalogo.Application.Dtos.User;
using Catalogo.Domain.Errors;

namespace Catalogo.Application.Interface;

public interface IUserService
{
    Task<IEnumerable<UserGetResponse>> GetAllAsync();
    Task<Result<UserGetResponse>> GetByIdAsync(Guid id);
    Task<Result<bool>> ChangeRoleAsync(UserChangeRoleRequest request);
    Task<Result<UserRegisterResponse>> RegisterAsync(UserRegisterRequest request);
}