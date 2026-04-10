using Catalogo.Application.Dtos.Cliente;
using Catalogo.Domain.Errors;

namespace Catalogo.Application.Interface;

public interface IClienteService
{
    Task<Result<ClienteGetResponse>> GetByIdAsync(Guid id);
    Task<IEnumerable<ClienteGetResponse>> GetAllAsync();
    Task<ClientePostResponse> PostAsync(ClientePostRequest request);
    Task<Result> PutAsync(Guid id, ClientePutRequest request);
}