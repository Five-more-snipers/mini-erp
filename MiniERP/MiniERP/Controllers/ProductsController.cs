using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniErpApi.Models;

namespace MiniERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ErpContext _context;

        public ProductsController(ErpContext context)
        {
            _context = context;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return product;
        }

        // PUT: api/Products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.Id) return BadRequest("ID tidak cocok");

            // Kita hanya mengizinkan edit Code, Name, dan Price. 
            // StockQty tidak boleh diedit di sini (harus lewat Adjustment) agar log tetap akurat.
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null) return NotFound();

            existingProduct.Code = product.Code;
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(e => e.Id == id)) return NotFound();
                else throw;
            }

            return Ok("Data barang berhasil diperbarui");
        }

        // POST: api/Products
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProduct", new { id = product.Id }, product);
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }

        // Taruh di paling bawah file ProductsController.cs
        public class StockAdjustmentRequest
        {
            public int ProductId { get; set; }
            public required string Type { get; set; } // "In" atau "Out"
            public int Qty { get; set; }
            public required string Reason { get; set; } // Alasan (Contoh: "Barang Rusak", "Bonus Supplier")
        }

        // POST: api/Products/Adjust
        [HttpPost("Adjust")]
        public async Task<IActionResult> AdjustStock([FromBody] StockAdjustmentRequest request)
        {
            var product = await _context.Products.FindAsync(request.ProductId);
            if (product == null) return NotFound("Produk tidak ditemukan.");
            if (request.Qty <= 0) return BadRequest("Quantity harus lebih dari 0.");

            // Gunakan Transaction agar update stok dan log sinkron
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                int changeQty = request.Type == "In" ? request.Qty : -request.Qty;

                // Validasi jika Out tapi stok tidak cukup
                if (request.Type == "Out" && product.StockQty < request.Qty)
                {
                    return BadRequest($"Stok tidak cukup untuk dikurangi. Sisa: {product.StockQty}");
                }

                // 1. Update Stok Produk
                product.StockQty += changeQty;

                // 2. Catat ke Transaction Log
                _context.TransactionLogs.Add(new TransactionLog
                {
                    ProductId = product.Id,
                    ChangeQty = changeQty,
                    Reference = $"ADJ-{request.Type.ToUpper()}: {request.Reason}" // Contoh: ADJ-IN: Retur
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok("Stok berhasil disesuaikan.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(ex.Message);
            }
        }
    }
}
