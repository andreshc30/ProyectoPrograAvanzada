using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using ProyectoPA.EF;
using ProyectoPA.Models;
namespace ProyectoPA.Services { public class FacturaAdminService { public List<FacturaAdminModel> Listar() { using (var db = new FIDE_DBEntities()) return db.Database.SqlQuery<FacturaAdminModel>("EXEC dbo.SP_ADMIN_LISTAR_FACTURAS").ToList(); }

} }