using System.Web.Mvc;
using ProyectoPA.Services;
namespace ProyectoPA.Controllers { public class FacturaAdminController : AdminBaseController { private readonly FacturaAdminService servicio = new FacturaAdminService(); public ActionResult MostrarFacturas() { return View(servicio.Listar()); }

} }