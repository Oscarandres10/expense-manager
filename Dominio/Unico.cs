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

        public Unico(MetodoDePago metodoDePago, Gasto gasto, Usuario usuario, string descripcion, double pago, DateTime fecha, int nroRecibo) : base(metodoDePago, gasto, usuario, descripcion, pago)
        {
            _fecha = fecha;
            _nroRecibo = nroRecibo;
        }


        public override double MontoTotal()
        {
            double total = _pago;
            if (_metodoDePago == MetodoDePago.EFECTIVO)
            {
                total = _pago * 0.80;
            } else
            {
                total = _pago * 0.90;
            }

                return Math.Round(total, 2);
        }


        public override string CantidadCuotasRestantes()
        {
            return "";
        }


        public override void Validar()
        {
            base.Validar();
            if (_fecha == DateTime.MinValue) throw new Exception("Fecha tiene que ser valida");
            if (_nroRecibo < 0) throw new Exception("Nro. de Recibo no puede ser negativo");
        }
        
        /*
         
        public override bool EsDelMes(int mes)
        {

            return _fecha.Month == mes;

            
        }
        */
    }
}
