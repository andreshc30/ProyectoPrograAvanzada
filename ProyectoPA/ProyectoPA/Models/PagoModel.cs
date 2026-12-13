using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoPA.Models
{
    public class PagoModel
    {
      
        public int IdDiseno { get; set; }

        public string Detalle { get; set; }

        public string Texto { get; set; }

        public decimal Total { get; set; }

        public int IdUsuario { get; set; }

        public string NombreCompleto { get; set; }

   
        public int? IdDireccion { get; set; }

        public string Provincia { get; set; }

        public string Canton { get; set; }

        public string Distrito { get; set; }

        public string OtrosDetalles { get; set; }

        public bool DireccionCompleta { get; set; }

        [Required(ErrorMessage = "Seleccione un método de pago.")]
        public int? IdMetodoPago { get; set; }

        public List<SelectListItem> MetodosPago { get; set; }

        public PagoModel()
        {
            MetodosPago = new List<SelectListItem>();
        }
    }
}
