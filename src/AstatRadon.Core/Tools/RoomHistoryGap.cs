namespace AstatRadon.Core.Tools;

public static class RoomHistoryGap
{
    // IDs can be shared across rooms, so numeric distance cannot establish a gap.
    public static bool MayHaveGap(long previousLatest, int pageCount, long firstId) =>
        previousLatest >= 0 && pageCount == 100 && firstId > previousLatest;

    public static bool ReachedPrevious(long previousLatest, int pageCount, long oldestId) =>
        previousLatest >= 0 && (pageCount < 100 || (previousLatest > 0 && oldestId <= previousLatest));
}
