using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using InsuranceProductManager.Models;
using InsuranceProductManager.Data;

namespace InsuranceProductManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsuranceProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InsuranceProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/InsuranceProducts?page=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
            {
                return BadRequest("ページ番号とページサイズは1以上で指定してください。");
            }

            var totalItems = await _context.Products.CountAsync();
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)pageSize);

            var products = await _context.Products
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                totalItems,
                totalPages,
                currentPage = page,
                pageSize,
                items = products
            });
        }

        // POST: api/InsuranceProducts
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, product);
        }
    }
}