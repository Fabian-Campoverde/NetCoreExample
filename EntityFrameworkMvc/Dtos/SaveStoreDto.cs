using EntityFrameworkMvc.Model;

namespace EntityFrameworkMvc.Dtos
{
    public class SaveStoreDto
    {
        public int? Id { get; set; }

        public int? Stock { get; set; }

        public int? LibroId { get; set; }

        public int? SucursalId { get; set; }

    }
}
