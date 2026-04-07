using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Commons;
using WebApplication2.Entities;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly LibreriaContext _context;

        public ClienteController(LibreriaContext context)
        {
            _context = context;
        }

        // GET: api/Cliente
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return Ok(new ApiResponse<List<ClienteEntity>>(true, "Clientes obtenidos", clientes));
        }

        // GET: api/Cliente/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
                return NotFound(new ApiResponse<string>(false, "Cliente no encontrado", null));

            return Ok(new ApiResponse<ClienteEntity>(true, "Cliente encontrado", cliente));
        }

        // POST: api/Cliente
        [HttpPost]
        public async Task<IActionResult> Create(ClienteEntity cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<ClienteEntity>(true, "Cliente creado", cliente));
        }

        // PUT: api/Cliente/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ClienteEntity cliente)
        {
            var existing = await _context.Clientes.FindAsync(id);
            if (existing == null)
                return NotFound(new ApiResponse<string>(false, "Cliente no encontrado", null));

            existing.Nombre = cliente.Nombre;
            existing.DNI = cliente.DNI;
            existing.Correo = cliente.Correo;
            existing.Contraseña = cliente.Contraseña;
            existing.Activo = cliente.Activo;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<ClienteEntity>(true, "Cliente actualizado", existing));
        }

        // DELETE: api/Cliente/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
                return NotFound(new ApiResponse<string>(false, "Cliente no encontrado", null));

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<string>(true, "Cliente eliminado", null));
        }
    }
}