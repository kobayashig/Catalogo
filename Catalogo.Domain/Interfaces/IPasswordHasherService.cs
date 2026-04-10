using Catalogo.Domain.Entities;

namespace Catalogo.Domain.Interfaces;

public interface IPasswordHasherService
{
    string HashPassword(Users user, string password);
    bool VerifyPassword(Users user, string hashedPassword, string providedPassword);
}