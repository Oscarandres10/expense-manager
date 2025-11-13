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
            string rol = HttpContext.Session.GetString("rol"); // Asi la uso en dos lugares pero se buca 1 ves
            
            if (string.IsNullOrEmpty(rol)) return View("Denegada"); 
            
            Usuario u = miSistema.BuscarUsuarioPorCorreo(HttpContext.Session.GetString("email"));
            ViewBag.TotalPagos = miSistema.TotalPagosMensual(u);

            if (rol == "Gerente") ViewBag.ListadoEquipo = miSistema.UsuariosPorEquipo(u);
            ViewBag.Iniciales = miSistema.PalabraReducida(u.Nombre, 1) + miSistema.PalabraReducida(u.Apellido, 1);
            return View(u);

        }

    }
}
