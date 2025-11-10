using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Unico : Pago
    {
        private DateTime _fecha;
        private int _nroRecibo;

        public Unico(MetodoDePago metodoDePago, Gasto gasto, Usuario usuario, string descripcion, double monto, DateTime fecha, int nroRecibo) : base(metodoDePago, gasto, usuario, descripcion, monto)
        {
            _fecha = fecha;
            _nroRecibo = nroRecibo;
        }

        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        public int NroRecibo
        {
            get { return _nroRecibo; }
            set { _nroRecibo = value; }
        }


        public override string CantidadCuotasRestantes()
        {
            return "";
        }


        public override double MontoTotal()
        {
            double total = _monto;
            if (_metodoDePago == MetodoDePago.EFECTIVO)
            {
                total = _monto * 0.80;
            } else
            {
                total = _monto * 0.90;
            }

                return Math.Round(total, 2);
        }




        public override void Validar()
        {
            base.Validar();
            if (_fecha == DateTime.MinValue) throw new Exception("Fecha tiene que ser valida");
            if (_nroRecibo < 0) throw new Exception("Nro. de Recibo no puede ser negativo");
        }
        
        
         
        public override bool EsDelMes(int mes, int year)
        {

            return _fecha.Month == mes && _fecha.Year == year;

            
        }
        public override string TipoPago()
        {
            return "Unico";
        }

        public override string FechaDePago()
        {
            return _fecha.ToString("dd/MM/yyyy");
        }
    }
}
