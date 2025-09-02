using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    public class PeripheralAssetController : Controller
    {
        // GET: PeripheralAsset
        public ActionResult Index()
        {
            return View("~/Views/Itsupport/PeripheralAssetList.cshtml");
        }

        public ActionResult AddAsset()
        {
            return View("~/Views/Itsupport/PeripheralAssetAdd.cshtml");
        }
        public ActionResult AssetView()
        {
            return View("~/Views/Itsupport/PeripheralAssetView.cshtml");
        }

    }
}