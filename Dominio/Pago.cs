using Dominio.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public abstract class Pago : iValidable, IComparable<Pago>
    {
        protected int _idPago;
        protected static int s_ultIdPago = 1;
        protected MetodoDePago _metodoDePago;
        protected Gasto _gasto;
        protected Usuario _usuario;
        protected string _descripcion;
        protected double _monto;

        protected Pago(MetodoDePago metodoDePago, Gasto gasto, Usuario usuario, string descripcion, double monto)
        {
            _idPago = s_ultIdPago++;
            _metodoDePago = metodoDePago;
            _gasto = gasto;
            _usuario = usuario;
            _descripcion = descripcion;
            _monto = monto;
        }


        #region VISIBILIDAD DE PROPIEDAD

        public int IdPago
        {
            get { return _idPago; }
        }
        public MetodoDePago MetodoDePago
        {
            get {  return _metodoDePago; }
            set { _metodoDePago = value; }
        }
        public Gasto Gasto
        {
            get { return _gasto; }
            set { _gasto = value; }

        }

        public Usuario Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }

        }

        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        public double Monto
        {
            get { return _monto; }
            set { _monto = value; }
        }

        #endregion


        public bool PagoEsDeUsuario(Usuario elUsuario)
        {
            if (elUsuario == null) throw new Exception("El Usuario no puede ser nulo.");
            return _usuario == elUsuario;
        }

        public abstract bool EsDelMes(int mes, int year);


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
            if (_monto <= 0) throw new Exception("el Monto de pago tiene que ser mayor a 0.");
        }

        public int CompareTo(Pago? other)
        {
            return this.MontoTotal().CompareTo(other.MontoTotal()) * -1;
        }

        public abstract string TipoPago();

        public abstract string FechaDePago();

        public bool TienePago(Gasto g)
        {
            return g.Equals(this.Gasto);
        }
    }
}
