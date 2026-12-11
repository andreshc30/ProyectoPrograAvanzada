using System;
using System.Web.Mvc;
using ProyectoPA.Services;

namespace ProyectoPA.Controllers
{
    public abstract class AdminBaseController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            int id;
            if (!int.TryParse(Convert.ToString(Session["IdUsuario"]), out id))
                filterContext.Result = RedirectToAction("Login", "Home");
            else if (!new SuperAdminService().EsAdministrador(id))
                filterContext.Result = new HttpStatusCodeResult(403);
            else base.OnActionExecuting(filterContext);
        }
    }
}
