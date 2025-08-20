using EntityFrameworkMvc.Model;

namespace EntityFrameworkMvc.Dtos
{
    public class StoreDto
    {
        public int Id { get; set; }

        public int Stock { get; set; }

        public int LibroId { get; set; }

        public int SucursalId { get; set; }

        public virtual Subsidiary? Sucursal { get; set; }

        public virtual Book? Libro { get; set; }
    }
}
