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
            return View("~/Views/Exit/ExitListingView.cshtml");
        }

        public ActionResult AddExitDetails()
        {
            return View("~/Views/Exit/AddExitView.cshtml");
        }
    }
}