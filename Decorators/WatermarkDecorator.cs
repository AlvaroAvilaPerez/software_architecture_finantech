using FinanTech.Interfaces;
using FinanTech.Models;

namespace FinanTech.Decorators
{
    public class WatermarkDecorator : IReportDecorator
    {
        public void Apply(FinancialReport report)
        {
            report.Content += "\n--- CONFIDENTIAL ---";
        }
    }
}
