using Catalogo.Domain.Enums;

namespace Catalogo.Domain.Errors;

public record UserNotFound() : ErrorBase("Usuário não encontrado.", ErrorType.NotFound);