using SistemaNomina.Models.SistemaNomina;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNomina.Models.SistemaNomina
{
    public static class CalculadoraNomina
    {
        public static void Calcular(Empleado e)
        {
            if (e == null) return;

            decimal pago = 0m;
            string detalle = "";

            switch (e.Tipo)
            {
                // RF-2.1 Asalariado
                case TipoEmpleado.Asalariado:
                    pago = Nz(e.SalarioSemanal);
                    detalle = string.Format("Asalariado: salarioSemanal = {0:N2}", pago);
                    break;

                // RF-2.2 Por Horas (con 1.5x a partir de 40h)
                case TipoEmpleado.PorHoras:
                    {
                        decimal horas = Max0(Nz(e.HorasTrabajadas));
                        decimal hora = Max0(Nz(e.SueldoPorHora));

                        if (horas <= 40m)
                        {
                            pago = hora * horas;
                            detalle = string.Format("Por Horas: {0:N2} × {1:N2} = {2:N2}", hora, horas, pago);
                        }
                        else
                        {
                            decimal base40 = hora * 40m;
                            decimal extra = hora * 1.5m * (horas - 40m);
                            pago = base40 + extra;
                            detalle = string.Format(
                                "Por Horas: ({0:N2}×40) + ({0:N2}×1.5×{1:N2}) = {2:N2}",
                                hora, (horas - 40m), pago);
                        }
                        break;
                    }

                // RF-2.3 Comisión
                case TipoEmpleado.Comision:
                    {
                        decimal ventas = Max0(Nz(e.VentasBrutas));
                        decimal tcom = Clamp01(Nz(e.TarifaComision));
                        pago = ventas * tcom;
                        detalle = string.Format("Comisión: {0:N2} × {1:N2} = {2:N2}", ventas, tcom, pago);
                        break;
                    }

                // RF-2.4 Asalariado por Comisión (base + 10% de base + comisión)
                case TipoEmpleado.AsalariadoPorComision:
                    {
                        decimal ventas = Max0(Nz(e.VentasBrutas));
                        decimal tcom = Clamp01(Nz(e.TarifaComision));
                        decimal baseS = Max0(Nz(e.SalarioBase));
                        pago = ventas * tcom + baseS + (baseS * 0.10m);
                        detalle = string.Format(
                            "Asal.+Com.: ({0:N2}×{1:N2}) + {2:N2} + (10% de {2:N2}) = {3:N2}",
                            ventas, tcom, baseS, pago);
                        break;
                    }
            }

            e.PagoSemanal = Round2(pago);
            e.Detalle = detalle;
        }

        // ==== utilidades ====
        private static decimal Nz(decimal? v) { return v.HasValue ? v.Value : 0m; }
        private static decimal Round2(decimal v) { return Math.Round(v, 2, MidpointRounding.AwayFromZero); }
        private static decimal Max0(decimal v) { return v < 0m ? 0m : v; }
        private static decimal Clamp01(decimal v) { if (v < 0m) return 0m; if (v > 1m) return 1m; return v; }
    }
}
