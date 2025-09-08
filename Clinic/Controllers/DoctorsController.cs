using Clinic.Data;
using Clinic.Models;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Controllers
{
    public class DoctorsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        private readonly ApplicationDBcontext _context;



        public DoctorsController(ApplicationDBcontext context)
        {
            this._context = context;

        }
        [HttpGet]
        public IActionResult SignUP()
        {
            return View(new Doctor());
        }
        [HttpPost]
        public IActionResult SignUP(Doctor doctor)

        {
            if (ModelState.IsValid)
            {
                _context.Doctors.Add(doctor);
                _context.SaveChanges();
                return RedirectToAction("login", "Doctors");

            }
            return View(doctor);

        }

        [HttpGet]
        public IActionResult login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult login(Doctor model)
        {
            if (ModelState.IsValid)
            {
                var doctor = _context.Doctors.FirstOrDefault(u => u.Email == model.Email);
                if (doctor != null && doctor.ID==model.ID)
                {
                    HttpContext.Session.SetString("Name", doctor.Username);
                    return RedirectToAction("Index9", "Home");
                }

                else
                {
                    ModelState.AddModelError("", "invalid email");
                }
            }


            return RedirectToAction("Create", "registers");

        }
    }
}
