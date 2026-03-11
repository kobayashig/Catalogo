using Catalogo.Application.Dtos.Cliente;
using Catalogo.Application.Dtos.User;
using Catalogo.Domain.Entities;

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
        Password = user.Password,
    };
}