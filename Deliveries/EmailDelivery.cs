using FinanTech.Interfaces;

namespace FinanTech.Deliveries
{
    public class EmailDelivery : IReportDelivery
    {
        public void Deliver(string filePath)
        {
            Console.WriteLine($"Sending report by EMAIL: {filePath}");
        }
    }
}
