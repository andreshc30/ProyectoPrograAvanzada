using System.Web.Mvc;
using ProyectoPA.Models;
using ProyectoPA.Services;
namespace ProyectoPA.Controllers
{
    public class DistritoController : AdminBaseController
    {
        private readonly DistritoService distritoService = new DistritoService();

        #region Consultar
        public ActionResult MostrarDistrito() { return View(distritoService.Listar()); }
        #endregion

        #region Crear
        [HttpGet]
        public ActionResult CrearDistrito() { return View(new UsuarioModel()); }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CrearDistrito(UsuarioModel m)
        {
            if (!ModelState.IsValid) return View(m);
            distritoService.Crear(m);
            return RedirectToAction("MostrarDistrito");
        }
        #endregion

        #region Editar
        [HttpGet]
        public ActionResult EditarDistrito(int Id)
        {
            var m = distritoService.Obtener(Id);
            if (m == null) return HttpNotFound();
            return View(m);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult EditarDistrito(UsuarioModel m)
        {
            if (!ModelState.IsValid) return View(m);
            if (distritoService.Obtener(m.IdDistrito) == null) return HttpNotFound();
            distritoService.Editar(m);
            return RedirectToAction("MostrarDistrito");
        }
        #endregion
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Desactivar(int id)
        {
            distritoService.Desactivar(id);
            return RedirectToAction("MostrarDistrito");
        }
    }
}
