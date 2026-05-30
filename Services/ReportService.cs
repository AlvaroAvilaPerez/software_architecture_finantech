using FinanTech.Interfaces;
using FinanTech.Models;

namespace FinanTech.Services
{
    public class ReportService
    {
        private readonly IReportProcessor _processor;
        private readonly IReportGenerator _generator;
        private readonly IReportDelivery _delivery;

        public ReportService(
            IReportProcessor processor,
            IReportGenerator generator,
            IReportDelivery delivery)
        {
            _processor = processor;
            _generator = generator;
            _delivery = delivery;
        }

        public void ExecuteReport(FinancialReport report)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("STARTING REPORT EXECUTION");
            Console.WriteLine("====================================");

            _processor.Process(report);

            _generator.Generate(report);

            _delivery.Deliver(report.FilePath);

            Console.WriteLine("====================================");
            Console.WriteLine("REPORT COMPLETED");
            Console.WriteLine("====================================");
        }
    }
}
