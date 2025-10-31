using Dominio;
using System.Globalization;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;



namespace Consola
{
    internal class Program
    {

        private static Sistema miSistema;
        static void Main(string[] args)
        {

            miSistema = new Sistema();
            
            string opcion = "";
            while (opcion != "0")
            {
                MostrarMenu();
                opcion = LeerTexto("Ingrese una opcion --> ");
            
                switch (opcion)
                {
                    case "1":
                        ListadoDeUsuarios();
                        break;
                    case "2":
                        ListadoPagosPorUsuario();
                        break;
                    case "3":
                        AltaDeUsuario();
                        break;
                    case "4":
                        ListadoDeUsuariosPorEquipo();
                        break;
                    case "5":
                        //ListadoDePagosMensual();
                        break;
                    case "0":
                        Console.WriteLine("Saliendo ...");
                        break;
                    case "test":
                        Test();
                        break;
                    default:
                        MostrarError("ERROR: Opcion invalida");
                        PressToContinue();
                        break;

                }
            }
            
            static void MostrarMenu()
            {
                Console.Clear();
                MostrarMensajeColorMenu(ConsoleColor.Cyan, "****************");
                MostrarMensajeColorMenu(ConsoleColor.Cyan, "      MENU      ");
                MostrarMensajeColorMenu(ConsoleColor.Cyan, "****************");
                Console.WriteLine();
                Console.WriteLine("1 - Listado de Todos los Usuarios");
                Console.WriteLine("2 - Listado de Pagos por Usuario");
                Console.WriteLine("3 - Alta de Usuario");
                Console.WriteLine("4 - Listado de Usuarios por Equipo");
                Console.WriteLine("0 - Salir");
            }


            static void ListadoDeUsuarios()
            {
                // TITULO
                Console.Clear();
                MostrarMensajeColor(ConsoleColor.Yellow, "Listado de Usuarios");
                Console.WriteLine();


                try
                {
                    List<Usuario> losUsuarios = miSistema.Usuarios;
                    if (losUsuarios.Count == 0) throw new Exception("No se Encontraron Usuarios en el Sistema");
                   
                    foreach (Usuario u in losUsuarios)
                    {
                        Console.WriteLine(u);
                    }
                    
                }
                catch (Exception ex)
                {
                    MostrarError(ex.Message);

                }

                PressToContinue();

            }

            static void ListadoPagosPorUsuario()
            {
                // TITULO
                Console.Clear();
                MostrarMensajeColor(ConsoleColor.Yellow, "Listado de Pagos por Usuario");
                Console.WriteLine();


                try
                {
                    string correo = LeerTexto("Escriba el correo de un usuario.");
                    if (string.IsNullOrEmpty(correo)) throw new Exception("correo no Puede estar vacio.");
                    if (miSistema.BuscarUsuarioPorCorreo(correo) == null) throw new Exception("Usuario no exite en el sistema.");
                    
                    List<Pago> losPagos = miSistema.PagosPorUsuario(correo);
                    
                    if (losPagos.Count == 0) throw new Exception("No se Encontraron pagos en el Sistema");

                    foreach (Pago p in losPagos)
                    {
                        Console.WriteLine(p);
                    }

                }
                catch (Exception ex)
                {
                    MostrarError(ex.Message);

                }

                PressToContinue();
            }

            static void AltaDeUsuario()
                {
                // TITULO
                Console.Clear();
                MostrarMensajeColor(ConsoleColor.Yellow, "Alta de Usuario");
                Console.WriteLine();

                string nombre = LeerTexto("Ingrese Nombre: ");
                string apellido = LeerTexto("Ingrese Apellido: ");
                string contrasenia = LeerTexto("Ingrese una Contraseña: ");
                Console.WriteLine();
                Equipo equipo = LeerEquipo();
                Console.WriteLine();
                DateTime fechaIngreso = LeerFecha("Ingrese Fecha de Ingreso.");
                string correo = "";
                try
                {
                    if (string.IsNullOrEmpty(nombre)) throw new Exception("Nombre no puede estar vacio");
                    if (string.IsNullOrEmpty(apellido)) throw new Exception("Apellido no puede estar vacio");
                    if (string.IsNullOrEmpty(contrasenia) || contrasenia.Length < 8) throw new Exception("Cantraseña debe tener al menos 8 caracteres.");
                    if (equipo == null) throw new Exception("Equipo no puede ser nulo");
                    if (fechaIngreso == DateTime.MinValue) throw new Exception("Ingresar una Fecha correcta.");

                    Usuario nuevoUsuario = new Usuario(nombre, apellido, contrasenia, correo, equipo, fechaIngreso);
                    
                    miSistema.AltaUsuario(nuevoUsuario);
                    Console.WriteLine();
                    Console.WriteLine("Usuario fue creado exitosamente.");
                    Console.WriteLine();
                    Console.WriteLine($"Nombre y Apellido : {nombre} {apellido}");
                    Console.WriteLine($"Correo : {nuevoUsuario.Email}");
                    Console.WriteLine($"Equipo : {equipo.Nombre}");
                    Console.WriteLine($"Fecha : {fechaIngreso:dd/MM/yyyy}");

                } 
                 catch (Exception ex)
                {
                    MostrarError(ex.Message);
                }

                PressToContinue();
                
            }




            static void ListadoDeUsuariosPorEquipo()
            {
                // TITULO
                Console.Clear();
                MostrarMensajeColor(ConsoleColor.Yellow, "Listado de Usuarios por Equipo");
                Console.WriteLine();

                List<Equipo> losEquipos = miSistema.Equipos;
                foreach(Equipo e in losEquipos)
                {
                    Console.WriteLine(e);
                }
                int equipoNro = LeerEntero("Ingrese el numero del Equipo");
                Console.WriteLine();
                Console.WriteLine();
                
                try
                {
                    if (equipoNro <= 0 || equipoNro > losEquipos.Count) throw new Exception("El Numero de Equipo Tiene que ser numero y estar dentro de la Lista de Equipos.");
                    List<Usuario> losUsuarios = miSistema.UsuariosPorEquipo(equipoNro);
                    if (losUsuarios.Count == 0) throw new Exception("No se encontraron Usuarios en el mes seleccionado.");
                    foreach (Usuario u in losUsuarios)
                    {
                        Console.WriteLine(u);
                    }
                    

                }
                catch (Exception ex)
                {
                    MostrarError(ex.Message);

                }

                PressToContinue();
            }



            #region Metodos Generales

            static string LeerTexto(string mensaje)
            {
                Console.Write(mensaje);
                string datos = Console.ReadLine();
                return datos;
            }

            static int LeerEntero(string mensaje)
            {
                int mes = 0;
                Console.WriteLine(mensaje);
                string mesString = Console.ReadLine();

                while(!int.TryParse(mesString, out mes))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR");
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.Write($"Ingrese un numero correcto. {mensaje}");
                    mesString = Console.ReadLine();
                }
                
                return mes;
            }

            static DateTime LeerFecha(string mensaje)
            {
                bool exito = false;
                DateTime fecha = new DateTime();

                while (!exito)
                {
                    if (!exito)
                    {
                        Console.WriteLine(mensaje + "[DD/MM/YYYY]: ");
                        
                        exito = true;
                    }
                    
                    exito = DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha); 

                    if (!exito) MostrarError("Debe ingresar Fecha con formato DD/MM/YYYY.");
                }
                return fecha;
            }


            static Equipo LeerEquipo()
            {
                bool exito = false;
                Equipo miEquipo = null;

                while(!exito)
                {
                    Console.WriteLine("Seleccione un Equipo a partir de su id.");
                    Console.WriteLine();
                    List<Equipo> listado = miSistema.Equipos;
                    foreach(Equipo e in listado)
                    {
                        Console.WriteLine(e);       
                    }
                    Console.WriteLine();
                    int id = LeerEntero("Seleccione numero de Equipo: ");
                    Equipo elEquipo = miSistema.EquipoPorId(id);
                    if (elEquipo != null) 
                    {
                        miEquipo = elEquipo;
                        exito = true;

                    } else
                    {
                        MostrarError("Seleccione un Equipo Valido.");
                    }


                }
                return miEquipo;
            }




            static void PressToContinue()
            {
                Console.WriteLine();
                Console.WriteLine("Presione Cualquier Tecla para Continuar..");
                Console.ReadKey();
            }

            #endregion

            #region Colores 

            static void MostrarError(string mensaje)
            {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(mensaje);
            Console.ForegroundColor = ConsoleColor.Gray;
            }

            static void MostrarMensajeColorMenu(ConsoleColor color1, string mensaje)
            {
                Console.ForegroundColor = color1;
                Console.WriteLine(mensaje);
                Console.ForegroundColor = ConsoleColor.Gray;
            }

            static void MostrarMensajeColor(ConsoleColor color1, string mensaje)
            {
                Console.ForegroundColor = color1;
                Console.WriteLine(mensaje);
                Console.ForegroundColor = ConsoleColor.Gray;
            }

            #endregion

            static void Test()
            {
                Console.Clear();

                Console.WriteLine("Test Area");
                Console.WriteLine("");

                Console.WriteLine("Listado de Equipos");
                List<Equipo> losEquipos = miSistema.Equipos;
                if (losEquipos.Count == 0) throw new Exception("No se Encontraron Equipos en el Sistema");

                foreach (Equipo e in losEquipos)
                {
                    Console.WriteLine(e);
                }
                PressToContinue();
            }
            /*

            static void ListadoDePagosMensual()
            {
                // TITULO
                Console.Clear();
                MostrarMensajeColor(ConsoleColor.Yellow, "Listado de Pagos Mensual");
                Console.WriteLine();

                
                try
                {
                    int mes = LeerEntero("Ingrese el numero del mes:");
                    if (mes < 1 || mes > 12) throw new Exception("Mes incorrecte, ingrese mes correcto entre 1 y 12");
                    List<Gasto> losGastosMensuales = miSistema.ListarGastosMensual(mes);
                    if (losGastosMensuales.Count == 0) throw new Exception("No se encontraron Gastos en el mes seleccionado.");
                    foreach(Gasto g in losGastosMensuales)
                    {
                        Console.WriteLine(g);
                    }

                }
                catch (Exception ex)
                {
                    MostrarError(ex.Message);

                }

                PressToContinue();
            }
            */
        }
    }
}
