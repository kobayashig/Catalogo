using Catalogo.Domain.Entities;
using Catalogo.Domain.Interfaces;
using MongoDB.Driver;

namespace Catalogo.Infraestructure.Repositories;

public class UserRepository : IUserRepository
{
    private const string DatabaseName = "Catalogo";
    private const string TableName = "Usuario";
    
    private readonly IMongoCollection<Users> _collection;
    private readonly FilterDefinitionBuilder<Users> _filterBuilder = Builders<Users>.Filter;

    public UserRepository(IMongoClient client)
    {
        IMongoDatabase database = client.GetDatabase(DatabaseName);
        _collection = database.GetCollection<Users>(TableName);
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