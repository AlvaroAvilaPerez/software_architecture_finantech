
using FinanTech.Generators;
using FinanTech.Mappers;
using FinanTech.Models;
using FinanTech.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace FinanTech.FinanTech.Tests.Generators
{
    public class PdfReportGeneratorTests
    {
        [Fact]
        public void Should_Create_Pdf_File()
        {
            var generator = new PdfReportGenerator();

            var report = new FinancialReport
            {
                Content = "TEST REPORT"
            };

            generator.Generate(report);

            Assert.True(File.Exists(report.FilePath));
        }               
    }
}
