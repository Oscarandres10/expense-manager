using Dominio.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dominio
{
    public class Usuario : iValidable
    {
        private string _nombre;
        private string _apellido;
        private string _contrasenia;
        private string _email;
        private Equipo _equipo;
        private DateTime _fecha;

        public Usuario(string nombre, string apellido, string contrasenia, string email, Equipo equipo, DateTime fecha)
        {
            _nombre = nombre;
            _apellido = apellido;
            _contrasenia = contrasenia;
            _email = email;
            _equipo = equipo;
            _fecha = fecha;
        }

        
        public string Nombre
        {
            get { return _nombre; }
        }

        public string Apellido
        {
            get { return _apellido; }
        }



        public string Email
        { 
            get { 
                return _email; 
            }
            set { _email = value; }
        }

        public Equipo Equipo
        {
            get { return _equipo; }
        }


        public override string ToString()
        {
            return $"{_nombre} {_apellido} -- {_email} -- {_equipo.Nombre}";
        }

        public override bool Equals(object? obj)
        {
            return obj is Usuario u && this._email == u._email;
        }


        #region VALIDACIONES
        // VALIDACIONES

        public void Validar()
        {
            if (string.IsNullOrEmpty(_nombre)) throw new Exception("Nombre no puede estar vacio");
            if (string.IsNullOrEmpty(_apellido)) throw new Exception("Apellido no puede estar vacio");
            if (string.IsNullOrEmpty(_contrasenia) || _contrasenia.Length < 8) throw new Exception("Contraseña debe tener al menos 8 caracteres.");
            if (string.IsNullOrEmpty(_email)) throw new Exception("Email no puede estar vacio");
            if (_equipo == null) throw new Exception("Equipo no puede ser nulo");
            if (_fecha == DateTime.MinValue) throw new Exception("Ingresar una Fecha correcta.");
        }
         
        #endregion


    }
}
