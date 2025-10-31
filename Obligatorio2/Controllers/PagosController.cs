using Dominio;

using Microsoft.AspNetCore.Mvc;

namespace Obligatorio2.Controllers
{
    public class PagosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
