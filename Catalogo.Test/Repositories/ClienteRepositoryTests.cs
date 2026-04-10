using Catalogo.Domain.Entities;
using Catalogo.Infraestructure.Repositories;
using Catalogo.Infraestructure.Settings;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Mongo2Go;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace Catalogo.Test.Repositories;

[Trait("Categoria", "IntegrationTest > Repositories > Cliente")]
public sealed class ClienteRepositoryTests : IDisposable
{
    private static readonly object SerializerLock = new();
    private static bool _serializersConfigured;
    private readonly MongoDbRunner _runner;
    private readonly IMongoClient _client;
    private readonly SettingsMongoDb _settings;
    private readonly IMongoCollection<Cliente> _collection;

    public ClienteRepositoryTests()
    {
        ConfigureMongoSerializers();

        _runner = MongoDbRunner.Start();
        _client = new MongoClient(_runner.ConnectionString);
        _settings = new SettingsMongoDb
        {
            DatabaseName = $"CatalogoTest_{Guid.NewGuid():N}",
            Clientes = "Cliente",
            Usuarios = "Usuario"
        };

        _collection = _client
            .GetDatabase(_settings.DatabaseName)
            .GetCollection<Cliente>(_settings.Clientes);
    }

    [Fact]
    public async Task GetByIdAsync_WhenClienteExists_ReturnsCliente()
    {
        var cliente = CreateCliente();
        await _collection.InsertOneAsync(cliente);

        var repository = CreateRepository();

        var result = await repository.GetByIdAsync(cliente.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(cliente.Id);
        result.Nome.Should().Be(cliente.Nome);
        result.DtNascimento.Date.Should().Be(cliente.DtNascimento.Date);
        result.IsAtivo.Should().Be(cliente.IsAtivo);
    }

    [Fact]
    public async Task GetByIdAsync_WhenClienteDoesNotExist_ReturnsNull()
    {
        var repository = CreateRepository();

        var result = await repository.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_WhenCollectionHasClientes_ReturnsAllClientes()
    {
        var clientes = new[]
        {
            CreateCliente(),
            CreateCliente()
        };

        await _collection.InsertManyAsync(clientes);

        var repository = CreateRepository();

        var result = (await repository.GetAllAsync()).ToList();

        result.Should().HaveCount(2);
        result.Select(cliente => cliente!.Id).Should().BeEquivalentTo(clientes.Select(cliente => cliente.Id));
        result.Select(cliente => cliente!.Nome).Should().BeEquivalentTo(clientes.Select(cliente => cliente.Nome));
    }

    [Fact]
    public async Task GetAllAsync_WhenCollectionIsEmpty_ReturnsEmptyCollection()
    {
        var repository = CreateRepository();

        var result = await repository.GetAllAsync();

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task PostAsync_WhenClienteIsValid_InsertsCliente()
    {
        var cliente = CreateCliente();
        var repository = CreateRepository();

        await repository.PostAsync(cliente);

        var persistedCliente = await _collection.Find(clientePersistido => clientePersistido.Id == cliente.Id)
            .SingleOrDefaultAsync();

        persistedCliente.Should().NotBeNull();
        persistedCliente!.Id.Should().Be(cliente.Id);
        persistedCliente.Nome.Should().Be(cliente.Nome);
        persistedCliente.DtNascimento.Date.Should().Be(cliente.DtNascimento.Date);
    }

    [Fact]
    public async Task PutAsync_WhenClienteExists_ReplacesCliente()
    {
        var cliente = CreateCliente();
        await _collection.InsertOneAsync(cliente);

        var updatedCliente = new Cliente
        {
            Nome = "Cliente Atualizado",
            DtNascimento = new DateTime(2000, 1, 1),
            DtAtualizacao = new DateTime(2025, 1, 1),
            IsAtivo = false
        };
        updatedCliente.SetId(cliente.Id);

        var repository = CreateRepository();

        await repository.PutAsync(updatedCliente);

        var persistedCliente = await _collection.Find(clientePersistido => clientePersistido.Id == cliente.Id)
            .SingleOrDefaultAsync();

        persistedCliente.Should().NotBeNull();
        persistedCliente!.Id.Should().Be(cliente.Id);
        persistedCliente.Nome.Should().Be(updatedCliente.Nome);
        persistedCliente.DtNascimento.Date.Should().Be(updatedCliente.DtNascimento.Date);
        persistedCliente.DtAtualizacao.Should().NotBeNull();
        persistedCliente.DtAtualizacao!.Value.Date.Should().Be(updatedCliente.DtAtualizacao!.Value.Date);
        persistedCliente.IsAtivo.Should().BeFalse();
    }

    [Fact]
    public async Task PutAsync_WhenClienteDoesNotExist_DoesNotInsertNewDocument()
    {
        var cliente = CreateCliente();
        var repository = CreateRepository();

        await repository.PutAsync(cliente);

        var count = await _collection.CountDocumentsAsync(FilterDefinition<Cliente>.Empty);

        count.Should().Be(0);
    }

    public void Dispose()
    {
        _runner.Dispose();
    }

    private static void ConfigureMongoSerializers()
    {
        lock (SerializerLock)
        {
            if (_serializersConfigured)
                return;

            BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.String));
            _serializersConfigured = true;
        }
    }

    private ClienteRepository CreateRepository()
    {
        return new ClienteRepository(_client, Options.Create(_settings));
    }

    private static Cliente CreateCliente()
    {
        var cliente = new Cliente
        {
            Nome = $"Cliente-{Guid.NewGuid():N}",
            DtNascimento = new DateTime(1998, 10, 15),
            DtAtualizacao = new DateTime(2024, 2, 10),
            IsAtivo = true
        };

        cliente.SetId(Guid.NewGuid());

        return cliente;
    }
}
