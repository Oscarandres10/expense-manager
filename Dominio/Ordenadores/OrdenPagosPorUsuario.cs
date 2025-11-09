using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Ordenadores
{
    public class OrdenPagosPorUsuario : IComparer<Pago>
    {
        public int Compare(Pago? x, Pago? y)
        {
            return x.Usuario.Email.CompareTo(y.Usuario.Email);
        }
    }
}
