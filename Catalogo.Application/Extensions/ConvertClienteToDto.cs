using Catalogo.Application.Dtos.Cliente;
using Catalogo.Domain.Entities;

namespace Catalogo.Application.Extensions;

public static class ConvertClienteToDto
{
    public static ClienteGetResponse AsGetResponseDto(this Cliente cliente) => 
        new (cliente.Id, cliente.Nome, cliente.DtCriacao, cliente.DtAtualizacao,  cliente.DtNascimento, cliente.IsAtivo);

    public static IEnumerable<ClienteGetResponse> AsIEnumerableGetResponseDto(this IEnumerable<Cliente> clientes) =>
        clientes
            .Select(c => 
                new ClienteGetResponse(
                    c.Id, 
                    c.Nome, 
                    c.DtCriacao, 
                    c.DtAtualizacao, 
                    c.DtNascimento, 
                    c.IsAtivo))
            .ToList();
    

}