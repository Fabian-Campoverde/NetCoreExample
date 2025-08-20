namespace EntityFrameworkMvc.Model
{
    public class Store
    {
        public int Id { get; set; }

        public int Stock {  get; set; }

        public int LibroId { get; set; }

        public int SucursalId { get; set; }

        // foreigns
        public virtual Subsidiary? Sucursal { get; set; }

        public virtual Book? Libro { get; set; }



    }
}
