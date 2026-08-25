using ConversaoTemperatura.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ConversaoTemperatura.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Celsius()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Celsius(Celsius c)
        {

            c.Fahrenheit = ((c.Fahrenheit * 1,8) + 32);

            return View();
        }


        public IActionResult Kelvin()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Kelvin(Kelvin k)
        {

            T.Area = ((T.Bmaior + T.Bmenor) * T.Altura) / 2;

            ViewBag.Area = T.Area;



            return View();
        }

        public IActionResult Fahrenheit()
        {
            return View();
        }

        public IActionResult Fahrenheit(Fahrenheit f)
        {

            T.Area = ((T.Bmaior + T.Bmenor) * T.Altura) / 2;

            ViewBag.Area = T.Area;



            return View();
        }

        public IActionResult Rankinc(Rankinc r)
        {
            return View();
        }
        public IActionResult Reaumur(Reaumur re)
        {

            T.Area = ((T.Bmaior + T.Bmenor) * T.Altura) / 2;

            ViewBag.Area = T.Area;

            

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
