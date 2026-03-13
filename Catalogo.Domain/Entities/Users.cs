using Catalogo.Domain.Abstract;
using Catalogo.Domain.Enums;

namespace Catalogo.Domain.Entities;

public class Users : BaseEntity
{
    public string Username { get; set; }
    public string Password { get; set; }
    public Roles Role { get; set; }
}