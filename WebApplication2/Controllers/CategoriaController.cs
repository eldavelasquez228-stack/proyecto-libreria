using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Commons;
using WebApplication2.Entities;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly LibreriaContext _context;

        public CategoriaController(LibreriaContext context)
        {
            _context = context;
        }

        // GET: api/Categoria
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _context.Categorias.ToListAsync();
            return Ok(new ApiResponse<List<CategoriaEntity>>(true, "Categorias obtenidas", categorias));
        }

        // GET: api/Categoria/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
                return NotFound(new ApiResponse<string>(false, "Categoria no encontrada", null));

            return Ok(new ApiResponse<CategoriaEntity>(true, "Categoria encontrada", categoria));
        }

        // POST: api/Categoria
        [HttpPost]
        public async Task<IActionResult> Create(CategoriaEntity categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<CategoriaEntity>(true, "Categoria creada", categoria));
        }

        // PUT: api/Categoria/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategoriaEntity categoria)
        {
            var existing = await _context.Categorias.FindAsync(id);
            if (existing == null)
                return NotFound(new ApiResponse<string>(false, "Categoria no encontrada", null));

            existing.Nombre = categoria.Nombre;
            existing.Activo = categoria.Activo;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<CategoriaEntity>(true, "Categoria actualizada", existing));
        }

        // DELETE: api/Categoria/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
                return NotFound(new ApiResponse<string>(false, "Categoria no encontrada", null));

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<string>(true, "Categoria eliminada", null));
        }
    }
}