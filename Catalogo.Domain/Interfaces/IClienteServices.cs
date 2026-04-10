using Catalogo.Domain.Entities;
using Catalogo.Domain.Errors;

namespace Catalogo.Domain.Interfaces;

public interface IClienteServices
{
    Task<Result<Cliente>> GetByIdAsync(Guid id);
    Task<IEnumerable<Cliente?>> GetAllAsync();
    Task CreateAsync(Cliente cliente);
    Task<Result> UpdateAsync(Cliente cliente);
}