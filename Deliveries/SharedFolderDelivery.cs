using FinanTech.Interfaces;

namespace FinanTech.Deliveries
{
    public class SharedFolderDelivery : IReportDelivery
    {
        public void Deliver(string filePath)
        {
            Console.WriteLine($"Saving report to shared folder: {filePath}");
        }
    }
}
