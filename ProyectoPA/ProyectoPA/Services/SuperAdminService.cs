
using ProyectoPA.EF;
using ProyectoPA.Models;
using System.Linq;

namespace ProyectoPA.Services
{
    public class SuperAdminService
    {
        #region Validar Administrador

        public bool EsAdministrador(int idUsuario)
        {
            using (var db = new FIDE_DBEntities())
            {
                return db.FIDE_ROL_USUARIOS_TB.Any(ru =>
                    ru.ID_USUARIO == idUsuario &&
                    ru.ID_ESTADO == 1 &&
                    ru.FIDE_ROL_TB.NOMBRE == "Administrador" &&
                    ru.FIDE_ROL_TB.ID_ESTADO == 1 &&
                    ru.FIDE_USUARIO_TB.ID_ESTADO == 1
                );
            }
        }

        #endregion


        #region Obtener Resumen

        public SuperAdminModel ObtenerResumen()
        {
            using (var db = new FIDE_DBEntities())
            {
                return new SuperAdminModel
                {
                    TotalUsuarios = db.FIDE_USUARIO_TB.Count(),

                    UsuariosActivos = db.FIDE_USUARIO_TB
                        .Count(u => u.ID_ESTADO == 1),

                    TotalCategorias = db.FIDE_CATEGORIA_TB.Count(),

                    TotalMateriales = db.FIDE_MATERIAL_TB.Count(),

                    TotalTamanos = db.FIDE_TAMANO_TB.Count(),

                    TotalPlacas = db.FIDE_PLACA_TB.Count(),

                    PlacasDisponibles = db.FIDE_PLACA_TB
                        .Count(p => p.DISPONIBLE && p.ID_ESTADO == 1),

                    TotalFacturas = db.FIDE_FACTURACION_TB.Count(),

                    TotalPagos = db.FIDE_PAGO_TB.Count(),

                    TotalResenas = db.FIDE_RESENAS_TB.Count(),

                    TotalDisenos = db.FIDE_DISENO_TB.Count(),

                    TotalSoporte = db.FIDE_SOPORTE_TB.Count(),

                    TotalProvincias = db.FIDE_PROVINCIA_TB.Count(),

                    TotalCantones = db.FIDE_CANTON_TB.Count(),

                    TotalDistritos = db.FIDE_DISTRITO_TB.Count()
                };
            }
        }

        #endregion
    }
}
