using Dominio;

using Microsoft.AspNetCore.Mvc;

namespace Obligatorio2.Controllers
{
    public class UsuariosController : Controller
    {

        Sistema miSistema = Sistema.Instancia;
        
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("rol") != null) return RedirectToAction("Perfil", "Usuarios");
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string pass)
        {
            if (HttpContext.Session.GetString("rol") != null) return View("Denegada");
            try
            {
                Usuario u = miSistema.Login(email, pass);
                if (u == null) throw new Exception("Usuario y/o Contraseña incorrecta. Intente Nuevamente");
                
                // Guardo la session si es exitosa.
                HttpContext.Session.SetString("email", u.Email);
                HttpContext.Session.SetString("rol", u.Rol.ToString());
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Perfil()
        {
            /*
            if (HttpContext.Session.GetString("email") == null)
            {
                return View("Denegada");
            }
            else if (HttpContext.Session.GetString("rol") == "Empleado")
            {
                Usuario u = miSistema.BuscarUsuarioPorCorreo(HttpContext.Session.GetString("email"));
                ViewBag.TotalPagos = miSistema.TotalPagosMensual(u);
                return View(u);
            }
            else if(HttpContext.Session.GetString("rol") == "Gerente")
            {
                Usuario u = miSistema.BuscarUsuarioPorCorreo(HttpContext.Session.GetString("email"));
                ViewBag.TotalPagos = miSistema.TotalPagosMensual(u);
                ViewBag.ListadoEquipo = miSistema.UsuariosPorEquipo(u.Equipo.IdEquipo);
                return View(u);
            }

            */
            string rol = HttpContext.Session.GetString("rol");
            string email = HttpContext.Session.GetString("email");

            if (string.IsNullOrEmpty(rol))
            {
                return View("Denegada");
            }

            Usuario u = miSistema.BuscarUsuarioPorCorreo(email);
            ViewBag.TotalPagos = miSistema.TotalPagosMensual(u);

            if (rol == "Gerente") ViewBag.ListadoEquipo = miSistema.UsuariosPorEquipo(u);
            
            return View(u);

        }

    }
}
