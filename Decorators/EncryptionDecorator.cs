using FinanTech.Interfaces;
using FinanTech.Models;
using System.Text;

namespace FinanTech.Decorators
{
    public class EncryptionDecorator : IReportDecorator
    {
        public void Apply(FinancialReport report)
        {
            var bytes = Encoding.UTF8.GetBytes(report.Content);
            report.Content = Convert.ToBase64String(bytes);
        }
    }
}
