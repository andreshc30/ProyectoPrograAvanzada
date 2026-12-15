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
    public class PagoController : Controller
    {
        private readonly ImpuestoService impuestoService =
            new ImpuestoService();

        #region Registrar Pago

        [HttpGet]
        public ActionResult RegistrarPago(int idDiseno)
        {
            try
            {
                if (Session["IdUsuario"] == null)
                {
                    return RedirectToAction("Login", "Home");
                }

                int idUsuario =
                    Convert.ToInt32(Session["IdUsuario"]);

                PagoModel model = new PagoModel();

                using (var context = new FIDE_DBEntities())
                {

                    var diseno = context.SP_CONSULTAR_CARRITO()
                        .FirstOrDefault(x => x.ID_DISENO == idDiseno);

                    if (diseno == null)
                    {
                        ViewBag.Message =
                            "No se encontró información del pedido.";

                        return View(model);
                    }


                    decimal subtotal =
                        diseno.PRECIO_MATERIAL +
                        diseno.PRECIO_TAMANO;

                    model.IdDiseno = diseno.ID_DISENO;
                    model.Detalle = "Placa Personalizada";
                    model.Texto = diseno.TEXTO;

                    model.Total =
                        impuestoService.CalcularTotal(subtotal);

                    model.IdUsuario = idUsuario;


                    var direccion =
                        context.SP_CONSULTAR_DIRECCION_USUARIO(idUsuario)
                        .FirstOrDefault();

                    if (direccion != null)
                    {
                        model.NombreCompleto =
                            string.Join(" ", new[]
                            {
                                direccion.NOMBRE,
                                direccion.PRIMER_APELLIDO,
                                direccion.SEGUNDO_APELLIDO
                            }.Where(x =>
                                !string.IsNullOrWhiteSpace(x)));

                        model.IdDireccion = direccion.ID_DIRECCION;
                        model.Provincia = direccion.PROVINCIA;
                        model.Canton = direccion.CANTON;
                        model.Distrito = direccion.DISTRITO;
                        model.OtrosDetalles =
                            direccion.OTROS_DETALLES;

                        model.DireccionCompleta =
                            !string.IsNullOrWhiteSpace(model.Provincia)
                            && !string.IsNullOrWhiteSpace(model.Canton)
                            && !string.IsNullOrWhiteSpace(model.Distrito)
                            && !string.IsNullOrWhiteSpace(model.OtrosDetalles);
                    }


                    model.MetodosPago =
                        context.SP_CONSULTAR_METODOS_PAGO()
                        .Select(x => new SelectListItem
                        {
                            Value = x.ID_METODO_PAGO.ToString(),
                            Text = x.NOMBRE
                        }).ToList();
                }

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Message =
                    "Ocurrió un error al consultar la información del pago.";

                return View(new PagoModel());
            }
        }

        #endregion

        #region Confirmar Pago

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmarPago(PagoModel model)
        {
            try
            {
                if (Session["IdUsuario"] == null)
                {
                    return RedirectToAction("Login", "Home");
                }

                if (!ModelState.IsValid)
                {
                    TempData["ErrorPago"] =
                        "Debe seleccionar un método de pago.";

                    return RedirectToAction(
                        "RegistrarPago",
                        "Pago",
                        new { idDiseno = model.IdDiseno }
                    );
                }

                using (var context = new FIDE_DBEntities())
                {
                    int idUsuario =
                        Convert.ToInt32(Session["IdUsuario"]);

                  
                    var direccion =
                        context.SP_CONSULTAR_DIRECCION_USUARIO(idUsuario)
                        .FirstOrDefault();

                    bool direccionCompleta =
                        direccion != null
                        && !string.IsNullOrWhiteSpace(direccion.PROVINCIA)
                        && !string.IsNullOrWhiteSpace(direccion.CANTON)
                        && !string.IsNullOrWhiteSpace(direccion.DISTRITO)
                        && !string.IsNullOrWhiteSpace(direccion.OTROS_DETALLES);

                    if (!direccionCompleta)
                    {
                        TempData["ErrorPago"] =
                            "Debe completar su dirección antes de confirmar.";

                        return RedirectToAction(
                            "RegistrarPago",
                            "Pago",
                            new { idDiseno = model.IdDiseno }
                        );
                    }

                  
                    bool metodoValido =
                        context.SP_CONSULTAR_METODOS_PAGO()
                        .Any(x => x.ID_METODO_PAGO == model.IdMetodoPago);

                    if (!metodoValido)
                    {
                        TempData["ErrorPago"] =
                            "Seleccione un método de pago válido.";

                        return RedirectToAction(
                            "RegistrarPago",
                            "Pago",
                            new { idDiseno = model.IdDiseno }
                        );
                    }

                    var diseno = context.SP_CONSULTAR_CARRITO()
                        .FirstOrDefault(x => x.ID_DISENO == model.IdDiseno);

                    if (diseno == null)
                    {
                        TempData["ErrorPago"] =
                            "No se encontró el diseño seleccionado.";

                        return RedirectToAction(
                            "RegistrarPago",
                            "Pago",
                            new { idDiseno = model.IdDiseno }
                        );
                    }

                   
                    decimal subtotal =
                        diseno.PRECIO_MATERIAL +
                        diseno.PRECIO_TAMANO;

                    decimal iva =
                        impuestoService.CalcularIVA(subtotal);

                    decimal total = subtotal + iva;

                    using (var transaccion =
                        context.Database.BeginTransaction())
                    {
                        try
                        {
                            var resultadoFactura =
                                context.SP_REGISTRAR_FACTURA(
                                    "Placa Personalizada",
                                    subtotal,
                                    iva,
                                    total,
                                    diseno.ID_DISENO
                                ).FirstOrDefault();

                            if (resultadoFactura == null)
                            {
                                throw new Exception(
                                    "No se pudo registrar la factura.");
                            }

                            int idFactura =
                                Convert.ToInt32(resultadoFactura);

                            var resultadoPago =
                                context.SP_REGISTRAR_PAGO(
                                    idFactura,
                                    model.IdMetodoPago.Value,
                                    total
                                ).FirstOrDefault();

                            if (resultadoPago == null)
                            {
                                throw new Exception(
                                    "No se pudo registrar el pago.");
                            }

                            transaccion.Commit();

                            TempData["ExitoPago"] =
                                "¡Pago registrado correctamente!";

                            return RedirectToAction(
                                "RegistrarPago",
                                "Pago",
                                new { idDiseno = model.IdDiseno }
                            );
                        }
                        catch
                        {
                            transaccion.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorPago"] =
                    "Ocurrió un error al registrar el pago.";

                return RedirectToAction(
                    "RegistrarPago",
                    "Pago",
                    new { idDiseno = model.IdDiseno }
                );
            }
        }

        #endregion
    }
}
