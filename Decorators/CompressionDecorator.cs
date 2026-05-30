using FinanTech.Interfaces;
using FinanTech.Models;

namespace FinanTech.Decorators
{
    public class CompressionDecorator : IReportDecorator
    {
        public void Apply(FinancialReport report)
        {
            report.Content = "[COMPRESSED]" + report.Content;
        }
    }
}
