namespace WebApplication2.Entities
{
    public class VentaEntity
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int LibroId { get; set; }

        // Navegación
        public ClienteEntity Cliente { get; set; }
        public LibroEntity Libro { get; set; }
    }
}