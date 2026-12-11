using System;

namespace ProyectoPA.Models
{
    public class VentaModel
    {
        public int Id { get; set; }
        public int Factura { get; set; }
        public int MetodoPago { get; set; }
        public string NombreMetodoPago { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public int IdEstado { get; set; }
    }
}