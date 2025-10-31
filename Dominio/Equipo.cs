using Dominio.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Equipo : iValidable
    {
        private int _idEquipo;
        private static int s_ultIdEquipo = 1;
        private string _nombre;

        public Equipo(string nombre)
        {
            _idEquipo = s_ultIdEquipo++;
            _nombre = nombre;
        }

        public int IdEquipo 
        {
            get { return _idEquipo; }
        }

        public string Nombre
        {
            get { return _nombre; }
        }

        public override string ToString()
        {
            return $"{IdEquipo} -- {_nombre}";
        }

        public void Validar()
        {
            if (string.IsNullOrEmpty(_nombre)) throw new Exception("Nombre no puede estar vacio."); 
        }


        public override bool Equals(object? obj)
        {
            return obj is Equipo e && this._idEquipo == e._idEquipo;
        }
    }
}
