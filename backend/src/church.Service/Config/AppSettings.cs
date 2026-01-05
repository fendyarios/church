namespace church.Service.Config;

public record AppSettings
{
    public DbSettings Db { get; init; } = new();
}

public record DbSettings
{
    public string Host { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string User { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}