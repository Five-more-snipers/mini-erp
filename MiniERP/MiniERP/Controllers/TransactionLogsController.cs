using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniErpApi.Models;

namespace MiniErpApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionLogsController : ControllerBase
    {
        private readonly ErpContext _context;

        public TransactionLogsController(ErpContext context)
        {
            _context = context;
        }

        // GET: api/TransactionLogs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetLogs()
        {
            // Kita gunakan Join agar bisa menampilkan Nama Produk, bukan cuma ID-nya
            var logs = await _context.TransactionLogs
                .Join(_context.Products,
                      log => log.ProductId,
                      prod => prod.Id,
                      (log, prod) => new {
                          log.Id,
                          ProductName = prod.Name,
                          ProductCode = prod.Code,
                          log.ChangeQty,
                          log.Reference,
                          log.CreatedAt
                      })
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();

            return Ok(logs);
        }
    }
}