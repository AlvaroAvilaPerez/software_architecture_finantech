using FinanTech.Interfaces;
using FinanTech.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTech.Processors
{
    public class EncryptedProcessor : IReportProcessor
    {
        public void Process(FinancialReport report)
        {
            var bytes = Encoding.UTF8.GetBytes(report.Content);
            report.Content = Convert.ToBase64String(bytes);
        }
    }
}
