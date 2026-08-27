namespace Chancellery.Domain;

public static class EstatePolicy
{
    public const int MinHappiness = 0;
    public const int MaxHappiness = 100;
    public const int DefaultHappiness = 50;
    public const int IncreasingPopulationThreshold = 70;
    public const int DecreasingPopulationThreshold = 30;
    public const int CriticalRebellionThreshold = 10;

    public const int CriticalFinancialCrisisThreshold = 100;

    public const int TargetWealthPerCapita = 1000;
}