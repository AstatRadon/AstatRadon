using System.Globalization;
using Npgsql;

namespace AstatRadon.Server;

public static class DatabaseConnectionPolicy
{
    public const int DefaultMaxPoolSize = 16;
    public const int MaximumConfiguredPoolSize = 64;
    public const int IdleConnectionLifetimeSeconds = 60;
    public const int ConnectionPruningIntervalSeconds = 15;

    public static string Configure(string connectionString, string? configuredMaxPoolSize)
    {
        var maxPoolSize = DefaultMaxPoolSize;
        if (int.TryParse(configuredMaxPoolSize, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
            maxPoolSize = Math.Clamp(parsed, 1, MaximumConfiguredPoolSize);

        var settings = new NpgsqlConnectionStringBuilder(connectionString)
        {
            MinPoolSize = 0,
            MaxPoolSize = maxPoolSize,
            ConnectionIdleLifetime = IdleConnectionLifetimeSeconds,
            ConnectionPruningInterval = ConnectionPruningIntervalSeconds
        };

        return settings.ConnectionString;
    }
}
