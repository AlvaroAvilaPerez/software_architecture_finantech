namespace FinanTech.DTOs
{
    public class ClientDto
    {
        public string FullName { get; set; } = string.Empty;

        public string AccountNumber { get; set; } = string.Empty;

        public string BankName { get; set; } = string.Empty;

        public List<TransactionDto> Transactions { get; set; } = new();
    }
}
