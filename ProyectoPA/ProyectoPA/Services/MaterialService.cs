using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using ProyectoPA.EF;
using ProyectoPA.Models;
namespace ProyectoPA.Services
{
    public class MaterialService
    {
        #region Consultas
        public List<MaterialModel> Listar()
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<MaterialModel>("EXEC dbo.SP_ADMIN_LISTAR_MATERIALES").ToList();
        }
        public MaterialModel Obtener(int id)
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<MaterialModel>("EXEC dbo.SP_ADMIN_OBTENER_MATERIALES @ID", new SqlParameter("@ID", id)).SingleOrDefault();
        }
        #endregion
        #region Escritura
        public void Crear(MaterialModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_CREAR_MATERIALES @MATERIAL, @PRECIO", new SqlParameter("@MATERIAL", (object)m.Nombre ?? DBNull.Value), new SqlParameter("@PRECIO", (object)m.Precio ?? DBNull.Value));
        }
        public void Editar(MaterialModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_EDITAR_MATERIALES @ID, @MATERIAL, @PRECIO, @ID_ESTADO", new SqlParameter("@ID", m.Id), new SqlParameter("@MATERIAL", (object)m.Nombre ?? DBNull.Value), new SqlParameter("@PRECIO", (object)m.Precio ?? DBNull.Value), new SqlParameter("@ID_ESTADO", m.IdEstado));
        }
        public void Desactivar(int id)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_DESACTIVAR_MATERIALES @ID", new SqlParameter("@ID", id));
        }
        #endregion
    }
}
