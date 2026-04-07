using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Commons;
using WebApplication2.Entities;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentaController : ControllerBase
    {
        private readonly LibreriaContext _context;

        public VentaController(LibreriaContext context)
        {
            _context = context;
        }

        // GET: api/Venta
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Libro)
                .ToListAsync();
            return Ok(new ApiResponse<List<VentaEntity>>(true, "Ventas obtenidas", ventas));
        }

        // GET: api/Venta/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Libro)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
                return NotFound(new ApiResponse<string>(false, "Venta no encontrada", null));

            return Ok(new ApiResponse<VentaEntity>(true, "Venta encontrada", venta));
        }

        // POST: api/Venta
        [HttpPost]
        public async Task<IActionResult> Create(VentaEntity venta)
        {
            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<VentaEntity>(true, "Venta creada", venta));
        }

        // DELETE: api/Venta/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null)
                return NotFound(new ApiResponse<string>(false, "Venta no encontrada", null));

            _context.Ventas.Remove(venta);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<string>(true, "Venta eliminada", null));
        }
    }
}