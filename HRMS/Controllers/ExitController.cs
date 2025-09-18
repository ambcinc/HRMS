using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    public class ExitController : Controller
    {
        // GET: Exit
        public ActionResult Index()
        {
            return View("~/Views/Exit/ItAdminExitList.cshtml");
        }

        public ActionResult ReviewExit()
        {
            return View("~/Views/Exit/ReviewExitView.cshtml");
        }

        public ActionResult EmpExitForms()
        {
            return View("~/Views/Exit/EmpExitForms.cshtml");
        }
        
    }
}