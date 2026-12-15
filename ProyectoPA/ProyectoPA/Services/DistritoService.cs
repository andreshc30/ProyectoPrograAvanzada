using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using ProyectoPA.EF;
using ProyectoPA.Models;
namespace ProyectoPA.Services
{
    public class DistritoService
    {
        #region Consultas
        public List<UsuarioModel> Listar()
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<UsuarioModel>("EXEC dbo.SP_ADMIN_LISTAR_DISTRITO").ToList();
        }
        public UsuarioModel Obtener(int idDistrito)
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<UsuarioModel>("EXEC dbo.SP_ADMIN_OBTENER_DISTRITO @ID_DISTRITO", new SqlParameter("@ID_DISTRITO", idDistrito)).SingleOrDefault();
        }
        #endregion

        #region Escritura
        public void Crear(UsuarioModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_CREAR_DISTRITOS @NOMBRE", new SqlParameter("@NOMBRE", (object)m.Distrito ?? DBNull.Value));
        }
        public void Editar(UsuarioModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_EDITAR_DISTRITOS @ID_DISTRITO, @NOMBRE, @ID_ESTADO", new SqlParameter("@ID_DISTRITO", m.IdDistrito), new SqlParameter("@NOMBRE", (object)m.Distrito ?? DBNull.Value), new SqlParameter("@ID_ESTADO", m.IdEstado));
        }
        public void Desactivar(int idDistrito)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_DESACTIVAR_DISTRITOS @ID_DISTRITO", new SqlParameter("@ID_DISTRITO", idDistrito));
        }
        #endregion
    }
}
