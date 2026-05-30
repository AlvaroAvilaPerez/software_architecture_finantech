using FinanTech.Models;

namespace FinanTech.Interfaces
{
    public interface IReportGenerator
    {
        void Generate(FinancialReport report);
    }
}
