using Catalogo.Application.Dtos.Cliente;
using Catalogo.Application.Handlers.Cliente;
using Catalogo.Controllers;
using Catalogo.Domain.Entities;
using Catalogo.Domain.Errors;
using Catalogo.Domain.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using OneOf;

namespace Catalogo.Test;

[Trait("Categoria", "XUnitTest > Cliente")]
public class UnitTest1
{
    private readonly Mock<ClienteHandler> _handle = new();
    
    [Fact]
    public async Task GetClienteAsync_WithExistingCliente_ReturnAllClientes()
    {
        // Arrange
        
        // Act

        // Assert

    }
    
    [Fact]
    public async Task GetClienteByNameAsync_WithUnexistingCliente_ReturnNotFound()
    {
        // Arrange

        // Act

        // Assert

    }

    private Cliente CreateRandomCliente()
    {
        return new()
        {
            Nome = Guid.NewGuid().ToString(),
            DtAtualizacao = DateTime.Now,
            DtNascimento =  DateTime.Now,
            IsAtivo = true
        };
    }
}