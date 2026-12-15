using System.Web.Mvc;
using ProyectoPA.Models;
using ProyectoPA.Services;
namespace ProyectoPA.Controllers
{
    public class CantonController : AdminBaseController
    {
        private readonly CantonService cantonService = new CantonService();

        #region Consultar
        public ActionResult MostrarCanton() { return View(cantonService.Listar()); }
        #endregion

        #region Crear
        [HttpGet]
        public ActionResult CrearCanton() { return View(new UsuarioModel()); }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CrearCanton(UsuarioModel m)
        {
            if (!ModelState.IsValid) return View(m);
            cantonService.Crear(m);
            return RedirectToAction("MostrarCanton");
        }
        #endregion

        #region Editar
        [HttpGet]
        public ActionResult EditarCanton(int id)
        {
            var m = cantonService.Obtener(id);
            if (m == null) return HttpNotFound();
            return View(m);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult EditarCanton(UsuarioModel m)
        {
            if (!ModelState.IsValid) return View(m);
            if (cantonService.Obtener(m.IdCanton) == null) return HttpNotFound();
            cantonService.Editar(m);
            return RedirectToAction("MostrarCanton");
        }
        #endregion
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Desactivar(int id)
        {
            cantonService.Desactivar(id);
            return RedirectToAction("MostrarCanton");
        }
    }
}
