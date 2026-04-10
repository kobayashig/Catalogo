using Catalogo.Application.Dtos.Cliente;
using Catalogo.Application.Handlers.Cliente;
using Catalogo.Domain.Entities;
using Catalogo.Domain.Errors;
using Catalogo.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Catalogo.Test.Handlers;

[Trait("Categoria", "UnitTest > Handlers > Cliente")]
public class ClienteHandlerTests
{
    private readonly Mock<IClienteServices> _clienteServicesMock = new();

    [Fact(DisplayName = "Deve ser retornado um ClienteGetResponse")]
    public async Task GetByIdAsync_WhenClienteExists_ReturnsSuccessWithMappedResponse()
    {
        var cliente = CreateCliente();

        _clienteServicesMock
            .Setup(repository => repository.GetByIdAsync(cliente.Id))
            .ReturnsAsync(cliente);

        var handler = CreateHandler();

        var result = await handler.GetByIdAsync(cliente.Id);

        result.IsSuccess.Should().BeTrue();
        result.Erro.Should().BeNull();
        result.Value.Should().BeEquivalentTo(new ClienteGetResponse(
            cliente.Id,
            cliente.Nome,
            cliente.DtCriacao,
            cliente.DtAtualizacao,
            cliente.DtNascimento,
            cliente.IsAtivo));

        _clienteServicesMock.Verify(repository => repository.GetByIdAsync(cliente.Id), Times.Once);
    }

    [Fact(DisplayName = "Deve ser retornado um NotFound")]
    public async Task GetByIdAsync_WhenClienteDoesNotExist_ReturnsClienteNotFound()
    {
        var clienteId = Guid.NewGuid();

        _clienteServicesMock
            .Setup(repository => repository.GetByIdAsync(clienteId))
            .ReturnsAsync((Cliente?)null!);

        var handler = CreateHandler();

        var result = await handler.GetByIdAsync(clienteId);

        result.IsSuccess.Should().BeFalse();
        result.Erro.Should().Be(Errors.ClienteNotFound);
        result.Value.Should().BeNull();

        _clienteServicesMock.Verify(repository => repository.GetByIdAsync(clienteId), Times.Once);
    }

    [Fact(DisplayName = "Deve ser retornado uma lista de clientes")]
    public async Task GetAllAsync_WhenRepositoryReturnsClientes_ReturnsMappedResponses()
    {
        var clientes = new[]
        {
            CreateCliente(),
            CreateCliente()
        };

        _clienteServicesMock
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(clientes);

        var handler = CreateHandler();

        var result = await handler.GetAllAsync();

        var clienteGetResponses = result.ToList();
        
        clienteGetResponses.Should().HaveCount(2);
        clienteGetResponses.Should().BeEquivalentTo(clientes.Select(cliente => new ClienteGetResponse(
            cliente.Id,
            cliente.Nome,
            cliente.DtCriacao,
            cliente.DtAtualizacao,
            cliente.DtNascimento,
            cliente.IsAtivo)));

        _clienteServicesMock.Verify(repository => repository.GetAllAsync(), Times.Once);
    }

    [Fact(DisplayName = "Deve ser retornado uma lista de clientes vazia")]
    public async Task GetAllAsync_WhenRepositoryReturnsEmptyCollection_ReturnsEmptyCollection()
    {
        _clienteServicesMock
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(Array.Empty<Cliente>());

        var handler = CreateHandler();

        var result = await handler.GetAllAsync();

        result.Should().BeEmpty();

        _clienteServicesMock.Verify(repository => repository.GetAllAsync(), Times.Once);
    }

    [Fact(DisplayName = "Deve criar um novo cliente")]
    public async Task PostAsync_WhenRequestIsValid_PersistsClienteAndReturnsResponse()
    {
        var request = new ClientePostRequest("Gabriel", new DateTime(1998, 12, 22));

        Cliente? persistedCliente = null;

        _clienteServicesMock
            .Setup(repository => repository.CreateAsync(It.IsAny<Cliente>()))
            .Callback<Cliente>(cliente => persistedCliente = cliente)
            .Returns(Task.CompletedTask);

        var handler = CreateHandler();

        var result = await handler.PostAsync(request);

        persistedCliente.Should().NotBeNull();
        persistedCliente!.Nome.Should().Be(request.Nome);
        persistedCliente.DtNascimento.Should().Be(request.DtNascimento);
        result.Id.Should().Be(persistedCliente.Id);
        result.Nome.Should().Be(request.Nome);

        _clienteServicesMock.Verify(repository => repository.CreateAsync(It.IsAny<Cliente>()), Times.Once);
    }

    [Fact(DisplayName = "Deve atualizar cliente")]
    public async Task PutAsync_WhenRequestIsValid_MapsClienteAndPreservesRouteId()
    {
        var clienteId = Guid.NewGuid();
        var request = new ClientePutRequest("Gabriel Atualizado", new DateTime(1998, 12, 21));

        Cliente? updatedCliente = null;

        _clienteServicesMock
            .Setup(repository => repository.UpdateAsync(It.IsAny<Cliente>()))
            .Callback<Cliente>(cliente => updatedCliente = cliente)
            .ReturnsAsync(Result.Success());

        var handler = CreateHandler();

        await handler.PutAsync(clienteId, request);

        updatedCliente.Should().NotBeNull();
        updatedCliente!.Id.Should().Be(clienteId);
        updatedCliente.Nome.Should().Be(request.Nome);
        updatedCliente.DtNascimento.Should().Be(request.DtNascimento);

        _clienteServicesMock.Verify(repository => repository.UpdateAsync(It.IsAny<Cliente>()), Times.Once);
    }

    [Fact(DisplayName = "Deve ser retornado um NotFound no Update")]
    public async Task PutASync_WhenClienteDoesNotExist_ReturnsNotFound()
    {
        var clienteId = Guid.NewGuid();
        var request = new ClientePutRequest("Gabriel", new DateTime(1998, 12, 21));
        
        _clienteServicesMock
            .Setup(repository => repository.UpdateAsync(It.IsAny<Cliente>()))
            .ReturnsAsync(Errors.ClienteNotFound);
        
        var handler = CreateHandler();
        
        var result = await handler.PutAsync(clienteId, request);

        result.IsSuccess.Should().BeFalse();
        result.Erro.Should().BeEquivalentTo(Errors.ClienteNotFound);
        
        _clienteServicesMock.Verify(repository => repository.UpdateAsync(It.IsAny<Cliente>()), Times.Once);
    }

    private ClienteHandler CreateHandler()
    {
        return new ClienteHandler(_clienteServicesMock.Object);
    }

    private static Cliente CreateCliente()
    {
        var cliente = new Cliente
        {
            Nome = $"Cliente-{Guid.NewGuid()}",
            DtNascimento = new DateTime(1998, 12, 22),
            DtAtualizacao = new DateTime(2024, 2, 10),
            IsAtivo = true
        };

        cliente.SetId(Guid.NewGuid());

        return cliente;
    }
}
