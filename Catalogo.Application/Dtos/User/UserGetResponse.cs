using Catalogo.Domain.Enums;

namespace Catalogo.Application.Dtos.User;

public record UserGetResponse(
    string Username,
    string Role);