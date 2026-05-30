namespace FinanTech.Models
{
    public class FinancialReport
    {
        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime GeneratedDate { get; set; }

        public string GeneratedBy { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;
    }
}
