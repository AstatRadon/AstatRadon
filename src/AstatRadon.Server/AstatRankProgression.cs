namespace AstatRadon.Server;

/// <summary>Calculates server-authoritative levels and display-rank keys from earned XP.</summary>
public static class AstatRankProgression
{
    private const long FirstLevelCost = 100;
    private const long AdditionalLevelCost = 25;

    public static int LevelForXp(long xp)
    {
        xp = Math.Max(0, xp);
        var low = 1;
        var high = int.MaxValue;
        while (low < high)
        {
            var middle = low + (int)(((long)high - low + 1) / 2);
            if (XpRequiredForLevel(middle) <= xp) low = middle;
            else high = middle - 1;
        }
        return low;
    }

    public static long XpRequiredForLevel(int level)
    {
        if (level <= 1) return 0;
        var completedTransitions = (Int128)level - 1;
        var required = (Int128)FirstLevelCost * completedTransitions +
                       (Int128)AdditionalLevelCost * completedTransitions * (completedTransitions - 1) / 2;
        return required >= long.MaxValue ? long.MaxValue : (long)required;
    }

    public static long XpToNextLevel(long xp)
    {
        xp = Math.Max(0, xp);
        var level = LevelForXp(xp);
        if (level == int.MaxValue) return 0;
        return Math.Max(0, XpRequiredForLevel(level + 1) - xp);
    }

    public static string RankForLevel(int level) => level switch
    {
        <= 4 => "Recruit",
        <= 9 => "Intern",
        <= 14 => "Operator",
        <= 19 => "Researcher",
        <= 29 => "Analyst",
        <= 39 => "SeniorAnalyst",
        <= 49 => "Specialist",
        <= 59 => "Expert",
        <= 69 => "LeadExpert",
        <= 79 => "Master",
        <= 89 => "EliteSpecialist",
        _ => "Legend"
    };
}
