using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Commons;
using WebApplication2.Entities;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibroController : ControllerBase
    {
        private readonly LibreriaContext _context;

        public LibroController(LibreriaContext context)
        {
            _context = context;
        }

        // GET: api/Libro
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var libros = await _context.Libros
                .Include(l => l.Categoria)
                .Include(l => l.Proveedor)
                .ToListAsync();
            return Ok(new ApiResponse<List<LibroEntity>>(true, "Libros obtenidos", libros));
        }

        // GET: api/Libro/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var libro = await _context.Libros
                .Include(l => l.Categoria)
                .Include(l => l.Proveedor)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (libro == null)
                return NotFound(new ApiResponse<string>(false, "Libro no encontrado", null));

            return Ok(new ApiResponse<LibroEntity>(true, "Libro encontrado", libro));
        }

        // POST: api/Libro
        [HttpPost]
        public async Task<IActionResult> Create(LibroEntity libro)
        {
            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<LibroEntity>(true, "Libro creado", libro));
        }

        // PUT: api/Libro/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LibroEntity libro)
        {
            var existing = await _context.Libros.FindAsync(id);
            if (existing == null)
                return NotFound(new ApiResponse<string>(false, "Libro no encontrado", null));

            existing.Titulo = libro.Titulo;
            existing.Autor = libro.Autor;
            existing.Precio = libro.Precio;
            existing.Stock = libro.Stock;
            existing.CategoriaId = libro.CategoriaId;
            existing.ProveedorId = libro.ProveedorId;
            existing.Activo = libro.Activo;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<LibroEntity>(true, "Libro actualizado", existing));
        }

        // DELETE: api/Libro/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null)
                return NotFound(new ApiResponse<string>(false, "Libro no encontrado", null));

            _context.Libros.Remove(libro);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<string>(true, "Libro eliminado", null));
        }
    }
}