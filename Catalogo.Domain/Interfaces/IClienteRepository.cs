using Catalogo.Domain.Entities;

namespace Catalogo.Domain.Interfaces;

public interface IClienteRepository
{
    Task<Cliente?> GetByIdAsync(Guid id);
    Task<IEnumerable<Cliente?>> GetAllAsync();
    Task PostAsync(Cliente cliente);
    Task PutAsync(Cliente cliente);
}