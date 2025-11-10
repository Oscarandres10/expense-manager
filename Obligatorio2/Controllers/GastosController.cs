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


        #region EDITAR GASTO

        [HttpGet]
        public IActionResult Editar(string nombre)
        {
            if (HttpContext.Session.GetString("rol") != "Gerente") return View("Denegada");

            try
            {
                if (string.IsNullOrEmpty(nombre)) throw new Exception("Nombre del Gasto no Puede ser vacio.");
                Gasto elGasto = miSistema.BuscarGastoPorNombre(nombre);
                if (elGasto == null) throw new Exception("El Gasto seleccionado no Existe en el Sistema.");
                return View(elGasto);
            }
            catch(Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Listado"); ;
            }
        }

        [HttpPost]
        public IActionResult Editar(string nombreViejo, string nombre, string descripcion)
        {
            if (HttpContext.Session.GetString("rol") != "Gerente") return View("Denegada");
            
            try
            {
                if (string.IsNullOrEmpty(nombreViejo)) throw new Exception("Nombre del Gasto a Modificar no Puede ser vacio.");
                if (string.IsNullOrEmpty(nombre)) throw new Exception("Nombre Nuevo del Gasto no Puede ser vacio.");
                if (string.IsNullOrEmpty(descripcion)) throw new Exception("La Descripcion Nueva del Gasto no Puede ser vacio.");
                
                miSistema.EditoGasto(nombreViejo, nombre, descripcion);
                TempData["Exito"] = $"El Gasto {nombre} fue editado correctamente.";
                return RedirectToAction("Listado");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Listado");
            }
        }

        #endregion

        #region BORRAR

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
                return RedirectToAction("Listado");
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
                TempData["Exito"] = $"El Gasto {nombre} fue eliminado correctamente.";
                return RedirectToAction("Listado");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Listado");
            }
        }

        #endregion
    }
}
