using HRMS.Helpers;
using HRMS.Models.Employee;
using HRMS.Models.ITsupport;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    using static HRMS.Helpers.PartialViewHelper;
    public class PeripheralAssetController : Controller
    {
        private readonly HRMS_EntityFramework _dbContext;

        public PeripheralAssetController()
        {
            _dbContext = new HRMS_EntityFramework();  // ✅ Your main DbContext
        }

        public ActionResult Index()
        {
            return View("~/Views/Itsupport/PeripheralAssetList.cshtml");
        }

        [HttpGet]

        public ActionResult AddAsset(int sno = 0)
        {

            var model = new PeripheralAssetModel();

            model.Employees = _dbContext.emp_info.Where(x => x.EmployeeStatus == "Active").ToList();
            model.ITEmployees = _dbContext.emp_info.Where(x => x.EmployeeStatus == "Active" && x.Department.Contains("IT Support")).ToList();
            model.allVendors = _dbContext.VendorLists.Where(x => x.Status == "Approved").ToList();
            if (sno != 0)
            {
                model.EditAssets = _dbContext.OtherAssets.Where(x => x.SNo == sno).FirstOrDefault();
            }

            return View("~/Views/Itsupport/PeripheralAssetAdd.cshtml", model);   
            
            
        }

        [HttpPost]
        public ActionResult AddAsset(PeripheralAssetModel model, HttpPostedFileBase AssetMainImage, HttpPostedFileBase AssetType1Image)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var asset = new OtherAsset
                    {
                        AssetID = model.AssetID,
                        AllocatedEmployeeName = model.AllocatedEmployeeName,
                        AllocatedEmployeeID = model.AllocatedEmployeeID,
                        Location = model.Location,
                        AllocatedStatus = model.AllocatedStatus,
                        AssignedBy = model.AssignedBy,
                        AssignedByEmpID = model.AssignedByEmpID,
                        AssignedDate = model.AssignedDate,
                        Remarks = model.Remarks,
                        AssetType1 = model.AssetType1,
                        AssetSerialNo1 = model.AssetSerialNo1,
                        Manufacturer = model.Manufacturer,
                        Model = model.Model,
                        WarrantyStartDate = model.WarrantyStartDate,
                        WarrantyEndDate = model.WarrantyEndDate,
                        VendorName = model.VendorName,
                        PONumber = model.PONumber,
                        PurchaseDate = model.PurchaseDate,
                        InvoiceDate = model.InvoiceDate,
                        CreatedBy = User.Identity.Name, // or logged-in user
                        CreatedDate = DateTime.Now
                    };

                    // ✅ Save main image
                    if (AssetMainImage != null && AssetMainImage.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(AssetMainImage.FileName);
                        string path = Path.Combine(Server.MapPath("~/Assets/OtherAssets/"), fileName);
                        AssetMainImage.SaveAs(path);
                        asset.AssetMainImage = fileName;
                    }

                    // ✅ Save second image
                    if (AssetType1Image != null && AssetType1Image.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(AssetType1Image.FileName);
                        string path = Path.Combine(Server.MapPath("~/Assets/OtherAssets/"), fileName);
                        AssetType1Image.SaveAs(path);
                        asset.AssetType1Image = fileName;
                    }

                    _dbContext.OtherAssets.Add(asset);
                    _dbContext.SaveChanges();

                    //if (Request.Form["sendack"] == "true")
                    //{
                    //    // Prepare the email
                    //    var emailSubject = $"Asset allocation Confirmation: [" + AssetID + "]";
                    //    var emailBody = RenderPartialToString(this, "AssetCreationEmail", assetModel, ViewData, TempData);

                    //    var allocatedEmp = !string.IsNullOrWhiteSpace(employeeID) ?
                    //         _dbContext.emp_info.Where(x => x.EmployeeID == employeeID).FirstOrDefault()
                    //         : null;

                    //    var toemail = "";

                    //    if (allocatedEmp != null)
                    //    {
                    //        toemail = allocatedEmp.OfficalEmailid + "," + ConfigurationManager.AppSettings["AssetEmailTo"];
                    //    }
                    //    else
                    //    {
                    //        toemail = ConfigurationManager.AppSettings["AssetEmailTo"];
                    //    }

                    //    var emailRequest = new EmailRequest()
                    //    {
                    //        Body = emailBody,
                    //        ToEmail = toemail,
                    //        CCEmail = ConfigurationManager.AppSettings["AssetEmailCC"],
                    //        Subject = emailSubject
                    //    };

                    //    var sendNotification = EMailHelper.SendEmail(emailRequest);
                    //}

                    return Json(new { success = true, message = "Asset saved successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "Validation failed. Please check required fields." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        

        [HttpGet]
        public JsonResult GetEmployeesByLocationAsset(string Location)
        {
            var employees = _dbContext.emp_info
                             .Where(x => x.EmployeeStatus == "Active" && x.Location == Location)
                             .Select(x => new { x.EmployeeID, x.EmployeeName })
                             .ToList();

            return Json(employees, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AssetView()
        {
            return View("~/Views/Itsupport/PeripheralAssetView.cshtml");
        }
    }

}