namespace Catalogo.Application.Dtos.Cliente;

public record ClientePostRequest(
    string Nome,
    DateTime DtNascimento
    );