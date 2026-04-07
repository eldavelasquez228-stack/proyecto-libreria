using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Commons;
using WebApplication2.Entities;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedorController : ControllerBase
    {
        private readonly LibreriaContext _context;

        public ProveedorController(LibreriaContext context)
        {
            _context = context;
        }

        // GET: api/Proveedor
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var proveedores = await _context.Proveedores.ToListAsync();
            return Ok(new ApiResponse<List<ProveedorEntity>>(true, "Proveedores obtenidos", proveedores));
        }

        // GET: api/Proveedor/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null)
                return NotFound(new ApiResponse<string>(false, "Proveedor no encontrado", null));

            return Ok(new ApiResponse<ProveedorEntity>(true, "Proveedor encontrado", proveedor));
        }

        // POST: api/Proveedor
        [HttpPost]
        public async Task<IActionResult> Create(ProveedorEntity proveedor)
        {
            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<ProveedorEntity>(true, "Proveedor creado", proveedor));
        }

        // PUT: api/Proveedor/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProveedorEntity proveedor)
        {
            var existing = await _context.Proveedores.FindAsync(id);
            if (existing == null)
                return NotFound(new ApiResponse<string>(false, "Proveedor no encontrado", null));

            existing.Nombre = proveedor.Nombre;
            existing.Telefono = proveedor.Telefono;
            existing.Correo = proveedor.Correo;
            existing.Activo = proveedor.Activo;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<ProveedorEntity>(true, "Proveedor actualizado", existing));
        }

        // DELETE: api/Proveedor/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null)
                return NotFound(new ApiResponse<string>(false, "Proveedor no encontrado", null));

            _context.Proveedores.Remove(proveedor);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<string>(true, "Proveedor eliminado", null));
        }
    }
}