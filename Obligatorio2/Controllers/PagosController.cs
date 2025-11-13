using Dominio;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;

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
        public IActionResult PagoNuevoUnico(string metodoDePago, string gastoNombre, string descripcion, double monto, DateTime? fecha, int nroRecibo)
        {
            if (HttpContext.Session.GetString("rol") == null) return View("Denegada");
            try
            {
               
                
                Usuario u = miSistema.BuscarUsuarioPorCorreo(HttpContext.Session.GetString("email"));
                Gasto g = miSistema.BuscarGastoPorNombre(gastoNombre);
                
                
                if (!Enum.TryParse<MetodoDePago>(metodoDePago, true, out MetodoDePago mp)) throw new Exception("Metodo de Pago no Existe.."); 
                if (u == null) throw new Exception("El Usuario seleccionado no existe en el Sistema.");
                if (g == null) throw new Exception("El Gasto seleccionado no existe en el Sistema.");
                if (monto <= 0) throw new Exception("El monto no puede ser menor que 0.");
                if(!fecha.HasValue) throw new Exception("Debe ingresar una Fecha de Pago.");
                if (nroRecibo <= 0) throw new Exception("El nro. Recibo debe ser valido.");

                DateTime fechaPago = fecha.Value;
                Pago elPago = new Unico(mp, g, u, descripcion, monto, fechaPago, nroRecibo);
                miSistema.AltaPago(elPago);
                TempData["Exito"] = "El Pago Unico Fue Realizado con Exito";
                return RedirectToAction("PagoNuevo");
                 
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("PagoNuevo");
            }

        }


        [HttpPost]
        public IActionResult PagoNuevoRecurrente(string metodoDePago, string gastoNombre, string descripcion, double monto, DateTime fechaDesde, DateTime? fechaHasta)
        {
            if (HttpContext.Session.GetString("rol") == null) return View("Denegada");
            
            try
            {
                Usuario u = miSistema.BuscarUsuarioPorCorreo(HttpContext.Session.GetString("email"));
                Gasto g = miSistema.BuscarGastoPorNombre(gastoNombre);
                
                if (!Enum.TryParse<MetodoDePago>(metodoDePago, true, out MetodoDePago mp)) throw new Exception("Metodo de Pago no Existe..");
                if (u == null) throw new Exception("El Usuario seleccionado no existe en el Sistema.");
                if (g == null) throw new Exception("El Gasto seleccionado no existe en el Sistema.");
                if (monto <= 0) throw new Exception("El monto no puede ser menor que 0.");

                Pago elPago = new Recurrente(mp, g, u, descripcion, monto, fechaDesde, fechaHasta);
                miSistema.AltaPago(elPago);
                TempData["Exito"] = "El Pago Recurrente Fue Realizado con Exito";
                return RedirectToAction("PagoNuevo");
                
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("PagoNuevo");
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
        


        [HttpGet]
        public IActionResult ListadoEquipo()
        {
            if (HttpContext.Session.GetString("rol") != "Gerente") return View("Denegada");

            Usuario u = miSistema.BuscarUsuarioPorCorreo(HttpContext.Session.GetString("email"));

            int mes = DateTime.Now.Month;
            int anio = DateTime.Now.Year;
            ViewBag.Mes = mes;
            ViewBag.MesNombre = DateTime.Now.ToString("MMMM", new CultureInfo("es-UY")).ToUpper();
            ViewBag.Anio = anio;
            ViewBag.ListadoEquipo = miSistema.PagosMensualPorEquipo(u, mes, anio);
            ViewBag.Equipo = u.Equipo.Nombre;
            return View();
        }

        [HttpPost]
        public IActionResult ListadoEquipo(int mes, int anio)
        {
            if (HttpContext.Session.GetString("rol") != "Gerente") return View("Denegada");

            Usuario u = miSistema.BuscarUsuarioPorCorreo(HttpContext.Session.GetString("email"));

            ViewBag.Mes = mes;
            ViewBag.MesNombre = new DateTime(2000, mes, 1).ToString("MMMM", new CultureInfo("es-UY")).ToUpper();
            ViewBag.Anio = anio;
            ViewBag.ListadoEquipo = miSistema.PagosMensualPorEquipo(u, mes, anio);
            ViewBag.Equipo = u.Equipo.Nombre;
            return View();
        }
    }
}
