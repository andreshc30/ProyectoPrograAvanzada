using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ProyectoPA.EF;
using ProyectoPA.Models;
using ProyectoPA.Services;

namespace ProyectoPA.Controllers
{
    public class CarritoController : Controller
    {
        private readonly ImpuestoService impuestoService =
            new ImpuestoService();

        #region Consultar Carrito

        [HttpGet]
        public ActionResult ConsultarCarrito()
        {
            try
            {
                using (var context = new FIDE_DBEntities())
                {
                    var datos = context.SP_CONSULTAR_CARRITO()
                        .ToList();

                    var modelo = datos.Select(x =>
                    {
                        decimal subtotal =
                            x.PRECIO_MATERIAL +
                            x.PRECIO_TAMANO;

                        decimal iva =
                            impuestoService.CalcularIVA(subtotal);

                        decimal total =
                            subtotal + iva;

                        return new CarritoModel
                        {
                            IdDiseno = x.ID_DISENO,
                            Imagen = x.IMAGEN,
                            Texto = x.TEXTO,

                            Material = x.MATERIAL,
                            PrecioMaterial = x.PRECIO_MATERIAL,

                            Tamano = x.TAMANO,
                            PrecioTamano = x.PRECIO_TAMANO,

                            Subtotal = subtotal,
                            IVA = iva,
                            Total = total
                        };

                    }).ToList();

                    return View(modelo);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message =
                    "Ocurrió un error al consultar el carrito.";

                return View(new List<CarritoModel>());
            }
        }

        #endregion

        #region Eliminar Diseño

        [HttpGet]
        public ActionResult EliminarDiseno(int id)
        {
            try
            {
                using (var context = new FIDE_DBEntities())
                {
                    var diseno = context.FIDE_DISENO_TB
                        .FirstOrDefault(x => x.ID_DISENO == id);

                    if (diseno != null)
                    {
                        context.FIDE_DISENO_TB.Remove(diseno);
                        context.SaveChanges();
                    }
                }

                return RedirectToAction(
                    "ConsultarCarrito",
                    "Carrito"
                );
            }
            catch (Exception ex)
            {
                TempData["ErrorCarrito"] =
                    "No fue posible eliminar el diseño.";

                return RedirectToAction(
                    "ConsultarCarrito",
                    "Carrito"
                );
            }
        }

        #endregion

        #region Facturar Pedido

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FacturarPedido()
        {
            try
            {
                using (var context = new FIDE_DBEntities())
                {
                    var diseno = context.SP_CONSULTAR_CARRITO()
                        .FirstOrDefault();

                    if (diseno == null)
                    {
                        TempData["ErrorCarrito"] =
                            "No existen diseños para facturar.";

                        return RedirectToAction(
                            "ConsultarCarrito",
                            "Carrito"
                        );
                    }

                    decimal subtotal =
                        diseno.PRECIO_MATERIAL +
                        diseno.PRECIO_TAMANO;

                    decimal iva =
                        impuestoService.CalcularIVA(subtotal);

                    decimal total =
                        subtotal + iva;

                    var resultado = context.SP_REGISTRAR_FACTURA(
                        "Placa Personalizada",
                        subtotal,
                        iva,
                        total,
                        diseno.ID_DISENO
                    ).FirstOrDefault();

                    if (resultado == null)
                    {
                        TempData["ErrorCarrito"] =
                            "No fue posible registrar la factura.";

                        return RedirectToAction(
                            "ConsultarCarrito",
                            "Carrito"
                        );
                    }

                    return RedirectToAction(
                        "ConsultarFactura",
                        "Factura",
                        new
                        {
                            id = Convert.ToInt32(resultado)
                        }
                    );
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorCarrito"] =
                    "Ocurrió un error al facturar el pedido.";

                return RedirectToAction(
                    "ConsultarCarrito",
                    "Carrito"
                );
            }
        }
        #endregion
    }
}
