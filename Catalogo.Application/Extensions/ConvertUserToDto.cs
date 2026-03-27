using Catalogo.Application.Dtos.User;
using Catalogo.Domain.Entities;

namespace Catalogo.Application.Extensions;

public static class ConvertUserToDto
{
    public static IEnumerable<UserGetResponse> AsIEnumerableGetResponseDto(this IEnumerable<Users> users) =>
        users
            .Select(u =>
                new UserGetResponse(
                    u.Username, 
                    u.Role.ToString()))
            .ToList();
}