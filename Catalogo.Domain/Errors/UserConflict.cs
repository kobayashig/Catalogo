using Catalogo.Domain.Enums;

namespace Catalogo.Domain.Errors;

public record UserConflict() : ErrorBase("Username ja existe.", ErrorType.Conflict);