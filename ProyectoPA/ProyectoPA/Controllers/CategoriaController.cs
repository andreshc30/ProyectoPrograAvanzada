using System.Web.Mvc;
using ProyectoPA.Models;
using ProyectoPA.Services;
namespace ProyectoPA.Controllers
{
    public class CategoriaController : AdminBaseController
    {
        private readonly CategoriaService servicio = new CategoriaService();
        #region Consultar
        public ActionResult MostrarCategorias() { return View(servicio.Listar()); }
        #endregion
        #region Crear
        [HttpGet]
        public ActionResult CrearCategoria() { return View(new CategoriaModel()); }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CrearCategoria(CategoriaModel m)
        {
            if (!ModelState.IsValid) return View(m);
            servicio.Crear(m);
            return RedirectToAction("MostrarCategorias");
        }
        #endregion
        #region Editar
        [HttpGet]
        public ActionResult EditarCategoria(int id)
        {
            var m = servicio.Obtener(id);
            if (m == null) return HttpNotFound();
            return View(m);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult EditarCategoria(CategoriaModel m)
        {
            if (!ModelState.IsValid) return View(m);
            if (servicio.Obtener(m.Id) == null) return HttpNotFound();
            servicio.Editar(m);
            return RedirectToAction("MostrarCategorias");
        }
        #endregion
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Desactivar(int id)
        {
            servicio.Desactivar(id);
            return RedirectToAction("MostrarCategorias");
        }
    }
}
