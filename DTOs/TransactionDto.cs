namespace FinanTech.DTOs
{
    public class TransactionDto
    {
        public string Date { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Type { get; set; } = string.Empty;
    }
}
