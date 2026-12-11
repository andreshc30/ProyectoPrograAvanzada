using System.ComponentModel.DataAnnotations;
namespace ProyectoPA.Models
{
    public class MaterialModel
    {
        public int Id { get; set; }
        [Required][StringLength(50)] public string Nombre { get; set; }
        [Range(0.0, 99999999.99,
           ErrorMessage = "Ingrese un precio válido.")]
        public decimal Precio { get; set; }
        [Range(1, 2)] public int IdEstado { get; set; } = 1;
    }
}
