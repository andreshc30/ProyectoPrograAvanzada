using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using ProyectoPA.EF;
using ProyectoPA.Models;
namespace ProyectoPA.Services
{
    public class ResenaService
    {
        public List<ResenaModel> Listar() { using (var db = new FIDE_DBEntities()) return db.Database.SqlQuery<ResenaModel>("EXEC dbo.SP_ADMIN_LISTAR_RESENAS").ToList(); }
        public void CambiarEstado(int id, int estado) { using (var db = new FIDE_DBEntities()) db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_ESTADO_RESENA @ID, @ESTADO", new SqlParameter("@ID", id), new SqlParameter("@ESTADO", estado)); }
    }
}