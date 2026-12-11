using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using ProyectoPA.EF;
using ProyectoPA.Models;
namespace ProyectoPA.Services
{
    public class TamanoService
    {
        #region Consultas
        public List<TamanoModel> Listar()
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<TamanoModel>("EXEC dbo.SP_ADMIN_LISTAR_TAMANOS").ToList();
        }
        public TamanoModel Obtener(int id)
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<TamanoModel>("EXEC dbo.SP_ADMIN_OBTENER_TAMANOS @ID", new SqlParameter("@ID", id)).SingleOrDefault();
        }
        #endregion
        #region Escritura
        public void Crear(TamanoModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_CREAR_TAMANOS @TAMANO, @PRECIO", new SqlParameter("@TAMANO", (object)m.Nombre ?? DBNull.Value), new SqlParameter("@PRECIO", (object)m.Precio ?? DBNull.Value));
        }
        public void Editar(TamanoModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_EDITAR_TAMANOS @ID, @TAMANO, @PRECIO, @ID_ESTADO", new SqlParameter("@ID", m.Id), new SqlParameter("@TAMANO", (object)m.Nombre ?? DBNull.Value), new SqlParameter("@PRECIO", (object)m.Precio ?? DBNull.Value), new SqlParameter("@ID_ESTADO", m.IdEstado));
        }
        public void Desactivar(int id)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_DESACTIVAR_TAMANOS @ID", new SqlParameter("@ID", id));
        }
        #endregion
    }
}
