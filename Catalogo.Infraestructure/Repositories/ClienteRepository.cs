using Catalogo.Domain.Entities;
using Catalogo.Domain.Interfaces;
using Catalogo.Infraestructure.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Catalogo.Infraestructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly IMongoCollection<Cliente> _collection;
    private readonly FilterDefinitionBuilder<Cliente> _filterBuilder = Builders<Cliente>.Filter;

    public ClienteRepository(IMongoClient client, IOptions<SettingsMongoDb> settings)
    {
        IMongoDatabase database = client.GetDatabase(settings.Value.DatabaseName);
        _collection = database.GetCollection<Cliente>(settings.Value.Clientes);
    }
    
    public async Task<Cliente?> GetByIdAsync(Guid id)
    {
        var filter = _filterBuilder.Eq(c => c.Id, id);
        return await _collection.Find(filter).SingleOrDefaultAsync();
    }

    public async Task<IEnumerable<Cliente?>> GetAllAsync()
    {
        return await _collection.Find(new BsonDocument()).ToListAsync();
    }

    public async Task PostAsync(Cliente cliente)
    {
        await _collection.InsertOneAsync(cliente);
    }

    public async Task PutAsync(Cliente cliente)
    {
        var filter = _filterBuilder.Eq(c => c.Id, cliente.Id);
        await _collection.ReplaceOneAsync(filter, cliente);
    }
}