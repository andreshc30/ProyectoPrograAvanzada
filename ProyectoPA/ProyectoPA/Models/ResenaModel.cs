using System;

namespace ProyectoPA.Models
{
    public class ResenaModel
    {
        public int Id { get; set; }
        public int Usuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Comentario { get; set; }
        public DateTime Fecha { get; set; }
        public int Satisfaccion { get; set; }
        public int IdEstado { get; set; }
    }
}