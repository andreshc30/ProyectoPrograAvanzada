using System.Web.Mvc;
using ProyectoPA.Models;
using ProyectoPA.Services;
namespace ProyectoPA.Controllers
{
    public class TamanoController : AdminBaseController
    {
        private readonly TamanoService servicio = new TamanoService();
        #region Consultar
        public ActionResult MostrarTamanos() { return View(servicio.Listar()); }
        #endregion
        #region Crear
        [HttpGet]
        public ActionResult CrearTamano() { return View(new TamanoModel()); }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CrearTamano(TamanoModel m)
        {
            if (!ModelState.IsValid) return View(m);
            servicio.Crear(m);
            return RedirectToAction("MostrarTamanos");
        }
        #endregion
        #region Editar
        [HttpGet]
        public ActionResult EditarTamano(int id)
        {
            var m = servicio.Obtener(id);
            if (m == null) return HttpNotFound();
            return View(m);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult EditarTamano(TamanoModel m)
        {
            if (!ModelState.IsValid) return View(m);
            if (servicio.Obtener(m.Id) == null) return HttpNotFound();
            servicio.Editar(m);
            return RedirectToAction("MostrarTamanos");
        }
        #endregion
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Desactivar(int id)
        {
            servicio.Desactivar(id);
            return RedirectToAction("MostrarTamanos");
        }
    }
}
