
using System;
using System.Web.Mvc;
using ProyectoPA.Services;

namespace ProyectoPA.Controllers
{
    public class SuperAdminController : Controller
    {
        private readonly SuperAdminService _superAdminService;

        #region Constructor

        public SuperAdminController()
        {
            _superAdminService = new SuperAdminService();
        }

        #endregion


        #region Validar Administrador

        protected override void OnActionExecuting(
            ActionExecutingContext filterContext)
        {
            int idUsuario;

            bool sesionActiva = int.TryParse(
                Convert.ToString(Session["IdUsuario"]),
                out idUsuario
            );

            if (!sesionActiva)
            {
                filterContext.Result =
                    RedirectToAction("Login", "Home");

                return;
            }

            if (!_superAdminService.EsAdministrador(idUsuario))
            {
                filterContext.Result =
                    new HttpStatusCodeResult(403);

                return;
            }

            base.OnActionExecuting(filterContext);
        }

        #endregion


        #region Panel Principal

        [HttpGet]
        public ActionResult Index()
        {
            var resumen = _superAdminService.ObtenerResumen();

            return View(resumen);
        }

        #endregion
    }
}
