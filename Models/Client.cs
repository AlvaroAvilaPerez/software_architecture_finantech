namespace FinanTech.Models
{
    public class Client
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string AccountNumber { get; set; } = string.Empty;

        public string BankName { get; set; } = string.Empty;

        public List<Transaction> Transactions { get; set; } = new();
    }
}
