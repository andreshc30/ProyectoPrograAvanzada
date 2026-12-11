using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using ProyectoPA.EF;
using ProyectoPA.Models;
namespace ProyectoPA.Services
{
    public class CategoriaService
    {
        #region Consultas
        public List<CategoriaModel> Listar()
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<CategoriaModel>("EXEC dbo.SP_ADMIN_LISTAR_CATEGORIAS").ToList();
        }
        public CategoriaModel Obtener(int id)
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<CategoriaModel>("EXEC dbo.SP_ADMIN_OBTENER_CATEGORIAS @ID", new SqlParameter("@ID", id)).SingleOrDefault();
        }
        #endregion
        #region Escritura
        public void Crear(CategoriaModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_CREAR_CATEGORIAS @NOMBRE, @DESCRIPCION", new SqlParameter("@NOMBRE", (object)m.Nombre ?? DBNull.Value), new SqlParameter("@DESCRIPCION", (object)m.Descripcion ?? DBNull.Value));
        }
        public void Editar(CategoriaModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_EDITAR_CATEGORIAS @ID, @NOMBRE, @DESCRIPCION, @ID_ESTADO", new SqlParameter("@ID", m.Id), new SqlParameter("@NOMBRE", (object)m.Nombre ?? DBNull.Value), new SqlParameter("@DESCRIPCION", (object)m.Descripcion ?? DBNull.Value), new SqlParameter("@ID_ESTADO", m.IdEstado));
        }
        public void Desactivar(int id)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_DESACTIVAR_CATEGORIAS @ID", new SqlParameter("@ID", id));
        }
        #endregion
    }
}
