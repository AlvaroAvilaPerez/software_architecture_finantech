using FinanTech.Interfaces;
using FinanTech.Models;

namespace FinanTech.Decorators
{
    public class HeaderDecorator : IReportDecorator
    {
        public void Apply(FinancialReport report)
        {
            report.Content = "=== FINANTECH HEADER ===\n" + report.Content;
        }
    }
}
