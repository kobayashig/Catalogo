using Catalogo.Domain.Entities;

namespace Catalogo.Domain.Interfaces;

public interface ITokenManager
{
    string GenerateToken(Users user);
    string GenerateRefreshToken(Users user);
    Task<(bool isValid, string? user)> ValidateToken(string token);
}