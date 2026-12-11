using System.ComponentModel.DataAnnotations;
namespace ProyectoPA.Models
{
    public class CategoriaModel
    {
        public int Id { get; set; }
        [Required][StringLength(50)] public string Nombre { get; set; }
        [StringLength(200)] public string Descripcion { get; set; }
        [Range(1, 2)] public int IdEstado { get; set; } = 1;
    }
}
