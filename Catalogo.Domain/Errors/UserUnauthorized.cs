using Catalogo.Domain.Enums;

namespace Catalogo.Domain.Errors;

public record UserUnauthorized() : ErrorBase("Usuário não autorizado.", ErrorType.Unauthorized);