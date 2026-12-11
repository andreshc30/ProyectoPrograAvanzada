using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using ProyectoPA.EF;
using ProyectoPA.Models;
namespace ProyectoPA.Services
{
    public class VentaService
    {
        public List<VentaModel> Listar() { using (var db = new FIDE_DBEntities()) return db.Database.SqlQuery<VentaModel>("EXEC dbo.SP_ADMIN_LISTAR_VENTAS").ToList(); }

    }
}