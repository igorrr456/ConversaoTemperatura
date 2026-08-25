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

            c.Fahrenheit = ((c.Valor * 1.8) + 32);
        
            c.Kelvin = c.Valor + 273.15;
            
            c.Reaumur = c.Valor * 0.8;
    
            c.Rankinc = ((c.Valor * 1.8) + 491.67 );


            ViewBag.Celsius = c.Valor;
            ViewBag.Fahrenheit = c.Fahrenheit;
            ViewBag.Kelvin = c.Kelvin;
            ViewBag.Reaumur = c.Reaumur;
            ViewBag.Rankine = c.Rankinc;

            return View(c);
        }


        public IActionResult Kelvin()
        {
            return View();
        }

       
        [HttpPost]
        public IActionResult Kelvin(Kelvin k)
        {
            k.Fahrenheit = (k.Valor * 1.8) - 459.67;
            k.Celsius = k.Valor - 273.15;
            k.Reaumur = k.Celsius * 0.8;
            k.Rankinc = k.Valor * 1.8;

            ViewBag.Fahrenheit = k.Fahrenheit;
            ViewBag.Celsius = k.Celsius;
            ViewBag.Reaumur = k.Reaumur;
            ViewBag.Rankine = k.Rankinc;

            return View(k);
        }

        public IActionResult Fahrenheit()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Fahrenheit(Fahrenheit f)
        {
            f.Kelvin = (f.Valor + 459.67) / 1.8;
            f.Rankinc = f.Valor + 459.67;
            f.Celsius = (f.Valor - 32) / 1.8;
            f.Reaumur = (f.Valor - 32) / 2.25;

            ViewBag.Kelvin = f.Kelvin;
            ViewBag.Rankine = f.Rankinc;
            ViewBag.Celsius = f.Celsius;
            ViewBag.Reaumur = f.Reaumur;

            return View(f);
        }

        public IActionResult Conversao()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Conversao(Temperatura t)
        {
            t.Calcular();
            return View(t);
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
