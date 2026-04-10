using Catalogo.Domain.Interfaces;
using Catalogo.Infraestructure.Repositories;
using Catalogo.Infraestructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace Catalogo.Infraestructure.Settings;

public static class InjectionDependencyInfraestructure
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.String));
        BsonSerializer.RegisterSerializer(new DateTimeOffsetSerializer(BsonType.String));

        services.Configure<SettingsMongoDb>(configuration.GetSection("SettingsMongoDb"));
        
        services.AddSingleton<IMongoClient>(_ =>
        {
            var settings = configuration
                .GetSection(nameof(SettingsMongoDb))
                .Get<SettingsMongoDb>();
            
            return new MongoClient(settings?.ConnectionString);
        });

        services.AddSingleton<IClienteRepository, ClienteRepository>();
        services.AddSingleton<IUserRepository, UserRepository>();
        services.AddSingleton<ITokenManager, TokenManager>();
        services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
        
        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection("JwtSettings"))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        
        var jwtSettings = configuration
            .GetSection("JwtSettings")
            .Get<JwtSettings>()!;
        
        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = TokenHelpers.GetTokenValidationParameters(jwtSettings);
            }
            );
        
        services.AddAuthorization();
    }
}