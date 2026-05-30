using System.IO;
using FinanTech.Models;
using FinanTech.Interfaces;

namespace FinanTech.Generators
{
    public class PdfReportGenerator : IReportGenerator
    {
        public void Generate(FinancialReport report)
        {
            // 🔥 sube 2 niveles desde bin/Debug/net8.0
            var basePath = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
            );

            var reportsFolder = Path.Combine(basePath, "Reports");

            Directory.CreateDirectory(reportsFolder);

            var filePath = Path.Combine(reportsFolder, "report.pdf");

            File.WriteAllText(filePath, report.Content);

            report.FilePath = filePath;
        }
    }
}