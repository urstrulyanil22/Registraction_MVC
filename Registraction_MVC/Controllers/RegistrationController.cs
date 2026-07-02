using Registraction_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Registraction_MVC.Controllers
{  
      public class RegistrationController : Controller
        {
            // GET
            [HttpGet]
            public ActionResult Index()
            {
                return View();
            }

            // POST
            [HttpPost]
            public ActionResult Index(Registration reg)
            {
                if (ModelState.IsValid)
                {
                    ViewBag.Message = "Registration Successful";
                }

                return View(reg);
            }
        }
    }

