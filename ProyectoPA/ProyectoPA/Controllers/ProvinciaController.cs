using System.Web.Mvc;
using ProyectoPA.Models;
using ProyectoPA.Services;
namespace ProyectoPA.Controllers
{
    public class ProvinciaController : AdminBaseController
    {
        private readonly ProvinciaService provinciaService = new ProvinciaService();

        #region Consultar
        public ActionResult MostrarProvincias() { return View(provinciaService.Listar()); }
        #endregion

        #region Crear
        [HttpGet]
        public ActionResult CrearProvincia() { return View(new UsuarioModel()); }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CrearProvincia(UsuarioModel m)
        {
            if (!ModelState.IsValid) return View(m);
            provinciaService.Crear(m);
            return RedirectToAction("MostrarProvincias");
        }
        #endregion

        #region Editar
        [HttpGet]
        public ActionResult EditarProvincia(int id)
        {
            var m = provinciaService.Obtener(id);
            if (m == null) return HttpNotFound();
            return View(m);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult EditarProvincia(UsuarioModel m)
        {
            if (!ModelState.IsValid) return View(m);
            if (provinciaService.Obtener(m.IdProvincia) == null) return HttpNotFound();
            provinciaService.Editar(m);
            return RedirectToAction("MostrarProvincias");
        }
        #endregion
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Desactivar(int id)
        {
            provinciaService.Desactivar(id);
            return RedirectToAction("MostrarProvincias");
        }
    }
}
