using ProyectoPA.EF;
using ProyectoPA.Models;
using ProyectoPA.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ProyectoPA.Controllers
{
    public class PerfilController : Controller
    {
        UsuarioService usuarioService = new UsuarioService();


        #region Editar Datos Personales

        [HttpGet]
        public ActionResult EditarDatos()
        {
            var idUsuario = Session["IdUsuario"] as int?;

            try
            {
                using (var context = new FIDE_DBEntities())
                {
                    var response = context.FIDE_USUARIO_TB
                        .Where(x => x.ID_USUARIO == idUsuario.Value)
                        .Select(x => new UsuarioModel
                        {
                            IdUsuario = x.ID_USUARIO,
                            Cedula = x.CEDULA,
                            Nombre = x.NOMBRE,
                            PrimerApellido = x.PRIMER_APELLIDO,
                            SegundoApellido = x.SEGUNDO_APELLIDO
                        })
                        .FirstOrDefault();

                    if (response != null)
                        return View(response);
                }
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Se presentó un error, consulte con el administrador.";
            }
            return View();
        }


        [HttpPost]
        public ActionResult EditarDatos(UsuarioModel model)
        {
            var idUsuario = Session["IdUsuario"] as int?;
            try
            {
                using (var context = new FIDE_DBEntities())
                {
                    var usuarioActual = context.FIDE_USUARIO_TB
                        .Where(x => x.ID_USUARIO == idUsuario.Value)
                        .Select(x => new
                        {
                        x.CEDULA,
                        x.NOMBRE,
                        x.PRIMER_APELLIDO,
                        x.SEGUNDO_APELLIDO,
                        x.PERFIL_URL
                        }).FirstOrDefault();

                    if (usuarioActual != null)
                    {
                        if (string.IsNullOrWhiteSpace(model.Cedula)) model.Cedula = usuarioActual.CEDULA;
                        if (string.IsNullOrWhiteSpace(model.Nombre)) model.Nombre = usuarioActual.NOMBRE;
                        if (string.IsNullOrWhiteSpace(model.PrimerApellido)) model.PrimerApellido = usuarioActual.PRIMER_APELLIDO;
                        if (string.IsNullOrWhiteSpace(model.SegundoApellido)) model.SegundoApellido = usuarioActual.SEGUNDO_APELLIDO;
                    }

                    var response = context.SP_CAMBIAR_DATOS_PERSONALES(model.IdUsuario, model.Nombre, model.PrimerApellido, model.SegundoApellido);

                    if (response > 0)
                    {
                        ViewBag.Message = "Se actualizó su perfil con éxito.";
                        return RedirectToAction("Index", "Perfil");
                    }
                }

                ViewBag.Message = "No se guardó su perfil, consulte con el administrador o inténtelo de nuevo.";
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Se presentó un error, consulte con el administrador.";
            }

            return View();
        }

        #endregion

        #region Editar Dirección

        [HttpGet]
        public ActionResult EditarDireccion()
        {
            var idUsuario = Session["IdUsuario"] as int?;
            try
            {
                using (var context = new FIDE_DBEntities())
                {
                    ViewBag.Provincias = context.FIDE_PROVINCIA_TB
                        .OrderBy(p => p.NOMBRE)
                        .ToList();

                    ViewBag.Cantones = context.FIDE_CANTON_TB
                        .OrderBy(c => c.NOMBRE)
                        .ToList();

                    ViewBag.Distritos = context.FIDE_DISTRITO_TB
                        .OrderBy(d => d.NOMBRE)
                        .ToList();

                    var response = context.FIDE_USUARIO_TB
                        .Where(x => x.ID_USUARIO == idUsuario.Value)
                        .Select(x => new UsuarioModel
                        {
                            IdUsuario = x.ID_USUARIO,
                            IdProvincia = x.FIDE_DIRECCION_TB != null ? x.FIDE_DIRECCION_TB.ID_PROVINCIA : 0,
                            IdCanton = x.FIDE_DIRECCION_TB != null ? x.FIDE_DIRECCION_TB.ID_CANTON : 0,
                            IdDistrito = x.FIDE_DIRECCION_TB != null ? x.FIDE_DIRECCION_TB.ID_DISTRITO : 0,
                            OtrosDetalles = x.FIDE_DIRECCION_TB != null ? x.FIDE_DIRECCION_TB.OTROS_DETALLES : null
                        }).FirstOrDefault();

                    return View(response);
                }
            }
            catch (Exception)
            {
                ViewBag.Message = "Se presentó un error, consulte con el administrador.";
            }
            return RedirectToAction("Index", "Perfil");
        }

        [HttpPost]
        public ActionResult EditarDireccion(UsuarioModel model)
        {
            try
            {
                var idUsuario = Session["IdUsuario"] as int?;
                model.IdUsuario = idUsuario.Value;

                using (var context = new FIDE_DBEntities())
                {
                    var direccionActual = context.FIDE_USUARIO_TB
                        .Where(x => x.ID_USUARIO == idUsuario.Value && x.FIDE_DIRECCION_TB != null)
                        .Select(x => new
                        {
                            x.FIDE_DIRECCION_TB.ID_PROVINCIA,
                            x.FIDE_DIRECCION_TB.ID_CANTON,
                            x.FIDE_DIRECCION_TB.ID_DISTRITO,
                            x.FIDE_DIRECCION_TB.OTROS_DETALLES
                        }).FirstOrDefault();

                    if (direccionActual != null)
                    {
                        if (model.IdProvincia <= 0) model.IdProvincia = direccionActual.ID_PROVINCIA;
                        if (model.IdCanton <= 0) model.IdCanton = direccionActual.ID_CANTON;
                        if (model.IdDistrito <= 0) model.IdDistrito = direccionActual.ID_DISTRITO;
                        if (string.IsNullOrWhiteSpace(model.OtrosDetalles)) model.OtrosDetalles = direccionActual.OTROS_DETALLES;
                    }
                    var response = context.SP_AGREGAR_DIRECCION(model.IdProvincia, model.IdCanton, model.IdDistrito, model.OtrosDetalles, model.IdUsuario);

                    if (response > 0)
                    {
                        ViewBag.Message = "Se actualizó su dirección con éxito.";
                        return RedirectToAction("Index", "Perfil");
                    }
                }

                ViewBag.Message = "No se guardó su dirección, consulte con el administrador o inténtelo de nuevo.";
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Se presentó un error, consulte con el administrador.";
            }

            return View();
        }

        #endregion

        #region Index
        [HttpGet]
        public ActionResult Index()
        {
            var idUsuario = Session["IdUsuario"] as int?;
            try
            {
                using (var context = new FIDE_DBEntities())
                {
                    var response = context.FIDE_USUARIO_TB.Where(x => x.ID_USUARIO == idUsuario.Value).Select(x => new UsuarioModel
                    {
                        IdUsuario = x.ID_USUARIO,
                        Cedula = x.CEDULA,
                        Nombre = x.NOMBRE,
                        PrimerApellido = x.PRIMER_APELLIDO,
                        SegundoApellido = x.SEGUNDO_APELLIDO,
                        PerfilUrl = x.PERFIL_URL,
                        Provincia = x.FIDE_DIRECCION_TB.FIDE_PROVINCIA_TB.NOMBRE,
                        Canton = x.FIDE_DIRECCION_TB.FIDE_CANTON_TB.NOMBRE,
                        Distrito = x.FIDE_DIRECCION_TB.FIDE_DISTRITO_TB.NOMBRE,
                        OtrosDetalles = x.FIDE_DIRECCION_TB.OTROS_DETALLES
                    }).FirstOrDefault();

                    if (response != null)
                    {
                        ViewBag.Provincias = context.FIDE_PROVINCIA_TB.OrderBy(p => p.NOMBRE).ToList();
                        ViewBag.Cantones = context.FIDE_CANTON_TB.OrderBy(c => c.NOMBRE).ToList();
                        ViewBag.Distritos = context.FIDE_DISTRITO_TB.OrderBy(d => d.NOMBRE).ToList();
                        return View(response);
                    }
                }

                ViewBag.Message = "No se encontró su información, consulte con el administrador.";
            }
            catch (Exception ex)
            {
                using (var context = new FIDE_DBEntities())
                {
                    ViewBag.Provincias = context.FIDE_PROVINCIA_TB.OrderBy(p => p.NOMBRE).ToList();
                    ViewBag.Cantones = context.FIDE_CANTON_TB.OrderBy(c => c.NOMBRE).ToList();
                    ViewBag.Distritos = context.FIDE_DISTRITO_TB.OrderBy(d => d.NOMBRE).ToList();
                }
                ViewBag.Message = "Se presentó un error, consulte con el administrador.";
            }

            return View();
        }
        #endregion

        #region Ver Pedidos
        //public ActionResult VerPedidos()
        //{
        //    var idUsuario = Session["IdUsuario"] as int?;
        //    try
        //    {
        //        using (var context = new FIDE_DBEntities())
        //        {
        //            return View(response);
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        ViewBag.Message = "Se presentó un error, consulte con el administrador.";
        //    }
        //    return View();
        //}
        #endregion



    }
}
