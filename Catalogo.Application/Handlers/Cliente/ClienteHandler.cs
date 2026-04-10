using Catalogo.Application.Dtos.Cliente;
using Catalogo.Application.Extensions;
using Catalogo.Application.Interface;
using Catalogo.Domain.Errors;
using Catalogo.Domain.Interfaces;

namespace Catalogo.Application.Handlers.Cliente;

public class ClienteHandler : IClienteService
{
    private readonly IClienteServices _clienteServices;

    public ClienteHandler(IClienteServices clienteServices)
    {
        _clienteServices = clienteServices;
    }

    public async Task<Result<ClienteGetResponse>> GetByIdAsync(Guid id)
    {
        var result = await _clienteServices.GetByIdAsync(id);
        
        if (!result.IsSuccess || (result is { IsSuccess: true , Value: null }))
            return Errors.ClienteNotFound;
        
        return result.Value!.AsGetResponseDto();
    }

    public async Task<IEnumerable<ClienteGetResponse>> GetAllAsync()
    {
        var clientes = await _clienteServices.GetAllAsync();

        return clientes!.AsIEnumerableGetResponseDto();
    }
    
    public async Task<ClientePostResponse> PostAsync(ClientePostRequest request)
    {
        var cliente = request.AsCliente();

        await _clienteServices.CreateAsync(cliente);
        
        return new(
            cliente.Id,
            cliente.Nome);
    }

    public async Task<Result> PutAsync(Guid id, ClientePutRequest request)
    {
        var cliente = request.AsCliente();
        cliente.SetId(id);

        var result = await _clienteServices.UpdateAsync(cliente);

        return result;
    }
}