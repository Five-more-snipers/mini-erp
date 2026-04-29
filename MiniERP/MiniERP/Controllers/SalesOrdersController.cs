using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniErpApi.Models;

namespace MiniErpApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesOrdersController : ControllerBase
    {
        private readonly ErpContext _context;

        public SalesOrdersController(ErpContext context)
        {
            _context = context;
        }

        // 1. Ambil semua Order (untuk daftar di Vue nanti)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalesOrder>>> GetOrders()
        {
            return await _context.SalesOrders.Include(o => o.Items).ToListAsync();
        }

        // 2. Buat Sales Order Baru (Dengan Auto Code)
        [HttpPost]
        public async Task<ActionResult<SalesOrder>> CreateOrder(SalesOrder order)
        {
            // BARIS INI YANG PALING PENTING: Menimpa kata "AUTO" dari Vue
            order.OrderCode = $"SO-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmss}";

            _context.SalesOrders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrders), new { id = order.Id }, order);
        }

        // 3. LOGIKA INTI: Konfirmasi Order & Potong Stok
        [HttpPost("Confirm/{id}")]
        public async Task<IActionResult> ConfirmOrder(int id)
        {
            var order = await _context.SalesOrders.Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound("Order tidak ditemukan");
            if (order.Status != "Pending") return BadRequest("Hanya order Pending yang bisa dikonfirmasi");

            // Menggunakan Database Transaction agar data konsisten
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                foreach (var item in order.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);

                    if (product == null) throw new Exception($"Produk {item.ProductId} tidak ada");
                    if (product.StockQty < item.Quantity)
                        throw new Exception($"Stok {product.Name} tidak cukup! (Sisa: {product.StockQty})");

                    // Potong Stok
                    product.StockQty -= item.Quantity;

                    // Catat Log
                    _context.TransactionLogs.Add(new TransactionLog
                    {
                        ProductId = product.Id,
                        ChangeQty = -item.Quantity,
                        Reference = $"SO-{order.OrderCode}"
                    });
                }

                order.Status = "Confirmed";
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok("Order Berhasil Dikonfirmasi & Stok Terpotong");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(ex.Message);
            }
        }

        // 4. LOGIKA TOLAK: Ubah status menjadi Rejected tanpa memotong stok
        [HttpPost("Reject/{id}")]
        public async Task<IActionResult> RejectOrder(int id)
        {
            var order = await _context.SalesOrders.FindAsync(id);

            if (order == null) return NotFound("Order tidak ditemukan");
            if (order.Status != "Pending") return BadRequest("Hanya order Pending yang bisa ditolak");

            order.Status = "Rejected";

            await _context.SaveChangesAsync();

            return Ok("Order berhasil ditolak/dibatalkan.");
        }
    }
}