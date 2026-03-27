using Catalogo.Application.Interface;
using Catalogo.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Catalogo.Infraestructure.Security;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<Users> _hasher = new();

    public string HashPassword(Users user, string password)
        => _hasher.HashPassword(user, password);

    public bool VerifyPassword(Users user, string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(user, hashedPassword, providedPassword);

        return result is PasswordVerificationResult.Success
            or PasswordVerificationResult.SuccessRehashNeeded;
    }
}