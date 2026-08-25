namespace Chancellery.Domain;

public class Lord
{
    public required string Name
    {
        get;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            field = value;
        }
    }

    public required string LandName { 
        get;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            field = value;
        } }

    public int Treasury
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            field = value;
        }
    }

    public int Population
    {
        get;
        set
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
        set
        {
            if (value < EstatePolicy.MinHappiness || value > EstatePolicy.MaxHappiness)
            {
                throw new ArgumentOutOfRangeException(nameof(value), $"Happiness must be between {EstatePolicy.MinHappiness} and {EstatePolicy.MaxHappiness}.");
            }
            field = value;
        }
    }

    public bool IsInFinancialCrisis { get => Treasury < EstatePolicy.CriticalFinancialCrisisThreshold; }
}