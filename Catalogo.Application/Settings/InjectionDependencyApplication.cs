using Catalogo.Application.Handlers.Cliente;
using Catalogo.Application.Handlers.User;
using Catalogo.Application.Interface;
using Catalogo.Domain.Interfaces;
using Catalogo.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Catalogo.Application.Settings;

public static class InjectionDependencyApplication
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IClienteService, ClienteHandler>();
        services.AddScoped<IUserService, UserHandler>();
        services.AddScoped<ILoginService, LoginHandler>();
        services.AddScoped<IClienteServices, ClienteServices>();
    }
}
