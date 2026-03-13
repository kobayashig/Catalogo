using Catalogo.Domain.Entities;

namespace Catalogo.Domain.Interfaces;

public interface IUserRepository
{
    Task RegisterAsync(Users user);
    Task<Users> GetUserByUsernameAsync(string username);
    Task ChangeRoleAsync(Users user);
}