using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Clinic.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Index1()
        {
            return View();
        }
        public IActionResult Index2()
        {
            return View();
        }
      
        public IActionResult Index3()
        {
            return View();
        }
        public IActionResult Index4()
        {
            return View();
        }
        public IActionResult Index5()
        {
            return View();
        }
        public IActionResult Index6()
        {
            return View();
        }
        public IActionResult Index7()
        {
            return View();
        }
        public IActionResult Index8()
        {
            return View();
        }
        public IActionResult Index9()
        {
            var Name = HttpContext.Session.GetString("Name");
            if (string.IsNullOrEmpty(Name))
            {
                return RedirectToAction("Login", "Patients");
            }
            return View();
        }
        public IActionResult Index10()
        {
          
            return View();
        }
        public IActionResult Index11()
        {
            return View();
        }
        public IActionResult Index12()
        {
            return View();
        }
        public IActionResult Index13()
        {
            return View();
        }
        public IActionResult Index14()
        {
            return View();
        }
        public IActionResult Index15()
        {
            return View();
        }
        public IActionResult Index16()
        {
            return View();
        }
    }
}
