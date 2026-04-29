using MiniERP.Models;
namespace MiniErpApi.Models
{
    public class SalesOrder
    {
        public int Id { get; set; }
        public required string OrderCode { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Rejected
        public List<SalesOrderItem> Items { get; set; } = new();
    }
}