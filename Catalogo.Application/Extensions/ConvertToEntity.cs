using Catalogo.Application.Dtos.Cliente;
using Catalogo.Application.Dtos.User;
using Catalogo.Domain.Entities;
using Catalogo.Domain.Enums;

namespace Catalogo.Application.Extensions;

public static class ConvertToEntity
{
    public static Cliente AsCliente(this ClientePostRequest cliente) => new()
    {
        Nome = cliente.Nome,
        DtNascimento = cliente.DtNascimento,
    };

    public static Users AsUsers(this UserRegisterRequest user) => new()
    {
        Username = user.Username,
        Password = user.Password.ConvertToSha256(),
        Role = user.Role.Equals(nameof(Roles.Admin),
            StringComparison.InvariantCultureIgnoreCase)? Roles.Admin : Roles.User,
    };
}