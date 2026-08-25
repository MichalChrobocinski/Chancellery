using Chancellery.Domain;

const string appVersion = "1.0.0";

Console.WriteLine($"Chancellery, Version: {appVersion}");

foreach (TaxRate taxRate in Enum.GetValues<TaxRate>())
{
    Console.WriteLine($"TaxRate: {taxRate} = {(int)taxRate}");
}

foreach (RationSize rationSize in Enum.GetValues<RationSize>())
{
    Console.WriteLine($"RationSize: {rationSize} = {(int)rationSize}");
}

try
{
    Lord lord2 = new Lord
    {
        Name = "   ",
        LandName = "Estate A",
        Treasury = 500,
        Population = 1000,
        TaxRate = TaxRate.Medium,
        RationSize = RationSize.Medium,
        Happiness = 50
    };
}catch (ArgumentException ex)
{ 
    Console.WriteLine(ex.Message); 
}

Lord lord1 = new Lord
{
    Name = "Lord A",
    LandName = "Estate A",
    Treasury = 55,
    Population = 1000,
    TaxRate = TaxRate.Medium,
    RationSize = RationSize.Medium,
    Happiness = 50
};

Console.WriteLine($"Lord1: {lord1.Name}, Treasury: {lord1.Treasury}, Population: {lord1.Population}, Financial Crisis: {lord1.IsInFinancialCrisis}");

try
{
    Lord lord3 = new Lord
    {
        Name = "ghgfhfg",
        LandName = "Estate C",
        Treasury = -500,
        Population = 1000,
        TaxRate = TaxRate.Medium,
        RationSize = RationSize.Medium,
        Happiness = 50
    };
}catch (ArgumentException ex)
{ 
    Console.WriteLine(ex.Message); 
}

try
{
    Lord lord2 = new Lord
    {
        Name = "Lord B",
        LandName = "   ",
        Treasury = 500,
        Population = 1000,
        TaxRate = TaxRate.Medium,
        RationSize = RationSize.Medium,
        Happiness = 50
    };
}catch (ArgumentException ex)
{ 
    Console.WriteLine(ex.Message); 
}