using Catalogo.Application.Dtos.Cliente;
using Catalogo.Application.Extensions;
using Catalogo.Domain.Errors;
using Catalogo.Domain.Interfaces;
using OneOf;

namespace Catalogo.Application.Handlers.Cliente;

public class ClienteHandler
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<ClientePostResponse> AddServices(ClientePostRequest request)
    {
        var cliente = request.AsCliente();

        await _clienteRepository.PostAsync(cliente);

        return new(
            cliente.Id,
            cliente.Nome);
    }

    public async Task<OneOf<ClienteGetResponse, ErrorBase>> GetById(Guid id)
    {
        var cliente = await _clienteRepository.GetByIdAsync(id);

        if (cliente is null) return new ClienteNotFound();

        return cliente.AsGetResponseDto();
    }

    public async Task<IEnumerable<ClienteGetResponse>> GetAll()
    {
        var clientes = await _clienteRepository.GetAllAsync();

        return clientes.AsIEnumerableGetResponseDto();
    }
}