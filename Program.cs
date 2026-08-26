using Chancellery.Domain;

const string appVersion = "1.0.1";

Console.WriteLine($"Chancellery v{appVersion}");

try
{
Lord lord1 = new Lord("Szczur", "Szczurów", 1000, -500, TaxRate.Medium, RationSize.Medium);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Error creating Lord: {ex.Message}");
}

try
{
Lord lord2 = new Lord("Szczur", "Szczurów", 1000, 500, TaxRate.Medium, RationSize.Medium);
Console.WriteLine($"{lord2.ToString()}");
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Error creating Lord: {ex.Message}");
}

