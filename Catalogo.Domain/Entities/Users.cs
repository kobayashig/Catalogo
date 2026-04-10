using Catalogo.Domain.Abstract;
using Catalogo.Domain.Enums;

namespace Catalogo.Domain.Entities;

public class Users : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public Roles Role { get; set; }
}