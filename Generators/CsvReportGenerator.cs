using FinanTech.Interfaces;
using FinanTech.Models;

namespace FinanTech.Generators
{
    public class CsvReportGenerator : IReportGenerator
    {
        public void Generate(FinancialReport report)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("Generating CSV Report...");
            Console.WriteLine("====================================");

            Console.WriteLine(report.Content);

            Console.WriteLine("CSV report generated successfully.");
        }
    }
}
