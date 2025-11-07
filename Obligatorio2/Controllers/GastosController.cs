using Dominio;

using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace Obligatorio2.Controllers
{
    
    public class GastosController : Controller
    {
        Sistema miSistema = Sistema.Instancia;
        public IActionResult Listado()
        {
            if (HttpContext.Session.GetString("rol") != "Gerente") return View("Denegada");
            ViewBag.Listado = miSistema.Gastos;
            return View();
        }

        public IActionResult Editar(string nombre)
        {
            try
            {
                if (string.IsNullOrEmpty(nombre)) throw new Exception("Nombre del Gasto no Puede ser vacio.");
                Gasto elGasto = miSistema.BuscarGastoPorNombre(nombre);
                if (elGasto == null) throw new Exception("El Gasto seleccionado no Existe en el Sistema.");
                return View(elGasto);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Listado");
            }
        }

        [HttpGet]
        public IActionResult Borrar(string nombre)
        {
            if (HttpContext.Session.GetString("rol") != "Gerente") return View("Denegada");
            try
            {
                if (string.IsNullOrEmpty(nombre)) throw new Exception("Nombre del Gasto no Puede ser vacio.");
                Gasto elGasto = miSistema.BuscarGastoPorNombre(nombre);
                if (elGasto == null) throw new Exception("El Gasto seleccionado no Existe en el Sistema.");
                return View(elGasto);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("");
            }
        }

        [HttpPost]
        public IActionResult BorrarGasto(string nombre)
        {
            if (HttpContext.Session.GetString("rol") != "Gerente") return View("Denegada");
            try
            {
                if (string.IsNullOrEmpty(nombre)) throw new Exception("Nombre del Gasto no Puede ser vacio.");
                Gasto elGasto = miSistema.BuscarGastoPorNombre(nombre);
                if (elGasto == null) throw new Exception("El Gasto seleccionado no Existe en el Sistema.");
                
                miSistema.EliminarGasto(nombre);
                ViewBag.Exito = $"El Gasto {nombre} fue eliminado correctamente.";
                return RedirectToAction("Listado");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Listado");
            }
        }
    }
}
