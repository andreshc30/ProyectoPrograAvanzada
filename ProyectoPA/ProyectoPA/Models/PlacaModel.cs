using System.ComponentModel.DataAnnotations;
namespace ProyectoPA.Models
{
    public class PlacaModel
    {
        public int Id { get; set; }
        [Required][StringLength(50)] public string Nombre { get; set; }
        [StringLength(200)] public string Descripcion { get; set; }
        [StringLength(50)] public string Material { get; set; }
        public int? Tamano { get; set; }
        [Range(0.0, 99999999.99,
          ErrorMessage = "Ingrese un precio válido.")]
        public decimal Precio { get; set; }
        public string ImagenNombre { get; set; }
        public bool Disponible { get; set; }
        [Range(1, int.MaxValue)] public int IdCategoria { get; set; }
        [Range(1, 2)] public int IdEstado { get; set; } = 1;
    }
}
