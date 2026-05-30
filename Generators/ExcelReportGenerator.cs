using FinanTech.Interfaces;
using FinanTech.Models;

namespace FinanTech.Generators
{
    public class ExcelReportGenerator : IReportGenerator
    {
        public void Generate(FinancialReport report)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("Generating Excel Report...");
            Console.WriteLine("====================================");

            Console.WriteLine(report.Content);

            Console.WriteLine("Excel report generated successfully.");
        }
    }
}
