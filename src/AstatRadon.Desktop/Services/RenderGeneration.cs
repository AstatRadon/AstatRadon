namespace AstatRadon.Desktop.Services;

internal sealed class RenderGeneration
{
    private int current;

    public int Begin() => Interlocked.Increment(ref current);

    public bool IsCurrent(int generation) => generation == Volatile.Read(ref current);
}
