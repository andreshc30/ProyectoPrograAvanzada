using System.Web.Mvc;

namespace ProyectoPA.Controllers
{
    public class PreguntasController : Controller 
    {
        [HttpGet]
        public ActionResult PreguntasFrecuentes()
        {
            return View();
        }
    }
}