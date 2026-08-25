using Chancellery.Domain;

const string AppVersion = "1.0.0";

Console.WriteLine($"Chancellery, Version: {AppVersion}");

foreach (TaxRate taxRate in Enum.GetValues<TaxRate>())
{
    Console.WriteLine($"TaxRate: {taxRate} = {(int)taxRate}");
}

foreach (RationSize rationSize in Enum.GetValues<RationSize>())
{
    Console.WriteLine($"RationSize: {rationSize} = {(int)rationSize}");
}