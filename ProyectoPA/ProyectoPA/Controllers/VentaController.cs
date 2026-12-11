using System.Web.Mvc;
using ProyectoPA.Models;
using ProyectoPA.Services;
namespace ProyectoPA.Controllers
{
    public class VentaController : AdminBaseController
    {
        private readonly VentaService servicio = new VentaService(); public ActionResult MostrarVentas() { return View(servicio.Listar()); }

    }
}