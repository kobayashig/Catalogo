namespace Catalogo.Infraestructure.Settings;

public class SettingsMongoDb
{
    public string Host { get; init; } = string.Empty;
    public int Port { get; init; }
    public string User { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string DatabaseName { get; init; } = string.Empty;
    public string Clientes { get; init; } = string.Empty;
    public string Usuarios { get; init; } = string.Empty;

    public string ConnectionString => $"mongodb://{User}:{Password}@{Host}:{Port}";
}