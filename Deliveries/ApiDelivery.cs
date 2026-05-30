using FinanTech.Interfaces;

namespace FinanTech.Deliveries
{
    public class ApiDelivery : IReportDelivery
    {
        public void Deliver(string filePath)
        {
            Console.WriteLine($"Sending report via API: {filePath}");
        }
    }
}
