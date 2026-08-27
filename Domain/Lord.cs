namespace Chancellery.Domain;

public class Lord
{
    public string Name
    {
        get;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            field = value;
        }
    }

    public string LandName
    {
        get;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            field = value;
        }
    }

    public decimal Treasury
    {
        get;
        private set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            field = value;
        }
    }

    public int Population
    {
        get;
        private set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            field = value;
        }
    }

    public TaxRate TaxRate { get; set; }

    public RationSize RationSize { get; set; }

    public int Happiness
    {
        get;
        private set
        {
            if (value < EstatePolicy.MinHappiness || value > EstatePolicy.MaxHappiness)
            {
                throw new ArgumentOutOfRangeException(nameof(value), $"Happiness must be between {EstatePolicy.MinHappiness} and {EstatePolicy.MaxHappiness}.");
            }
            field = value;
        }
    }

    public bool IsInFinancialCrisis => Treasury < EstatePolicy.CriticalFinancialCrisisThreshold; 

    public Lord(string name, string landName, decimal treasury, int population, TaxRate taxRate = TaxRate.Medium, RationSize rationSize = RationSize.Medium)
    {
        Name = name;
        LandName = landName;
        Treasury = treasury;
        Population = population;
        TaxRate = taxRate;
        RationSize = rationSize;
        Happiness = EstatePolicy.DefaultHappiness;
    }

    public decimal GatherTaxes()
    {
        decimal income = Population * 1m * (int)TaxRate / 100;
        Treasury += income;
        return income;
    }

    public void ChangeHappiness(int amount)
    {
        Happiness = Math.Clamp(Happiness + amount, EstatePolicy.MinHappiness, EstatePolicy.MaxHappiness);
    }

    public void BuildHouse(decimal cost, int populationIncrease)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cost);
        ArgumentOutOfRangeException.ThrowIfNegative(populationIncrease);

        if (cost > Treasury)
        {
            throw new InvalidOperationException($"Not enough funds: {Treasury} available, {cost} required.");
        }
        Treasury -= cost;
        Population += populationIncrease;
    }
}