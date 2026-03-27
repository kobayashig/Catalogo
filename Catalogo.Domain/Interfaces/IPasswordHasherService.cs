using Catalogo.Domain.Entities;

namespace Catalogo.Application.Interface;

public interface IPasswordHasherService
{
    string HashPassword(Users user, string password);
    bool VerifyPassword(Users user, string hashedPassword, string providedPassword);
}