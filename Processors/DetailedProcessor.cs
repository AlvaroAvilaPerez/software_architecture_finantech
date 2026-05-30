using FinanTech.Interfaces;
using FinanTech.Models;

namespace FinanTech.Processors
{
    public class DetailedProcessor : IReportProcessor
    {
        public void Process(FinancialReport report)
        {
            report.Content += "\n[DETAILED MODE APPLIED]";
        }
    }
}
