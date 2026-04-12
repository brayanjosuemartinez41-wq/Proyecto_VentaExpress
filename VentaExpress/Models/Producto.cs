namespace VentaExpress.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(100)]
        public string Nombre { get; set; }

        [System.ComponentModel.DataAnnotations.StringLength(500)]
        public string Descripcion { get; set; }

        [System.ComponentModel.DataAnnotations.StringLength(100)]
        public string Categoria { get; set; }

        [System.ComponentModel.DataAnnotations.Range(0, double.MaxValue)]
        public double Precio { get; set; }

        [System.ComponentModel.DataAnnotations.Range(0, int.MaxValue)]
        public int Cantidad { get; set; }

        public double Subtotal => Precio * Cantidad;
    }
}