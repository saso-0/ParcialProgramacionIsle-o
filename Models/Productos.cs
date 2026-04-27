namespace ParcialProgramacionIsleño.Models
{
    public class Productos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Precio { get; set; }
        public string Marca { get; set; }
        public bool favorito { get; set; }

        public int CategoriasId { get; set; }
        public Categorias? Categoria {  get; set; }
    }
}
