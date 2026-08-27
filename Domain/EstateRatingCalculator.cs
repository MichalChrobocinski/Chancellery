namespace Chancellery.Domain;
public static class EstateRatingCalculator
{
    private static decimal ScaleHappiness(int happiness)
    {
        return (decimal)happiness;
    }

    private static decimal ScalePopulation(int population, int treasury)
    {
        if (population == 0)
        {
            return 0;
        }

        decimal wealthPerPopulation = (decimal)treasury / population;

        decimal score = wealthPerPopulation / EstatePolicy.TargetWealthPerCapita * 100m;
        return Math.Min(score, 100m);
    }

    private static decimal ScaleTaxRate(TaxRate taxRate)
    {
        decimal score = taxRate switch
        {
            TaxRate.VeryLow => 200m,
            TaxRate.Low => 150m,
            TaxRate.Medium => 100m,
            TaxRate.High => 50m,
            TaxRate.VeryHigh => 20m,
            _ => throw new ArgumentOutOfRangeException(nameof(taxRate), $"Unexpected tax rate")
        };
        return score;
    }

    private static decimal ScaleRationSize(RationSize rationSize)
    {
        decimal score = rationSize switch
        {
            RationSize.VeryLow => 50m,
            RationSize.Low => 75m,
            RationSize.Medium => 100m,
            RationSize.High => 125m,
            _ => throw new ArgumentOutOfRangeException(nameof(rationSize), $"Unexpected ration size")
        };
        return score;
    }

    public static string DescribeEstateRating(Lord lord)
    {
        ArgumentNullException.ThrowIfNull(lord, nameof(lord));
        
        decimal happinessScore = ScaleHappiness(lord.Happiness);
        decimal populationScore = ScalePopulation(lord.Population, (int)lord.Treasury);
        decimal taxRateScore = ScaleTaxRate(lord.TaxRate);
        decimal rationSizeScore = ScaleRationSize(lord.RationSize);

        decimal totalScore = happinessScore + populationScore + taxRateScore + rationSizeScore;
        string averageScore = (totalScore / 4m) switch
        {
            >= 90m => "Excellent",
            >= 75m => "Good",
            >= 50m => "Average",
            >= 25m => "Poor",
            _ => "Critical"
        };

        return averageScore;
    }
}