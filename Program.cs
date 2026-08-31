using Chancellery.Domain;
using Chancellery.Reports;

const string appVersion = "1.0.2";

Console.WriteLine($"Chancellery v{appVersion}");

Lord lord = new Lord("Szczur", "Ziemie Szczura", 1000, 1500, TaxRate.VeryHigh, RationSize.Low);
Stockpile stockpile = new Stockpile(100, 200, 300, 400);

EstateReport.GenerateReport(lord, stockpile);
