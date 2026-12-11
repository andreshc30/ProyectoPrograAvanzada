using System.Web.Mvc;
using ProyectoPA.Models;
using ProyectoPA.Services;
namespace ProyectoPA.Controllers
{
    public class MaterialController : AdminBaseController
    {
        private readonly MaterialService servicio = new MaterialService();
        #region Consultar
        public ActionResult MostrarMateriales() { return View(servicio.Listar()); }
        #endregion
        #region Crear
        [HttpGet]
        public ActionResult CrearMaterial() { return View(new MaterialModel()); }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CrearMaterial(MaterialModel m)
        {
            if (!ModelState.IsValid) return View(m);
            servicio.Crear(m);
            return RedirectToAction("MostrarMateriales");
        }
        #endregion
        #region Editar
        [HttpGet]
        public ActionResult EditarMaterial(int id)
        {
            var m = servicio.Obtener(id);
            if (m == null) return HttpNotFound();
            return View(m);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult EditarMaterial(MaterialModel m)
        {
            if (!ModelState.IsValid) return View(m);
            if (servicio.Obtener(m.Id) == null) return HttpNotFound();
            servicio.Editar(m);
            return RedirectToAction("MostrarMateriales");
        }
        #endregion
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Desactivar(int id)
        {
            servicio.Desactivar(id);
            return RedirectToAction("MostrarMateriales");
        }
    }
}
