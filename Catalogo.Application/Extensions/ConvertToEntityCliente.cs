using Catalogo.Application.Dtos.Cliente;
using Catalogo.Domain.Entities;

namespace Catalogo.Application.Extensions;

public static class ConvertDtoToEntityCliente
{
    public static Cliente AsCliente(this ClientePostRequest cliente) => new()
    {
        Nome = cliente.Nome,
        DtNascimento = cliente.DtNascimento,
    };

    public static Cliente AsCliente(this ClientePutRequest cliente) => new()
    {
        Nome = cliente.Nome,
        DtNascimento = cliente.DtNascimento
    };
}