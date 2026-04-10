using Catalogo.Domain.Entities;
using Catalogo.Domain.Errors;
using Catalogo.Domain.Interfaces;

namespace Catalogo.Domain.Services;

public class ClienteServices : IClienteServices
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteServices(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }
    
    public async Task<Result<Cliente>> GetByIdAsync(Guid id)
    {
        var cliente = await _clienteRepository.GetByIdAsync(id);

        if (cliente is null)
            throw new Exception();

        return cliente;
    }

    public async Task<IEnumerable<Cliente?>> GetAllAsync()
    {
        return await _clienteRepository.GetAllAsync();
    }

    public async Task CreateAsync(Cliente cliente)
    {
        await _clienteRepository.PostAsync(cliente);
    }

    public async Task<Result> UpdateAsync(Cliente cliente)
    {
        var existingCliente = await _clienteRepository.GetByIdAsync(cliente.Id);

        if (existingCliente is not null)
            return Errors.Errors.ClienteNotFound;
            
        await _clienteRepository.PutAsync(cliente);

        return Result.Success();
    }
}