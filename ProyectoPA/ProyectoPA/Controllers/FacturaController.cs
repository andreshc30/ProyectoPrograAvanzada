using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ProyectoPA.EF;
using ProyectoPA.Models;
using ProyectoPA.Services;

namespace ProyectoPA.Controllers
{
    public class FacturaController : Controller
    {
        private readonly ImpuestoService impuestoService =
            new ImpuestoService();

        #region Consultar Factura

        [HttpGet]
        public ActionResult ConsultarFactura(int idDiseno)
        {
            try
            {
                using (var context = new FIDE_DBEntities())
                {
                    var datos = context.SP_CONSULTAR_CARRITO()
                        .Where(x => x.ID_DISENO == idDiseno)
                        .FirstOrDefault();

                    if (datos == null)
                    {
                        ViewBag.Message =
                            "No se encontró la factura.";

                        return View();
                    }

              
                    ViewBag.IdDiseno = idDiseno;

         
                    decimal subtotal =
                        datos.PRECIO_MATERIAL +
                        datos.PRECIO_TAMANO;

                    decimal iva =
                        impuestoService.CalcularIVA(subtotal);

              
                    decimal total = subtotal + iva;

                    FacturaModel factura = new FacturaModel
                    {
                        FechaEmision = DateTime.Now,

                        Detalle = "Placa Personalizada",

                        Texto = datos.TEXTO,

                        Total = total
                    };

                    return View(factura);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;

                return View();
            }
        }

        #endregion
    }
}