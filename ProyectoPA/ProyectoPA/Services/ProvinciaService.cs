using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using ProyectoPA.EF;
using ProyectoPA.Models;
namespace ProyectoPA.Services
{
    public class ProvinciaService
    {
        #region Consultas
        public List<UsuarioModel> Listar()
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<UsuarioModel>("EXEC dbo.SP_ADMIN_LISTAR_PROVINCIAS").ToList();
        }
        public UsuarioModel Obtener(int idProvincia)
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<UsuarioModel>("EXEC dbo.SP_ADMIN_OBTENER_PROVINCIAS @ID_PROVINCIA", new SqlParameter("@ID_PROVINCIA", idProvincia)).SingleOrDefault();
        }
        #endregion

        #region Escritura
        public void Crear(UsuarioModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_CREAR_PROVINCIAS @NOMBRE", new SqlParameter("@NOMBRE", (object)m.Provincia ?? DBNull.Value));
        }
        public void Editar(UsuarioModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_EDITAR_PROVINCIAS @ID_PROVINCIA, @NOMBRE, @ID_ESTADO", new SqlParameter("@ID_PROVINCIA", m.IdProvincia), new SqlParameter("@NOMBRE", (object)m.Provincia ?? DBNull.Value), new SqlParameter("@ID_ESTADO", m.IdEstado));
        }
        public void Desactivar(int idProvincia)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_DESACTIVAR_PROVINCIAS @ID_PROVINCIA", new SqlParameter("@ID_PROVINCIA", idProvincia));
        }
        #endregion
    }
}
