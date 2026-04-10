using Catalogo.Domain.Entities;
using Catalogo.Domain.Interfaces;
using Catalogo.Infraestructure.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Catalogo.Infraestructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<Users> _collection;
    private readonly FilterDefinitionBuilder<Users> _filterBuilder = Builders<Users>.Filter;

    public UserRepository(IMongoClient client, IOptions<SettingsMongoDb> settings)
    {
        IMongoDatabase database = client.GetDatabase(settings.Value.DatabaseName);
        _collection = database.GetCollection<Users>(settings.Value.Usuarios);
    }

    public async Task<IEnumerable<Users>> GetAllAsync()
    {
        return await _collection.Find(new BsonDocument()).ToListAsync();
    }

    public async Task RegisterAsync(Users user)
    {
        await _collection.InsertOneAsync(user);
    }

    public async Task<Users> GetUserByUsernameAsync(string username)
    {
        var filter = _filterBuilder.Eq(c => c.Username, username);
        return await _collection.Find(filter).FirstOrDefaultAsync();
    }
    
    public async Task ChangeRoleAsync(Users user)
    {
        var filter = _filterBuilder.Eq(c => c.Username, user.Username);
        await _collection.ReplaceOneAsync(filter, user);
    }
}