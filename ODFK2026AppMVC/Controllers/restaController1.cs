using Microsoft.AspNetCore.Mvc;

namespace ODFK2026AppMVC.Controllers
{
    public class RestaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Restar(double num1, double num2)
        {
            double resultado = num1 - num2;
            ViewBag.Resultado = resultado;

            return View("Index");
        }
    }
}