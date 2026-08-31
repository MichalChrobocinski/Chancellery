using Chancellery.Domain;
using System.Text;

namespace Chancellery.Reports;

public static class EstateReport
{
    public static string GenerateReport(Lord lord, Stockpile stockpile)
    {
        StringBuilder report = new();
        report.AppendLine($"""
        Lord: {lord.Name} 
        """);
        report.AppendLine($"Estate: {lord.LandName}");
        report.AppendLine();
        report.AppendLine($"Gold: {lord.Treasury:N0}");
        report.AppendLine($"Is financially stable: {(lord.IsInFinancialCrisis ? "No" : "Yes")}");
        report.AppendLine();
        report.AppendLine($"Population: {lord.Population:N0}");
        report.AppendLine($"Happiness: {(decimal)lord.Happiness / EstatePolicy.MaxHappiness:P0}");
        report.AppendLine($"Tax Rate: {lord.TaxRate}");
        report.AppendLine($"Ration Size: {lord.RationSize}");
        report.AppendLine();
        report.AppendLine($"Quality rating: {EstateRatingCalculator.DescribeEstateRating(lord)}");
        report.AppendLine();
        report.AppendLine("Stockpile:");
        report.AppendLine();

        report.AppendLine($"{"Type",EstateReportPolicy.TypeColumnWidth} {"Amount",EstateReportPolicy.AmountColumnWidth} {"Used space",EstateReportPolicy.UsedSpaceColumnWidth}");
        report.AppendLine(new string('-', EstateReportPolicy.separationLineLength));
        foreach(ResourceType resourceType in Enum.GetValues(typeof(ResourceType)))
        {
            decimal usedSpace;
            if (stockpile.GetMaxResourceAmount(resourceType) == 0)
            {
                usedSpace = 0;
            }
            else
            {
                usedSpace = (decimal)stockpile.GetResourceAmount(resourceType) / stockpile.GetMaxResourceAmount(resourceType);
            }
            
            report.AppendLine($"{resourceType,EstateReportPolicy.TypeColumnWidth} {stockpile.GetResourceAmount(resourceType),EstateReportPolicy.AmountColumnWidth} {usedSpace,EstateReportPolicy.UsedSpaceColumnWidth:P0}");
        }
        
        return report.ToString();
    }
}