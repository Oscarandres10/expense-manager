using Dominio.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Gasto : iValidable
    {
        private string _nombre;
        private string _descripcion;

        public Gasto(string nombre, string descripcion)
        {
            _nombre = nombre;
            _descripcion = descripcion;
        }


        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        public override string ToString()
        {
            return $"{_nombre} -- {_descripcion}";
        }

        public void Validar()
        {
            if (string.IsNullOrEmpty(_nombre)) throw new Exception("Nombre no puede ser vacio.");
            if (string.IsNullOrEmpty(_descripcion)) throw new Exception("Descripcion no puede ser vacio.");
        }


        public override bool Equals(object? obj)
        {
            return obj is Gasto gasto && _nombre == gasto.Nombre;
        }
    }
}
