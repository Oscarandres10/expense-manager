using Dominio;

using Microsoft.AspNetCore.Mvc;

namespace Obligatorio2.Controllers
{
    public class GastosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
