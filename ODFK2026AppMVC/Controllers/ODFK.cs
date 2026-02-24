
using Microsoft.AspNetCore.Mvc;

namespace ODFK2026AppMVC.Controllers
{
    public class DivisionController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(double numero1, double numero2)
        {
            if (numero2 == 0)
            {
                ViewBag.Error = "No se puede dividir entre cero";
            }
            else
            {
                double resultado = numero1 / numero2;
                ViewBag.Resultado = resultado;
            }

            return View();
        }
    }
}