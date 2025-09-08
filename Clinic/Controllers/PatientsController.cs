using Clinic.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Metrics;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using Clinic.Data;
using System;
using System.Collections.Generic;
using Clinic.model;

namespace Clinic.Controllers
{
    public class PatientsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        private readonly ApplicationDBcontext _context;



        public PatientsController(ApplicationDBcontext context)
        {
            this._context = context;

        }
        [HttpGet]
        public IActionResult SignUP()
        {
            return View(new Patient());
        }
        [HttpPost]
        public IActionResult SignUP(Patient patient)

        {
            if (ModelState.IsValid)
            {
                HttpContext.Session.SetString("Name", patient.PatientName);

                _context.Patients.Add(patient);
                _context.SaveChanges();
                return RedirectToAction("login", "Patients");

            }
            return View(patient);

        }

        [HttpGet]
        public IActionResult login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult login(Patient model)
        {
            if (ModelState.IsValid)
            {
                var patient = _context.Patients.FirstOrDefault(u => u.Email == model.Email);
                if (patient != null && patient.Password == model.Password)
                {
                    HttpContext.Session.SetString("Name", patient.PatientName);
                    return RedirectToAction("Index9", "Home");
                }

                else
                {
                    ModelState.AddModelError("", "invalid email");
                }
            }


            return View();

        }










    }
}
