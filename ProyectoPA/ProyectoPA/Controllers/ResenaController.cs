using System.Web.Mvc;
using ProyectoPA.Models;
using ProyectoPA.Services;
namespace ProyectoPA.Controllers
{
    public class ResenaController : AdminBaseController
    {
        private readonly ResenaService servicio = new ResenaService(); public ActionResult MostrarResenas() { return View(servicio.Listar()); }
        [HttpPost, ValidateAntiForgeryToken] public ActionResult CambiarEstado(int id, int estado) { if (estado != 1 && estado != 2) return new HttpStatusCodeResult(400); servicio.CambiarEstado(id, estado); return RedirectToAction("MostrarResenas"); }
    }
}