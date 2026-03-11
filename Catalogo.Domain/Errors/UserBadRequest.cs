using Catalogo.Domain.Enums;

namespace Catalogo.Domain.Errors;

public record UserBadRequest() : ErrorBase("Bad Request", ErrorType.BadRequest);