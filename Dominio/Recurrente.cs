using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Recurrente : Pago
    {
        private DateTime _fechaDesde;
        private DateTime? _fechaHasta;   // Este Puede ser Sin Valor para Pagos Recurrentes sin fin.

        public Recurrente(MetodoDePago metodoDePago, Gasto gasto, Usuario usuario, string descripcion, double monto, DateTime fechaDesde, DateTime? fechaHasta = null) : base( metodoDePago, gasto, usuario, descripcion, monto)
        {
            _fechaDesde = fechaDesde;
            _fechaHasta = fechaHasta;
        } 

        public override string CantidadCuotasRestantes()
        {
            string mensaje = "";
            
            if (_fechaHasta == null)
            {
                mensaje = " --> Recurrente";
            }
            else
            {
                int cantidadCuotas = MesesEntre(DateTime.Today.Date, _fechaHasta.Value.Date);
                if (cantidadCuotas < 0) cantidadCuotas = 0;
                if (cantidadCuotas > 0)  mensaje = $" --> Cuotas Restantes: {cantidadCuotas}";
                if (cantidadCuotas == 0) mensaje = $" --> No quedan mas Cuotas";
            }
         
            return mensaje;
        }


        public int MesesEntre(DateTime inicio, DateTime fin)
        {
            int totalMeses = (fin.Year - inicio.Year) * 12 + (fin.Month - inicio.Month);
            
            return totalMeses; // Aca tenia duda si sumarle 1  para considerar el mes actual o no. Si considerarlo no pagado o pagado.
        }

        public override double MontoTotal()
        {
            double total = _monto;

            if (_fechaHasta == null)
            {
                total = _monto * 1.03;
            }
            else
            {
                int cantidadMeses = MesesEntre(_fechaDesde, _fechaHasta.Value);

                if (cantidadMeses >= 10)
                {
                    total = _monto * 1.10;
                }
                else if( cantidadMeses >= 6)
                {
                    total = _monto * 1.05;
                }
                else if (cantidadMeses <= 5)
                {
                    total = _monto * 1.03;
                }
            }

            return Math.Round(total, 2);
        }

        public override void Validar()
        {
            base.Validar();
            if (_fechaDesde == DateTime.MinValue) throw new Exception("Fecha Desde tiene que ser valida");

            if (_fechaHasta != null)
            {
                if (_fechaHasta == DateTime.MinValue) throw new Exception("Fecha Hasta tiene que ser valida");
            }
        }



        
        public override bool EsDelMes(int mes, int year)
        {

            DateTime esteMes = new DateTime(year, mes, 1);
            DateTime esteMesFinal = esteMes.AddMonths(1).AddDays(-1);

            if (_fechaHasta == null)
            {
                // Intento revisar fecha con el final del mes, porque me daba problemas con el inicio del mes.
                return _fechaDesde <= esteMesFinal;
            }
            else
            {
                   // Ago aca tambien lo mismo para la fecha desde
                   // para la fecha hasta controlo si con el comienzo del mes.
                return _fechaDesde <= esteMesFinal && _fechaHasta >= esteMes;
            }
        }


        public override string TipoPago()
        {
            return "Recurrente";
        }

        public override string FechaDePago()
        {
            return _fechaDesde.ToString("dd/MM/yyyy");
        }
    }
}
