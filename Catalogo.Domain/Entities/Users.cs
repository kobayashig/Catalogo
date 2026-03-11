using Catalogo.Domain.Abstract;

namespace Catalogo.Domain.Entities;

public class Users : BaseEntity
{
    public string Username { get; set; }
    public string Password { get; set; }
}