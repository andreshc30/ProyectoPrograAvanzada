using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ProyectoPA.Services
{
    public class ImpuestoService
    {
        public decimal ObtenerPorcentajeIVA()
        {
            string valor =
                ConfigurationManager.AppSettings["PorcentajeIVA"];

            decimal porcentaje;

            if (!decimal.TryParse(
                valor,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out porcentaje))
            {
                throw new ConfigurationErrorsException(
                    "El porcentaje de IVA no está configurado correctamente.");
            }

            if (porcentaje < 0 || porcentaje > 1)
            {
                throw new ConfigurationErrorsException(
                    "El porcentaje de IVA debe estar entre 0 y 1.");
            }

            return porcentaje;
        }

        public decimal CalcularIVA(decimal subtotal)
        {
            decimal porcentaje = ObtenerPorcentajeIVA();

            return Math.Round(
                subtotal * porcentaje,
                2,
                MidpointRounding.AwayFromZero
            );
        }

        public decimal CalcularTotal(decimal subtotal)
        {
            return subtotal + CalcularIVA(subtotal);
        }
    }
}
