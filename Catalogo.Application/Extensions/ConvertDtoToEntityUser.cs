using Catalogo.Application.Dtos.User;
using Catalogo.Domain.Entities;
using Catalogo.Domain.Enums;

namespace Catalogo.Application.Extensions;

public static class ConvertDtoToEntityUser
{
    public static Users AsUsers(this UserRegisterRequest user) => new()
    {
        Username = user.Username,
        Password = user.Password,
        Role = user.Role.Equals(nameof(Roles.Admin),
            StringComparison.InvariantCultureIgnoreCase)? Roles.Admin : Roles.User,
    };
}