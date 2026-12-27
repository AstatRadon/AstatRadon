using Npgsql;

namespace AstatRadon.Server;

public static class DatabaseReadiness
{
    public static async Task<bool> IsReadyAsync(Func<CancellationToken, Task> probe, CancellationToken requestToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(requestToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(3));
        try
        {
            await probe(timeout.Token);
            return true;
        }
        catch (NpgsqlException) { return false; }
        catch (OperationCanceledException) when (!requestToken.IsCancellationRequested) { return false; }
    }
}
