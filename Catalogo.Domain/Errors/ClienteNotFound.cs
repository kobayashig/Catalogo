using Catalogo.Domain.Enums;

namespace Catalogo.Domain.Errors;

public record ClienteNotFound() : ErrorBase("Cliente não encontrado.", ErrorType.NotFound);