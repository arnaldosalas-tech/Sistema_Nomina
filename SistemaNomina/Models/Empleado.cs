using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNomina.Models
{
    namespace SistemaNomina
    {
        public enum TipoEmpleado { Asalariado, PorHoras, Comision, AsalariadoPorComision }

        public class Empleado
        {
            // Common
            public string PrimerNombre { get; set; }
            public string ApellidoPaterno { get; set; }
            public string NumeroSeguroSocial { get; set; }
            public TipoEmpleado Tipo { get; set; }

            // Asalariado
            public decimal? SalarioSemanal { get; set; }

            // Por horas
            public decimal? SueldoPorHora { get; set; }
            public decimal? HorasTrabajadas { get; set; }

            // Comisión
            public decimal? VentasBrutas { get; set; }
            public decimal? TarifaComision { get; set; }

            // Asalariado + Comisión
            public decimal? SalarioBase { get; set; }

            // Results
            public decimal PagoSemanal { get; set; }
            public string Detalle { get; set; }
        }
    }

}
