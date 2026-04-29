using Microsoft.EntityFrameworkCore;
using MiniERP.Models;

namespace MiniErpApi.Models
{
    public class ErpContext : DbContext
    {
        public ErpContext(DbContextOptions<ErpContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<SalesOrder> SalesOrders { get; set; }
        public DbSet<SalesOrderItem> SalesOrderItems { get; set; }
        public DbSet<TransactionLog> TransactionLogs { get; set; }
    }
}