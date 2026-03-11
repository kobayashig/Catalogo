using Catalogo.Domain.Enums;

namespace Catalogo.Domain.Errors;

public record ErrorBase(string Detail, ErrorType ErrorType);