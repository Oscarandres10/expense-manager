using Dominio.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dominio
{
    public class Usuario : iValidable, IComparable<Usuario>
    {
        private string _nombre;
        private string _apellido;
        private string _contrasenia;
        private string _email;
        private Equipo _equipo;
        private DateTime _fecha;
        private Rol _rol;

        public Usuario(string nombre, string apellido, string contrasenia, string email, Equipo equipo, DateTime fecha, Rol rol)
        {
            _nombre = nombre;
            _apellido = apellido;
            _contrasenia = contrasenia;
            _email = email;
            _equipo = equipo;
            _fecha = fecha;
            _rol = rol;
        }

        
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        public string Apellido
        {
            get { return _apellido; }
            set { _apellido = value; }
        }

        public string Pass
        {
            get { return _contrasenia; }
            set { _contrasenia = value; }
        }

        public string Email
        { 
            get { return _email; }
            set { _email = value; }     
        }

        public Equipo Equipo
        {
            get { return _equipo; }
            set { _equipo = value; }
        }

        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        public Rol Rol 
        { 
            get { return _rol; }
            set { _rol = value; } 
        }



        public override string ToString()
        {
            return $"{_nombre} {_apellido} -- {_email} -- {_equipo.Nombre}";
        }

        public override bool Equals(object? obj)
        {
            return obj is Usuario u && this._email == u._email;
        }

        public int CompareTo(Usuario? other)
        {
            return this._email.CompareTo(other.Email);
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
