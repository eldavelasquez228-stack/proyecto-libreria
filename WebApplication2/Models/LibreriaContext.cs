using Microsoft.EntityFrameworkCore;
using WebApplication2.Entities;

namespace WebApplication2.Models
{
    public class LibreriaContext : DbContext
    {
        public LibreriaContext(DbContextOptions<LibreriaContext> options) : base(options) { }

        public DbSet<CategoriaEntity> Categorias { get; set; }
        public DbSet<ProveedorEntity> Proveedores { get; set; }
        public DbSet<ClienteEntity> Clientes { get; set; }
        public DbSet<LibroEntity> Libros { get; set; }
        public DbSet<AdministradorEntity> Administradores { get; set; }
        public DbSet<VentaEntity> Ventas { get; set; }
    }
}
