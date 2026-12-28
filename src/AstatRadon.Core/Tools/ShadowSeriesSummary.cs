namespace AstatRadon.Core.Tools;

public static class ShadowSeriesSummary
{
    public static string Describe(IReadOnlyList<ShadowObservationReceipt> observations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        if (observations.Count is < 1 or > ShadowObservationSeries.MaximumObservations)
            throw new ArgumentException("Некорректное число снимков.");
        int changes = 0;
        var lines = new List<string>();
        for (int i = 0; i < observations.Count; i++)
        {
            var current = observations[i];
            if (i > 0 && current.ObservedAt < observations[i - 1].ObservedAt)
                throw new ArgumentException("Нарушен порядок времени снимков.");
            bool changed = i > 0 && !string.Equals(current.ContentHash, observations[i - 1].ContentHash, StringComparison.OrdinalIgnoreCase);
            if (changed) changes++;
            lines.Add($"{i + 1} · {current.ObservedAt.ToUniversalTime():u} · {(i == 0 ? "базовый" : changed ? "изменился" : "без изменений")} · {current.ChangeKind}\nSHA-256: {current.ContentHash}");
        }
        return $"Снимков: {observations.Count}, переходов с изменением хеша: {changes}.\n\n" + string.Join("\n\n", lines);
    }
}
