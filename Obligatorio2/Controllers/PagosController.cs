using Dominio;

using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Options;
using Newtonsoft.Json.Linq;

namespace Obligatorio2.Controllers
{
    public class PagosController : Controller
    {
        Sistema miSistema = Sistema.Instancia;
        
        [HttpGet]
        public IActionResult PagoNuevo()
        {
            if (HttpContext.Session.GetString("rol") == null) return View("Denegada");
            ViewBag.ListadoGastos = miSistema.Gastos;
            return View();
        }

        [HttpPost]
        public IActionResult PagoNuevoUnico(string metodoDePago, string gastoNombre, string descripcion, double monto, int nroRecibo)
        {
            ViewBag.ListadoGastos = miSistema.Gastos; // Tuve que agregar esta Viewbag aca para que no me de error Gastos en formulario
            
            if (HttpContext.Session.GetString("rol") == null) return View("Denegada");
            try
            {
               
                
                Usuario u = miSistema.BuscarUsuarioPorCorreo(HttpContext.Session.GetString("email"));
                Gasto g = miSistema.BuscarGastoPorNombre(gastoNombre);
                
                DateTime fecha = DateTime.Now;
                if (u == null) throw new Exception("El Usuario seleccionado no existe en el Sistema.");
                if (g == null) throw new Exception("El Gasto seleccionado no existe en el Sistema.");
                if (!Enum.TryParse<MetodoDePago>(metodoDePago, true, out MetodoDePago mp)) throw new Exception("Metodo de Pago no Existe..");
                
                Pago elPago = new Unico(mp, g, u, descripcion, monto, fecha, nroRecibo);
                miSistema.AltaPago(elPago);
                ViewBag.Exito = "El Pago Unico Fue Realizado con Exito";
                return View("PagoNuevo");
                 
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("PagoNuevo");
            }

        }


        [HttpPost]
        public IActionResult PagoNuevoRecurrente(string tipo, string metodoDePago, string gastoNombre, string descripcion, double monto, DateTime fechaDesde, DateTime? fechaHasta)
        {
            ViewBag.ListadoGastos = miSistema.Gastos; // Tuve que agregar esta Viewbag aca para que no me de error Gastos en formulario
            if (HttpContext.Session.GetString("rol") == null) return View("Denegada");
            
            try
            {
                Usuario u = miSistema.BuscarUsuarioPorCorreo(HttpContext.Session.GetString("email"));
                Gasto g = miSistema.BuscarGastoPorNombre(gastoNombre);
                DateTime fecha = DateTime.Now;
                
                if (u == null) throw new Exception("El Usuario seleccionado no existe en el Sistema.");
                if (g == null) throw new Exception("El Gasto seleccionado no existe en el Sistema.");
                if (!Enum.TryParse<MetodoDePago>(metodoDePago, true, out MetodoDePago mp)) throw new Exception("Metodo de Pago no Existe..");

                Pago elPago = new Recurrente(mp, g, u, descripcion, monto, fechaDesde, fechaHasta);
                miSistema.AltaPago(elPago);
                ViewBag.Exito = "El Pago Recurrente Fue Realizado con Exito";
                return View("PagoNuevo");
                
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("PagoNuevo");
            }

        }





        public IActionResult Listado()
        {

            if (HttpContext.Session.GetString("rol") == null) return View("Denegada");

            Usuario u = miSistema.BuscarUsuarioPorCorreo(HttpContext.Session.GetString("email"));
            ViewBag.Listado = miSistema.PagosPorUsuario(u.Email);

            // Viewbag solo mia para testing Y probar y comprobar talvez Elimino
            ViewBag.ListadoMensual = miSistema.PagosMensualPorUsuario(u);
            return View();
        }
    }
}
