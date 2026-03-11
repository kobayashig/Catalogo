namespace Catalogo.Domain.Enums;

public enum ErrorType
{
    BadRequest = 400,
    Unauthorized = 401,
    Conflict = 403,
    NotFound = 404,
    InternalServerError = 500
}