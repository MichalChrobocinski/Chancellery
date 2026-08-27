using Chancellery.Domain;

const string appVersion = "1.0.1";

Console.WriteLine($"Chancellery v{appVersion}");

try
{
Lord lord1 = new Lord("Szczur", "Szczurów", 660, 1000, TaxRate.High, RationSize.Low);
Console.WriteLine(EstateRatingCalculator.DescribeEstateRating(lord1));
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Error creating Lord: {ex.Message}");
}

try
{
Lord lord2 = new Lord("Wilk", "Wilków", 1200, 5000000, TaxRate.Medium, RationSize.Medium);
Console.WriteLine(EstateRatingCalculator.DescribeEstateRating(lord2));
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Error creating Lord: {ex.Message}");
}



