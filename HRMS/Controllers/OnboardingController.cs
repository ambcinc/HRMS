using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    public class OnboardingController : Controller
    {
        // GET: Onboarding
        public ActionResult Index()
        {
            return View("~/Views/Onboarding/OnboardEmployeeList.cshtml");
        }
        public ActionResult AddEmployee()
        {
            return View("~/Views/Onboarding/AddEmployee.cshtml");
        }
    }
}