using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using ProyectoPA.EF;
using ProyectoPA.Models;
namespace ProyectoPA.Services
{
    public class PlacaService
    {
        #region Consultas
        public List<PlacaModel> Listar()
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<PlacaModel>("EXEC dbo.SP_ADMIN_LISTAR_PLACAS").ToList();
        }
        public PlacaModel Obtener(int id)
        {
            using (var db = new FIDE_DBEntities())
                return db.Database.SqlQuery<PlacaModel>("EXEC dbo.SP_ADMIN_OBTENER_PLACAS @ID", new SqlParameter("@ID", id)).SingleOrDefault();
        }
        #endregion
        #region Escritura
        public void Crear(PlacaModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_CREAR_PLACAS @NOMBRE, @DESCRIPCION, @MATERIAL, @TAMANO, @PRECIO, @IMAGEN_NOMBRE, @DISPONIBLE, @ID_CATEGORIA", new SqlParameter("@NOMBRE", (object)m.Nombre ?? DBNull.Value), new SqlParameter("@DESCRIPCION", (object)m.Descripcion ?? DBNull.Value), new SqlParameter("@MATERIAL", (object)m.Material ?? DBNull.Value), new SqlParameter("@TAMANO", (object)m.Tamano ?? DBNull.Value), new SqlParameter("@PRECIO", (object)m.Precio ?? DBNull.Value), new SqlParameter("@IMAGEN_NOMBRE", (object)m.ImagenNombre ?? DBNull.Value), new SqlParameter("@DISPONIBLE", (object)m.Disponible ?? DBNull.Value), new SqlParameter("@ID_CATEGORIA", (object)m.IdCategoria ?? DBNull.Value));
        }
        public void Editar(PlacaModel m)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_EDITAR_PLACAS @ID, @NOMBRE, @DESCRIPCION, @MATERIAL, @TAMANO, @PRECIO, @IMAGEN_NOMBRE, @DISPONIBLE, @ID_CATEGORIA, @ID_ESTADO", new SqlParameter("@ID", m.Id), new SqlParameter("@NOMBRE", (object)m.Nombre ?? DBNull.Value), new SqlParameter("@DESCRIPCION", (object)m.Descripcion ?? DBNull.Value), new SqlParameter("@MATERIAL", (object)m.Material ?? DBNull.Value), new SqlParameter("@TAMANO", (object)m.Tamano ?? DBNull.Value), new SqlParameter("@PRECIO", (object)m.Precio ?? DBNull.Value), new SqlParameter("@IMAGEN_NOMBRE", (object)m.ImagenNombre ?? DBNull.Value), new SqlParameter("@DISPONIBLE", (object)m.Disponible ?? DBNull.Value), new SqlParameter("@ID_CATEGORIA", (object)m.IdCategoria ?? DBNull.Value), new SqlParameter("@ID_ESTADO", m.IdEstado));
        }
        public void Desactivar(int id)
        {
            using (var db = new FIDE_DBEntities())
                db.Database.ExecuteSqlCommand("EXEC dbo.SP_ADMIN_DESACTIVAR_PLACAS @ID", new SqlParameter("@ID", id));
        }
        #endregion
    }
}
