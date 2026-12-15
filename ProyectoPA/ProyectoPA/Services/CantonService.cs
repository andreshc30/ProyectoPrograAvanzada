using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using ProyectoPA.EF;
using ProyectoPA.Models;
namespace ProyectoPA.Services
{
    public class CantonService
    {
        #region Consultas
        public List<UsuarioModel> Listar()
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<UsuarioModel>("EXEC dbo.SP_ADMIN_LISTAR_CANTON").ToList();
        }
        public UsuarioModel Obtener(int idCanton)
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<UsuarioModel>("EXEC dbo.SP_ADMIN_OBTENER_CANTONES @ID_CANTON", new SqlParameter("@ID_CANTON", idCanton)).SingleOrDefault();
        }
        #endregion

        #region Escritura
        public void Crear(UsuarioModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_CREAR_CANTONES @NOMBRE", new SqlParameter("@NOMBRE", (object)m.Canton ?? DBNull.Value));
        }
        public void Editar(UsuarioModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_EDITAR_CANTONES @ID_CANTON, @NOMBRE, @ID_ESTADO", new SqlParameter("@ID_CANTON", m.IdCanton), new SqlParameter("@NOMBRE", (object)m.Canton ?? DBNull.Value), new SqlParameter("@ID_ESTADO", m.IdEstado));
        }
        public void Desactivar(int idCanton)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_DESACTIVAR_CANTONES @ID_CANTON", new SqlParameter("@ID_CANTON", idCanton));
        }
        #endregion
    }
}
