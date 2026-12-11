using System.Web.Mvc;
using ProyectoPA.Models;
using ProyectoPA.Services;
namespace ProyectoPA.Controllers
{
    public class PlacaController : AdminBaseController
    {
        private readonly PlacaService servicio = new PlacaService();
        #region Consultar
        public ActionResult MostrarPlacas() { return View(servicio.Listar()); }
        #endregion
        #region Crear
        [HttpGet]
        public ActionResult CrearPlaca() { return View(new PlacaModel()); }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CrearPlaca(PlacaModel m)
        {
            if (!ModelState.IsValid) return View(m);
            servicio.Crear(m);
            return RedirectToAction("MostrarPlacas");
        }
        #endregion
        #region Editar
        [HttpGet]
        public ActionResult EditarPlaca(int id)
        {
            var m = servicio.Obtener(id);
            if (m == null) return HttpNotFound();
            return View(m);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult EditarPlaca(PlacaModel m)
        {
            if (!ModelState.IsValid) return View(m);
            if (servicio.Obtener(m.Id) == null) return HttpNotFound();
            servicio.Editar(m);
            return RedirectToAction("MostrarPlacas");
        }
        #endregion
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Desactivar(int id)
        {
            servicio.Desactivar(id);
            return RedirectToAction("MostrarPlacas");
        }
    }
}
