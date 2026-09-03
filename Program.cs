using Chancellery.Domain;
using Chancellery.Reports;
using Chancellery.UI;
using System.Text;

const string appVersion = "1.0.2";

Console.WriteLine($"Chancellery v{appVersion}");

Lord lord = new Lord("Szczur", "Ziemie Szczura", 1000, 1500, TaxRate.VeryHigh, RationSize.Low);
Stockpile stockpile = new Stockpile(100, 200, 300, 400);

string buildMenu()
{
    StringBuilder fun = new();
    fun.AppendLine("Good morning, lord!");
    fun.AppendLine("Write number to choose action:");

    foreach (ActionType action in Enum.GetValues(typeof(ActionType)))
    {
        fun.AppendLine($"{(int)action} - {action}");

    }
    return fun.ToString();
}

int readInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write($"{prompt} ({min}-{max}): ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine("Invalid number. Try again.");
    }
}

T ReadEnum<T>(string prompt) where T : struct, Enum
{
    Console.WriteLine(prompt);

    foreach (T option in Enum.GetValues<T>())
    {
        Console.WriteLine($"  {Convert.ToInt32(option)} - {option}");
    }

    while (true)
    {
        Console.Write("Choice: ");
        string? input = Console.ReadLine();

        if (Enum.TryParse<T>(input, ignoreCase: true, out T result) && Enum.IsDefined(result))
        {
            return result;
        }

        Console.WriteLine("Invalid choice. Try again.");
    }
}

bool running = true;
while (running)
{
    Console.WriteLine(buildMenu());
    string? input = Console.ReadLine();
    if (!int.TryParse(input, out int number) || !Enum.IsDefined((ActionType)number))
    {
        throw new ArgumentException("Invalid input. Please enter a valid number corresponding to an action.");
        continue;
    }
    switch (input)
    {
        case ActionType.Exit:
            Console.WriteLine("Goodbye!");
            running = false;
            break;
        case "1":
            Console.Write(EstateReport.GenerateReport(lord, stockpile));
            break;
        case "2":
            //           ResourceType resourceType = // Default value
            //           stockpile.AddResources();
            break;
        case "3":
            //            stockpile.RemoveResources();
            break;
        case "4":
            decimal income = lord.GatherTaxes();
            Console.WriteLine($"Collected {income:N0} in taxes.");
            break;
        case "5":
            //           lord.ChangeTaxRate();
            break;
        case "6":
            //           lord.ChangeRationSize();
            break;
        default:
            Console.Clear();
            Console.WriteLine("Invalid input. Please try again.");
            break;
    }


}
