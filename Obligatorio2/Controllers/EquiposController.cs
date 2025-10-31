using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace Obligatorio2.Controllers
{
    public class EquiposController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
