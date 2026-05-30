using FinanTech.Models;

namespace FinanTech.Interfaces
{
    public interface IReportProcessor
    {
        void Process(FinancialReport report);
    }
}
