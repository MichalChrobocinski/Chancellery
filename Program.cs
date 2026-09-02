using Chancellery.Domain;
using Chancellery.Reports;
using Chancellery.UI;
using System.Text;

const string appVersion = "1.0.2";

Console.WriteLine($"Chancellery v{appVersion}");

Lord lord = new Lord("Szczur", "Ziemie Szczura", 1000, 1500, TaxRate.VeryHigh, RationSize.Low);
Stockpile stockpile = new Stockpile(100, 200, 300, 400);

string showMenu()
{
    StringBuilder fun = new();
    fun.AppendLine("Good morning, lord!");
    fun.AppendLine("Write number to choose action:");

    foreach (ActionType action in Enum.GetValues(typeof(ActionType)))
    {
        if (action != ActionType.None)
        {
            fun.AppendLine($"{(int)action} - {action}");
        }
    }
    return fun.ToString();
}

bool running = true;
while (running)
{
    Console.WriteLine(showMenu());
    string? input = Console.ReadLine();
    switch (input)
    {
        case "1":
            EstateReport.GenerateReport(lord, stockpile);
            break;
        case "2":
            ResourceType resourceType = // Default value
            stockpile.AddResources();
            break;
        case "3":
            stockpile.RemoveResources();
            break;
        case "4":
            lord.GatherTaxes();  
            break;
        case "5":
            lord.ChangeTaxRate();
            break;
        case "6":
            lord.ChangeRationSize();
            break;
        case "7":
            Console.WriteLine("Goodbye!");
            running = false;
            break;
        default:
            Console.Clear();
            Console.WriteLine("Invalid input. Please try again.");
            break;
    }


}
