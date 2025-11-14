using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dominio
{
    public class Sistema
    {

        private List<Usuario> _usuarios = new List<Usuario>();
        private List<Equipo> _equipos = new List<Equipo>();
        private List<Gasto> _gastos = new List<Gasto>();
        private List<Pago> _pagos = new List<Pago>();

        private static Sistema s_instancia;

        public static Sistema Instancia
        {
            get
            {
                if (s_instancia == null) s_instancia = new Sistema();
                return s_instancia;
            }
        }

        private Sistema()
        {
            //PRECARGAS
            PrecargaDeEquipos();
            PrecargaDeUsuarios();
            PrecargaDeGastos();
            PrecargaDePagos();


        }

        public List<Usuario> Usuarios
        {
            get { return _usuarios; }
        }

        public List<Gasto> Gastos
        {
            get { return _gastos; }
        }
        public List<Pago> Pagos
        {
            get { return _pagos; }
        }
        public List<Equipo> Equipos
        {
            get { return _equipos; }
        }

        //PRECARGAS
        #region METODOS PRECARGAS

        public void PrecargaDeEquipos()
        {
            AltaEquipo(new Equipo("Este"));
            AltaEquipo(new Equipo("Oeste"));
            AltaEquipo(new Equipo("Norte"));
            AltaEquipo(new Equipo("Sur"));
        }

        public void PrecargaDeUsuarios()
        {

            AltaUsuario(new Usuario("Juan", "Pedro", "juanpedro1", "", EquipoPorId(1), new DateTime(2025, 01, 01), Rol.Gerente));
            AltaUsuario(new Usuario("Lucía", "Gomez", "lucia2025", "", EquipoPorId(2), new DateTime(2025, 01, 02), Rol.Gerente));
            AltaUsuario(new Usuario("Martín", "Rodríguez", "martinr89", "", EquipoPorId(3), new DateTime(2025, 01, 03), Rol.Gerente));
            AltaUsuario(new Usuario("Sofía", "Fernández", "sofiaf123", "", EquipoPorId(4), new DateTime(2025, 02, 04), Rol.Empleado));
            AltaUsuario(new Usuario("Diego", "Perez", "diegopz88", "", EquipoPorId(1), new DateTime(2025, 01, 05), Rol.Empleado));
            AltaUsuario(new Usuario("Valentina", "Lopez", "valenlopez", "", EquipoPorId(2), new DateTime(2025, 01, 06), Rol.Empleado));
            AltaUsuario(new Usuario("Nicolás", "Silva", "nicosilva9", "", EquipoPorId(3), new DateTime(2025, 03, 07), Rol.Empleado));
            AltaUsuario(new Usuario("Camila", "Torres", "camitorres", "", EquipoPorId(4), new DateTime(2025, 01, 08), Rol.Empleado));
            AltaUsuario(new Usuario("Agustín", "Ramírez", "agusrami25", "", EquipoPorId(1), new DateTime(2025, 04, 09), Rol.Empleado));
            AltaUsuario(new Usuario("Florencia", "Martínez", "flormartz", "", EquipoPorId(2), new DateTime(2024, 01, 10), Rol.Empleado));
            AltaUsuario(new Usuario("Tomás", "Sanchez", "tomsan123", "", EquipoPorId(3), new DateTime(2023, 01, 11), Rol.Empleado));
            AltaUsuario(new Usuario("Carolina", "Vega", "carovega1", "", EquipoPorId(4), new DateTime(2025, 02, 12), Rol.Empleado));
            AltaUsuario(new Usuario("Federico", "Cruz", "fedcruz88", "", EquipoPorId(1), new DateTime(2023, 01, 13), Rol.Empleado));
            AltaUsuario(new Usuario("Julieta", "Morales", "juliemor25", "", EquipoPorId(2), new DateTime(2025, 08, 14), Rol.Empleado));
            AltaUsuario(new Usuario("Matías", "Herrera", "matiherr9", "", EquipoPorId(3), new DateTime(2022, 01, 15), Rol.Empleado));
            AltaUsuario(new Usuario("Antonella", "Suarez", "antosuarez", "", EquipoPorId(4), new DateTime(2025, 01, 16), Rol.Empleado));
            AltaUsuario(new Usuario("Sebastián", "Navarro", "sebnavarro", "", EquipoPorId(1), new DateTime(2025, 07, 17), Rol.Empleado));
            AltaUsuario(new Usuario("Paula", "Castro", "paulacast", "", EquipoPorId(2), new DateTime(2024, 01, 18), Rol.Empleado));
            AltaUsuario(new Usuario("Bruno", "Molina", "brunomol88", "", EquipoPorId(3), new DateTime(2024, 01, 19), Rol.Empleado));
            AltaUsuario(new Usuario("Milagros", "Domínguez", "miladom25", "", EquipoPorId(4), new DateTime(2025, 01, 20), Rol.Empleado));
            AltaUsuario(new Usuario("Gonzalo", "Rios", "gonrios123", "", EquipoPorId(1), new DateTime(2022, 10, 21), Rol.Empleado));
            AltaUsuario(new Usuario("Rocío", "Acosta", "rocioaco88", "", EquipoPorId(2), new DateTime(2023, 01, 22), Rol.Empleado));
            AltaUsuario(new Usuario("Oscar", "Rodriguez", "oscar123", "", EquipoPorId(4), new DateTime(2024, 01, 22), Rol.Gerente));





        }

        public void PrecargaDeGastos()
        {
            AltaGasto(new Gasto("Barometrica", "Servicio de pozo septico"));
            AltaGasto(new Gasto("Combustible", "Nafta para Auto"));
            AltaGasto(new Gasto("Limpieza", "Servicio de limpieza"));
            AltaGasto(new Gasto("Almuerzo", "Comida durante jornada laboral"));
            AltaGasto(new Gasto("Estacionamiento", "Pago de estacionamiento diario"));
            AltaGasto(new Gasto("Peaje", "Costo de peajes en ruta"));
            AltaGasto(new Gasto("Viáticos", "Gastos de viaje por trabajo"));
            AltaGasto(new Gasto("Material de Oficina", "Compra de insumos como papel y bolígrafos"));
            AltaGasto(new Gasto("Internet", "Pago mensual del servicio de internet"));
            AltaGasto(new Gasto("Teléfono", "Recarga o factura de celular corporativo"));
            AltaGasto(new Gasto("Capacitación", "Cursos o talleres para empleados"));
            AltaGasto(new Gasto("Mantenimiento Vehículo", "Servicio técnico y reparaciones"));
            AltaGasto(new Gasto("Mantenimiento Electrico", "Servicio técnico Electricista"));

        }

        public void PrecargaDePagos()
        {
            // === PAGOS FINALIZADOS (5) ===
            AltaPago(new Recurrente(MetodoDePago.CREDITO, BuscarGastoPorNombre("Estacionamiento"), BuscarUsuarioPorCorreo("juaped@laempresa.com"), "Estacionamiento mensual", 320.75, new DateTime(2024, 01, 01), new DateTime(2024, 06, 01)));
            AltaPago(new Recurrente(MetodoDePago.DEBITO, BuscarGastoPorNombre("Combustible"), BuscarUsuarioPorCorreo("lucgom@laempresa.com"), "Carga de nafta", 150.00, new DateTime(2024, 02, 01), new DateTime(2024, 05, 01)));
            AltaPago(new Recurrente(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Almuerzo"), BuscarUsuarioPorCorreo("marrod@laempresa.com"), "Almuerzo diario", 75.50, new DateTime(2024, 01, 15), new DateTime(2024, 04, 15)));
            AltaPago(new Recurrente(MetodoDePago.CREDITO, BuscarGastoPorNombre("Peaje"), BuscarUsuarioPorCorreo("soffer@laempresa.com"), "Peajes en ruta", 210.00, new DateTime(2024, 03, 01), new DateTime(2024, 07, 01)));
            AltaPago(new Recurrente(MetodoDePago.DEBITO, BuscarGastoPorNombre("Viáticos"), BuscarUsuarioPorCorreo("dieper@laempresa.com"), "Viáticos de viaje", 480.25, new DateTime(2024, 02, 10), new DateTime(2024, 08, 10)));

            // === PAGOS CON CUOTAS >10 (6) ===
            AltaPago(new Recurrente(MetodoDePago.CREDITO, BuscarGastoPorNombre("Internet"), BuscarUsuarioPorCorreo("vallop@laempresa.com"), "Servicio de internet", 120.00, new DateTime(2024, 01, 01), new DateTime(2025, 01, 01)));
            AltaPago(new Recurrente(MetodoDePago.DEBITO, BuscarGastoPorNombre("Teléfono"), BuscarUsuarioPorCorreo("nicsil@laempresa.com"), "Plan de celular", 95.00, new DateTime(2024, 02, 01), new DateTime(2025, 02, 01)));
            AltaPago(new Recurrente(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Capacitación"), BuscarUsuarioPorCorreo("camtor@laempresa.com"), "Curso de liderazgo", 450.00, new DateTime(2024, 03, 01), new DateTime(2025, 03, 01)));
            AltaPago(new Recurrente(MetodoDePago.CREDITO, BuscarGastoPorNombre("Material de Oficina"), BuscarUsuarioPorCorreo("aguram@laempresa.com"), "Compra de insumos", 65.00, new DateTime(2024, 04, 01), new DateTime(2025, 04, 01)));
            AltaPago(new Recurrente(MetodoDePago.DEBITO, BuscarGastoPorNombre("Mantenimiento Vehículo"), BuscarUsuarioPorCorreo("flomar@laempresa.com"), "Revisión técnica", 500.00, new DateTime(2024, 05, 01), new DateTime(2025, 05, 01)));
            AltaPago(new Recurrente(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Estacionamiento"), BuscarUsuarioPorCorreo("tomsan@laempresa.com"), "Estacionamiento privado", 300.00, new DateTime(2024, 06, 01)));

            // === PAGOS CON CUOTAS ENTRE 6-9 (7) ===
            AltaPago(new Recurrente(MetodoDePago.CREDITO, BuscarGastoPorNombre("Combustible"), BuscarUsuarioPorCorreo("carveg@laempresa.com"), "Carga mensual", 180.00, new DateTime(2024, 07, 01), new DateTime(2025, 02, 01)));
            AltaPago(new Recurrente(MetodoDePago.DEBITO, BuscarGastoPorNombre("Almuerzo"), BuscarUsuarioPorCorreo("fedcru@laempresa.com"), "Menú ejecutivo", 60.00, new DateTime(2024, 08, 01), new DateTime(2025, 03, 01)));
            AltaPago(new Recurrente(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Peaje"), BuscarUsuarioPorCorreo("julmor@laempresa.com"), "Peajes semanales", 220.00, new DateTime(2024, 09, 01), new DateTime(2025, 04, 01)));
            AltaPago(new Recurrente(MetodoDePago.CREDITO, BuscarGastoPorNombre("Viáticos"), BuscarUsuarioPorCorreo("mather@laempresa.com"), "Viáticos regionales", 410.00, new DateTime(2024, 10, 01), new DateTime(2025, 05, 01)));
            AltaPago(new Recurrente(MetodoDePago.DEBITO, BuscarGastoPorNombre("Internet"), BuscarUsuarioPorCorreo("antsua@laempresa.com"), "Internet corporativo", 130.00, new DateTime(2024, 11, 01), new DateTime(2025, 06, 01)));
            AltaPago(new Recurrente(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Teléfono"), BuscarUsuarioPorCorreo("sebnav@laempresa.com"), "Teléfono fijo", 85.00, new DateTime(2024, 12, 01), new DateTime(2025, 07, 01)));
            AltaPago(new Recurrente(MetodoDePago.CREDITO, BuscarGastoPorNombre("Capacitación"), BuscarUsuarioPorCorreo("paucas@laempresa.com"), "Seminario técnico", 470.00, new DateTime(2025, 01, 01)));

            // === PAGOS CON CUOTAS ENTRE 1-5 (7) ===
            AltaPago(new Recurrente(MetodoDePago.DEBITO, BuscarGastoPorNombre("Material de Oficina"), BuscarUsuarioPorCorreo("brumol@laempresa.com"), "Papelería básica", 55.00, new DateTime(2025, 02, 01), new DateTime(2025, 06, 01)));
            AltaPago(new Recurrente(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Mantenimiento Vehículo"), BuscarUsuarioPorCorreo("mildom@laempresa.com"), "Cambio de aceite", 110.00, new DateTime(2025, 03, 01), new DateTime(2025, 07, 01)));
            AltaPago(new Recurrente(MetodoDePago.CREDITO, BuscarGastoPorNombre("Estacionamiento"), BuscarUsuarioPorCorreo("gonrio@laempresa.com"), "Estacionamiento ocasional", 45.00, new DateTime(2025, 04, 01), new DateTime(2025, 08, 01)));
            AltaPago(new Recurrente(MetodoDePago.DEBITO, BuscarGastoPorNombre("Combustible"), BuscarUsuarioPorCorreo("rocaco@laempresa.com"), "Nafta semanal", 140.00, new DateTime(2025, 05, 01), new DateTime(2025, 09, 01)));
            AltaPago(new Recurrente(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Almuerzo"), BuscarUsuarioPorCorreo("juaped@laempresa.com"), "Almuerzo de equipo", 95.00, new DateTime(2025, 06, 01), new DateTime(2025, 10, 01)));
            AltaPago(new Recurrente(MetodoDePago.CREDITO, BuscarGastoPorNombre("Peaje"), BuscarUsuarioPorCorreo("lucgom@laempresa.com"), "Peaje urbano", 60.00, new DateTime(2025, 07, 01), new DateTime(2025, 11, 01)));
            AltaPago(new Recurrente(MetodoDePago.DEBITO, BuscarGastoPorNombre("Viáticos"), BuscarUsuarioPorCorreo("marrod@laempresa.com"), "Viáticos cortos", 250.00, new DateTime(2025, 08, 01)));




            // === PAGOS ÚNICOS (17) ===
            AltaPago(new Unico(MetodoDePago.CREDITO, BuscarGastoPorNombre("Estacionamiento"), BuscarUsuarioPorCorreo("juaped@laempresa.com"), "Estacionamiento de Autos", 320.75, new DateTime(2025, 03, 22), 102133));
            AltaPago(new Unico(MetodoDePago.DEBITO, BuscarGastoPorNombre("Combustible"), BuscarUsuarioPorCorreo("lucgom@laempresa.com"), "Carga de nafta", 150.00, new DateTime(2025, 03, 23), 102134));
            AltaPago(new Unico(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Almuerzo"), BuscarUsuarioPorCorreo("marrod@laempresa.com"), "Almuerzo ejecutivo", 75.50, new DateTime(2025, 03, 24), 102135));
            AltaPago(new Unico(MetodoDePago.CREDITO, BuscarGastoPorNombre("Peaje"), BuscarUsuarioPorCorreo("soffer@laempresa.com"), "Peaje en ruta", 210.00, new DateTime(2025, 03, 25), 102136));
            AltaPago(new Unico(MetodoDePago.DEBITO, BuscarGastoPorNombre("Viáticos"), BuscarUsuarioPorCorreo("dieper@laempresa.com"), "Viáticos por reunión", 480.25, new DateTime(2025, 03, 26), 102137));
            AltaPago(new Unico(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Material de Oficina"), BuscarUsuarioPorCorreo("vallop@laempresa.com"), "Compra de papel y lapiceras", 65.00, new DateTime(2025, 03, 27), 102138));
            AltaPago(new Unico(MetodoDePago.CREDITO, BuscarGastoPorNombre("Internet"), BuscarUsuarioPorCorreo("nicsil@laempresa.com"), "Pago mensual de internet", 120.00, new DateTime(2025, 03, 28), 102139));
            AltaPago(new Unico(MetodoDePago.DEBITO, BuscarGastoPorNombre("Teléfono"), BuscarUsuarioPorCorreo("camtor@laempresa.com"), "Recarga de celular", 95.00, new DateTime(2025, 03, 29), 102140));
            AltaPago(new Unico(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Capacitación"), BuscarUsuarioPorCorreo("aguram@laempresa.com"), "Curso de Excel", 450.00, new DateTime(2025, 03, 30), 102141));
            AltaPago(new Unico(MetodoDePago.CREDITO, BuscarGastoPorNombre("Mantenimiento Vehículo"), BuscarUsuarioPorCorreo("flomar@laempresa.com"), "Cambio de neumáticos", 500.00, new DateTime(2025, 03, 31), 102142));
            AltaPago(new Unico(MetodoDePago.DEBITO, BuscarGastoPorNombre("Estacionamiento"), BuscarUsuarioPorCorreo("tomsan@laempresa.com"), "Estacionamiento por evento", 300.00, new DateTime(2025, 04, 01), 102143));
            AltaPago(new Unico(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Combustible"), BuscarUsuarioPorCorreo("carveg@laempresa.com"), "Carga de combustible", 180.00, new DateTime(2025, 04, 02), 102144));
            AltaPago(new Unico(MetodoDePago.CREDITO, BuscarGastoPorNombre("Almuerzo"), BuscarUsuarioPorCorreo("fedcru@laempresa.com"), "Almuerzo de equipo", 60.00, new DateTime(2025, 04, 03), 102145));
            AltaPago(new Unico(MetodoDePago.DEBITO, BuscarGastoPorNombre("Peaje"), BuscarUsuarioPorCorreo("julmor@laempresa.com"), "Peaje urbano", 220.00, new DateTime(2025, 04, 04), 102146));
            AltaPago(new Unico(MetodoDePago.EFECTIVO, BuscarGastoPorNombre("Viáticos"), BuscarUsuarioPorCorreo("mather@laempresa.com"), "Viáticos por capacitación", 410.00, new DateTime(2025, 04, 05), 102147));
            AltaPago(new Unico(MetodoDePago.CREDITO, BuscarGastoPorNombre("Internet"), BuscarUsuarioPorCorreo("antsua@laempresa.com"), "Internet de oficina", 130.00, new DateTime(2025, 04, 06), 102148));
            AltaPago(new Unico(MetodoDePago.DEBITO, BuscarGastoPorNombre("Teléfono"), BuscarUsuarioPorCorreo("sebnav@laempresa.com"), "Pago de factura móvil", 85.00, new DateTime(2025, 04, 07), 102149));


        }

        #endregion


        #region METODOS DE USUARIO

        public void AltaUsuario(Usuario unUsuario)
        {
            if (unUsuario == null) throw new Exception("El objecto usuario no puede ser nulo.");
            
            string correo = GenerarCorreo(unUsuario);
            unUsuario.Email = correo.ToLower();
            unUsuario.Validar();
            _usuarios.Add(unUsuario);
        }


        public Usuario BuscarUsuarioPorCorreo(string correo)
        {
            string elCorreo = correo.ToLower();
            Usuario buscado = null;
            int i = 0;
            while (buscado == null && i < _usuarios.Count)
            {
                if (_usuarios[i].Email == elCorreo) buscado = _usuarios[i];
                i++;
            }

            return buscado;
        }


        /// <summary>
        /// 
        /// Obtengo un lista de usuarios que pertenecen a un Equipo
        /// el parametro lo obtengo del Equipo de ese usuario.
        /// 
        /// </summary>
        /// <param name="u">
        /// 
        /// el objeto Usuario donde se obtiene el equipo.
        /// 
        /// </param>
        /// <returns>
        /// 
        /// Devuelve un listado de los usuarios que pertenecen al Equipo
        /// y se devuelve ordenados que se determina en la clase Usuario.
        /// 
        /// </returns>
        /// <exception cref="Exception">
        /// 
        /// Cuando el objeto Equipo no Existe.
        /// 
        /// </exception>
        public List<Usuario> UsuariosPorEquipo(Usuario u)
        {
            Equipo elEquipo = EquipoPorId(u.Equipo.IdEquipo);
            if (elEquipo == null) throw new Exception("El Equipo no existe.");

            List<Usuario> listado = new List<Usuario>();
            foreach(Usuario uBuscado in _usuarios)
            {
                if(uBuscado.Equipo.Equals(elEquipo) && !u.Equals(uBuscado)) listado.Add(uBuscado);  
            }
            listado.Sort();
            return listado;
        }

        #endregion

        #region METODOS DE EQUIPO
        public void AltaEquipo(Equipo unEquipo)
        {
            if (unEquipo == null) throw new Exception("El objecto Equipo no puede ser nulo.");
            unEquipo.Validar();
            _equipos.Add(unEquipo);
        }

        public Equipo EquipoPorId(int id)
        {
            Equipo buscado = null;
            int i = 0;
            while (buscado == null && i < _equipos.Count)
            {
                if (_equipos[i].IdEquipo == id) buscado = _equipos[i];
                i++;
            }

            return buscado;
        }

        #endregion

        #region METODOS DE GASTOS

        public void AltaGasto(Gasto unGasto)
        {
            if (unGasto == null) throw new Exception("El objecto Gasto no puede ser nulo.");
            unGasto.Validar();
            
            _gastos.Add(unGasto);
        }
        public Gasto BuscarGastoPorNombre(string nombre)
        {
            Gasto buscado = null;
            int i = 0;
            while (buscado == null && i < _gastos.Count)
            {
                if (_gastos[i].Nombre == nombre) buscado = _gastos[i];
                i++;
            }

            return buscado;
        }

        public void GastoTienePagos(Gasto g)
        {
            foreach(Pago p in _pagos)
            {
                if (p.TienePago(g)) throw new Exception("El Gasto Tiene Pagos.");
            }
        }

        
      
        /// <summary>
        /// 
        /// Se edita los datos de un Gasto existente.
        /// Busco al gasto por el Nombre en el sistema.
        /// Si los datos nuevos son validos, se actualiza.
        /// 
        /// </summary>
        /// <param name="nombreViejo">
        /// Nombre viejo (original) del gasto que esta en el sistema.</param>
        /// <param name="nombre">
        /// Nuevo nombre para cambiar.</param>
        /// <param name="descripcion">
        ///  La Nueva descripción para cambiar.</param>
        /// <exception cref="Exception">
        /// 
        /// Se lanza cuando el nombre Viejo es vacío, 
        /// cuando el nuevo nombre o la descripción son vacíos, 
        /// Si el Objeto gasto buscado por Nombre Viejo es nulo.
        /// Si ya existe otro gasto con ese nombre.
        /// 
        /// </exception>
        public void EditoGasto(string nombreViejo, string nombre, string descripcion)
        {
            if (string.IsNullOrEmpty(nombreViejo)) throw new Exception("Nombre Original no puede ser Vacio");
            if (string.IsNullOrEmpty(nombre)) throw new Exception("Nombre modificado no puede ser Vacio");
            if (string.IsNullOrEmpty(descripcion)) throw new Exception("Descripcion modificada no puede ser Vacia");
            
            Gasto gViejo = BuscarGastoPorNombre(nombreViejo);
            if (gViejo == null) throw new Exception("El Gasto Viejo No Exite.");

            if (gViejo.Nombre != nombre)
            {
                Gasto buscoGastoNuevo = BuscarGastoPorNombre(nombre);
                if (buscoGastoNuevo != null) throw new Exception($"Ya exite el Gasto con el {nombre}. Intente Nuevamente");
                
            }
                     
            gViejo.Nombre = nombre;
            gViejo.Descripcion = descripcion;
            
        }


        public void EliminarGasto(string nombre)
        {
            if (string.IsNullOrEmpty(nombre)) throw new Exception("Nombre del Gasto no Puede ser vacio.");
            Gasto elGasto = BuscarGastoPorNombre(nombre);
            if (elGasto == null) throw new Exception("El Gasto seleccionado no Existe en el Sistema.");
            GastoTienePagos(elGasto);
            _gastos.Remove(elGasto);
        }

        #endregion

        #region METODOS DE PAGOS


        public void AltaPago(Pago unPago)
        {
            if (unPago == null) throw new Exception("El objecto Pago no puede ser nulo.");
            unPago.Validar();

            _pagos.Add(unPago);
        }


        /// <summary>
        /// 
        /// Obtener una lista de todos los pagos que realizo un usuario.
        /// Primero se identifica al Usuario por su correo Electronico.
        /// Se recorre toda la lista de Pagos y creo una nueva lista de pagos 
        /// pero solo si se confirma que pertenece al usuario
        /// 
        /// </summary>
        /// <param name="correo">
        /// 
        /// El Correo del usuario para obtener los pagos.
        /// 
        /// </param>
        /// <returns>
        /// 
        /// Devuelve un listado de Pagos hechos por el Usuario. 
        /// 
        /// </returns>
        /// <exception cref="Exception">
        /// 
        /// Cuando el usuario no Existe.
        /// 
        /// </exception>
        public List<Pago> PagosPorUsuario(string correo)
        {
            List<Pago> listado = new List<Pago>();

            Usuario elUsuario = BuscarUsuarioPorCorreo(correo);
            if (elUsuario == null) throw new Exception("Usuario no Existe");
            foreach (Pago p in _pagos)
            {
                if (p.PagoEsDeUsuario(elUsuario)) listado.Add(p);
            }
            listado.Sort(); // Mayor a Menor DESC
            return listado;
        }

        public List <Pago> PagosMensualPorUsuario(Usuario u)
        {
            int mes = DateTime.Now.Month;
            int year = DateTime.Now.Year;
            List<Pago> listado = new List<Pago>();

            foreach (Pago p in PagosPorUsuario(u.Email))
            {
                if (p.EsDelMes(mes, year)) listado.Add(p);
            }
            listado.Sort();
            return listado;
        }
        public double TotalPagosMensual(Usuario u)
        {
            int mes = DateTime.Now.Month;
            int year = DateTime.Now.Year;
            double total = 0;
            foreach (Pago p in PagosPorUsuario(u.Email))
            {
                if (p.EsDelMes(mes, year)) total += p.MontoTotal(); 
            }

            return total;
        }

        public List<Pago> PagosMensualPorEquipo(Usuario u, int mes, int year)
        {
            if (u == null) throw new Exception("Usuario no puede ser nulo.");
            
            List<Pago> listadoPagos = new List<Pago>();
            
            foreach(Pago p in _pagos)
            {
                
                if (p.Usuario.Equipo.Equals(u.Equipo) && p.EsDelMes(mes, year)) listadoPagos.Add(p);

            }
            listadoPagos.Sort();
            return listadoPagos;
        }


        #endregion


        #region METODOS GENERALES

        /// <summary>
        /// 
        /// Aca Genero un Correo Automatico con los cant de letras (3) de datos del Nombre y Apellido.
        /// nombre+apellido@laempresa.com,
        /// Si usuario Existe se empieza a agregar un numero nombre+apellido+numero@laempresa.com
        /// 
        /// </summary>
        /// <param name="elUsuario">
        /// 
        /// El objeto Usuario donde se recibe la informacion y se le asgnamos el correo.
        /// 
        /// </param>
        /// <returns>
        /// 
        /// Devuelve el correo electrónico generado para el usuario.
        /// 
        /// </returns>
        /// 
        /// <exception cref="Exception">
        /// 
        /// Si el Objeto Usuario era nulo, nos da aviso de la Exception. 
        /// 
        /// </exception>

        public string GenerarCorreo(Usuario elUsuario)
        {
            if (elUsuario == null) throw new Exception("El usuario no puede ser nulo");

            string crearEmail = "";
            string nombre = PalabraReducida(elUsuario.Nombre.ToLower(), 3);
            string apellido = PalabraReducida(elUsuario.Apellido.ToLower(), 3);
            string dominio = "@laempresa.com";

            int num = 1;
            crearEmail = nombre + apellido + dominio;
            elUsuario.Email = crearEmail;

            while (_usuarios.Contains(elUsuario))
            {
                crearEmail = nombre + apellido + num + dominio;
                elUsuario.Email = crearEmail;
                num++;
            }

            return crearEmail;

        }



        /// <summary>
        /// 
        /// Aca Puedo reducir palabras (string) Con la cantidad que quiero de letras. 
        /// Contando de la primera.
        /// 
        /// </summary>
        /// <param name="palabra">
        /// 
        /// La palabra es el string a reducir.
        /// 
        /// </param>
        /// <param name="num">
        /// 
        /// El numero Con la cantidad de las primeras letras que se quiere de ese string
        /// 
        /// </param>
        /// 
        /// <returns>
        /// 
        /// Se devuela un String con la palabra reducida.
        /// 
        /// </returns>
        /// 
        /// <exception cref="Exception">
        /// 
        /// Cuando el string "palabra" es vacio. 
        /// Cuando el int "num" es 0 o menor.
        /// 
        /// </exception>
        /// 
        public string PalabraReducida(string palabra, int num)
        {
            if (string.IsNullOrEmpty(palabra)) throw new Exception("Palabra a reducir no puede ser vacia.");
            if (num <= 0) throw new Exception("El numero de cantidad de letras tiene que ser mayor a 0");
            string reducida = "";
            
            for(int x = 0; x < num && x < palabra.Length; x++)
            {
               
                reducida += palabra[x];
            }

            return reducida;
        }

        public Usuario Login(string email, string pass)
        {
            Usuario buscado = null;
            int x = 0;
            while (buscado == null && x < _usuarios.Count) 
            {

                if (_usuarios[x].Email == email && _usuarios[x].Pass == pass) buscado = _usuarios[x];
                x++;
            }

            return buscado;
        }
        
        #endregion

    }
}
