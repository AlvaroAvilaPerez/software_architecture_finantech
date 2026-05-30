using FinanTech.Models;

namespace FinanTech.Interfaces
{
    public interface IReportDecorator
    {
        void Apply(FinancialReport report);
    }
}
