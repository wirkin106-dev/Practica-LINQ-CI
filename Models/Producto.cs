namespace Practica_LINQ_CI.Models
{
    /// <summary>
    /// Representa un producto en el inventario.
    /// SRP: Esta clase solo tiene la responsabilidad de modelar los datos de un Producto.
    /// </summary>
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Categoria { get; set; }
        public DateTime FechaCreacion { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Nombre} | ${Precio:F2} | Stock: {Stock} | {Categoria}";
        }
    }
}