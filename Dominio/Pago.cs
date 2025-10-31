using Dominio.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public abstract class Pago : iValidable
    {
        protected int _idPago;
        protected static int s_ultIdPago = 1;
        protected MetodoDePago _metodoDePago;
        protected Gasto _gasto;
        protected Usuario _usuario;
        protected string _descripcion;
        protected double _pago;

        protected Pago(MetodoDePago metodoDePago, Gasto gasto, Usuario usuario, string descripcion, double pago)
        {
            _idPago = s_ultIdPago++;
            _metodoDePago = metodoDePago;
            _gasto = gasto;
            _usuario = usuario;
            _descripcion = descripcion;
            _pago = pago;
        }


        #region VISIBILIDAD DE ATRIBUTOS

        public Gasto Gasto
        {
            get { return _gasto; }

        }

        #endregion


        public bool PagoEsDeUsuario(Usuario elUsuario)
        {
            return _usuario == elUsuario;
        }

        //public abstract bool EsDelMes(int mes);


        public abstract double MontoTotal();
        

        public abstract string CantidadCuotasRestantes();

        public override string ToString()
        {
            return $"{_idPago} -- {_metodoDePago} -- {MontoTotal()} {CantidadCuotasRestantes()}";
        }


        public virtual void Validar()
        {
            if (_gasto == null) throw new Exception("Gasto no puede ser nulo.");
            if (_usuario == null) throw new Exception("Usuario no puede ser nulo.");
            if (string.IsNullOrEmpty(_descripcion)) throw new Exception("Descripcion no puede ser vacia.");
            if (_pago <= 0) throw new Exception("el Monto de pago tiene que ser mayor a 0.");
        }
        
    }
}
