namespace MiniErpApi.Models
{
    public class TransactionLog
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int ChangeQty { get; set; }
        public required string Reference { get; set; } // Contoh: "SO-001" atau "ADJ-001"
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}