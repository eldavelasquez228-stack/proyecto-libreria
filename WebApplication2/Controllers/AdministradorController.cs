using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Commons;
using WebApplication2.Entities;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdministradorController : ControllerBase
    {
        private readonly LibreriaContext _context;

        public AdministradorController(LibreriaContext context)
        {
            _context = context;
        }

        // GET: api/Administrador
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var administradores = await _context.Administradores.ToListAsync();
            return Ok(new ApiResponse<List<AdministradorEntity>>(true, "Administradores obtenidos", administradores));
        }

        // GET: api/Administrador/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var administrador = await _context.Administradores.FindAsync(id);
            if (administrador == null)
                return NotFound(new ApiResponse<string>(false, "Administrador no encontrado", null));

            return Ok(new ApiResponse<AdministradorEntity>(true, "Administrador encontrado", administrador));
        }

        // POST: api/Administrador
        [HttpPost]
        public async Task<IActionResult> Create(AdministradorEntity administrador)
        {
            _context.Administradores.Add(administrador);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<AdministradorEntity>(true, "Administrador creado", administrador));
        }

        // PUT: api/Administrador/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AdministradorEntity administrador)
        {
            var existing = await _context.Administradores.FindAsync(id);
            if (existing == null)
                return NotFound(new ApiResponse<string>(false, "Administrador no encontrado", null));

            existing.Nombre = administrador.Nombre;
            existing.Contraseña = administrador.Contraseña;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<AdministradorEntity>(true, "Administrador actualizado", existing));
        }

        // DELETE: api/Administrador/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var administrador = await _context.Administradores.FindAsync(id);
            if (administrador == null)
                return NotFound(new ApiResponse<string>(false, "Administrador no encontrado", null));

            _context.Administradores.Remove(administrador);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<string>(true, "Administrador eliminado", null));
        }
    }
}