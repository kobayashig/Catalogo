namespace Catalogo.Application.Dtos.Cliente;

public record ClienteGetResponse(
    Guid Id,
    string? Nome, 
    DateTime DtCriacao,
    DateTime? DtAtualizacao,
    DateTime DtNascimento,
    bool IsAtivo);
