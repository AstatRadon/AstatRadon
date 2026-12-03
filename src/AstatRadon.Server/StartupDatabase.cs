using Npgsql;
using Microsoft.Extensions.Logging;

namespace AstatRadon.Server;

public static class StartupDatabase
{
    public static async Task<Guid?> ResolveOwnerAccountIdAsync(
        Func<CancellationToken, Task<Guid?>> lookup,
        ILogger logger,
        CancellationToken stoppingToken,
        TimeSpan? retryDelay = null)
    {
        ArgumentNullException.ThrowIfNull(lookup);
        ArgumentNullException.ThrowIfNull(logger);
        var delay = retryDelay ?? TimeSpan.FromSeconds(5);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                return await lookup(stoppingToken);
            }
            catch (PostgresException ex) when (ex.SqlState is "42P01" or "3F000")
            {
                // A fresh database may not have its schema until the explicit migration runs.
                return null;
            }
            catch (PostgresException ex) when (ex.SqlState is "53300" or "57P01" or "57P02" or "57P03")
            {
                logger.LogWarning("PostgreSQL is temporarily unavailable during Owner initialization ({SqlState}); retrying in {RetryDelaySeconds} seconds.", ex.SqlState, delay.TotalSeconds);
                await Task.Delay(delay, stoppingToken);
            }
            catch (PostgresException)
            {
                // Authentication, SQL, and other permanent server errors must remain visible.
                throw;
            }
            catch (NpgsqlException ex)
            {
                logger.LogWarning(ex, "PostgreSQL is unavailable during Owner initialization; retrying in {RetryDelaySeconds} seconds.", delay.TotalSeconds);
                await Task.Delay(delay, stoppingToken);
            }
        }

        return null;
    }
}
