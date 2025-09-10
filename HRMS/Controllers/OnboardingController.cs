using HRMS.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    public class OnboardingController : Controller
    {

        private readonly HRMS_EntityFramework _dbContext;
       
        public OnboardingController()
        {
            _dbContext = new HRMS_EntityFramework(); 
        }

        public ActionResult Index()
        {
            var model = new OnboardingListModel
            {
                OnboardingEmployees = _dbContext.Onboardings
                                                .OrderByDescending(o => o.CreatedDate)
                                                .ToList()
            };

            return View("~/Views/Onboarding/OnboardEmployeeList.cshtml", model);
        }

        public ActionResult BulkImport()
        {
           return View("~/Views/Onboarding/OnboardBulkImport.cshtml");
        }

        [HttpGet]
        public ActionResult AddEmployee(string employeeCode)
        {
            if (string.IsNullOrEmpty(employeeCode))
            {
                return HttpNotFound("Employee code is required");
            }

            var emp = _dbContext.Onboardings
                .Where(e => e.EmployeeCode == employeeCode)
                .Select(e => new OnboardingModel
                {
                    EmployeeCode = e.EmployeeCode,
                    EmployeeName = e.EmployeeName,
                    DOJ = e.DOJ,
                    EmploymentType = e.EmploymentType,
                    Location = e.Location,
                    Department = e.Department,
                    Designation = e.Designation,
                    Status = e.Status,
                    SubmittedBy = e.SubmittedBy,
                    SubmittedDate = e.SubmittedDate
                })
                .FirstOrDefault();

            if (emp == null)
            {
                return HttpNotFound("Employee not found");
            }

            return View("~/Views/Onboarding/AddEmployee.cshtml", emp);
        }

        [HttpPost]
        public ActionResult SaveOnboarding(OnboardingModel model)
        {
            if (ModelState.IsValid)
            {
                var entity = new Onboarding
                {
                    EmployeeCode = model.EmployeeCode,
                    EmployeeName = model.EmployeeName,
                    DOJ = model.DOJ,
                    EmploymentType = model.EmploymentType,
                    Location = model.Location,
                    Department = model.Department,
                    Designation = model.Designation,

                    CapitalAsset = model.CapitalAsset,
                    OtherAsset = model.OtherAsset,

                    OutlookAccess = model.OutlookAccess,
                    TeamsAccess = model.TeamsAccess,
                    OneDriveAccess = model.OneDriveAccess,
                    SharePointAccess = model.SharePointAccess,
                    EmailGroupAdd = model.EmailGroupAdd,
                    EmailGroupComments = model.EmailGroupComments,
                    ClientEmailVPNAccess = model.ClientEmailVPNAccess,
                    ClientEmailComments = model.ClientEmailComments,

                    IDCardDoorAccess = model.IDCardDoorAccess,
                    TUPComputerPolicy = model.TUPComputerPolicy,

                    PhysicalAssetSecurity = model.PhysicalAssetSecurity,
                    PhysicalAssetSecurityComments = model.PhysicalAssetSecurityComments,
                    EmailCommunicationSecurity = model.EmailCommunicationSecurity,
                    EmailCommunicationSecurityComments = model.EmailCommunicationSecurityComments,
                    InstalledApplications = model.InstalledApplications,
                    InstalledApplicationsComments = model.InstalledApplicationsComments,

                    Status = model.Status,
                    SubmittedBy = model.SubmittedBy,
                    SubmittedDate = model.SubmittedDate,

                    CreatedDate = DateTime.Now,
                    CreatedBy = User.Identity.Name,
                    UpdatedDate = null,
                    UpdatedBy = null
                };

                _dbContext.Onboardings.Add(entity);
                _dbContext.SaveChanges();

                return Json(new { success = true, message = "Onboarding saved successfully" });
            }

            return Json(new { success = false, message = "Invalid data" });
        }


        [HttpPost]
        public ActionResult ExportEmployees(List<string> employeeCodes)
        {
            if (employeeCodes == null || employeeCodes.Count == 0)
            {
                return new HttpStatusCodeResult(400, "No employees selected");
            }

            var employees = _dbContext.Onboardings
                .Where(e => employeeCodes.Contains(e.EmployeeCode))
                .ToList();            

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Employees");
              
                string[] headers = new string[]
                {
            "Employee Code", "Employee Name", "Date of Joining", "Employment Type", "Department", "Location", "Status",
            "Capital Asset", "Other Asset",
            "Outlook Access", "Teams Access", "OneDrive Access", "SharePoint Access",
            "Email Group Add", "Email Group Comments",
            "Client Email VPN Access", "Client Email Comments",
            "ID Card / Door Access", "TUP Computer Policy",
            "Physical Asset Security", "Physical Asset Security Comments",
            "Email Communication Security", "Email Communication Security Comments",
            "Installed Applications", "Installed Applications Comments",
            "Submitted By", "Submitted Date"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[1, i + 1].Value = headers[i];
                }

                using (var range = ws.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Font.Color.SetColor(Color.White);         
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.SkyBlue); 
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                
                int row = 2;
                foreach (var emp in employees)
                {
                    ws.Cells[row, 1].Value = emp.EmployeeCode;
                    ws.Cells[row, 2].Value = emp.EmployeeName;
                    ws.Cells[row, 3].Value = emp.DOJ?.ToString("dd-MM-yyyy");
                    ws.Cells[row, 4].Value = emp.EmploymentType;
                    ws.Cells[row, 5].Value = emp.Department;
                    ws.Cells[row, 6].Value = emp.Location;
                    ws.Cells[row, 7].Value = emp.Status;

                  
                    ws.Cells[row, 8].Value = emp.CapitalAsset;
                    ws.Cells[row, 9].Value = emp.OtherAsset;

                   
                    ws.Cells[row, 10].Value = emp.OutlookAccess.HasValue ? (emp.OutlookAccess.Value ? "Yes" : "No") : "";
                    ws.Cells[row, 11].Value = emp.TeamsAccess.HasValue ? (emp.TeamsAccess.Value ? "Yes" : "No") : "";
                    ws.Cells[row, 12].Value = emp.OneDriveAccess.HasValue ? (emp.OneDriveAccess.Value ? "Yes" : "No") : "";
                    ws.Cells[row, 13].Value = emp.SharePointAccess.HasValue ? (emp.SharePointAccess.Value ? "Yes" : "No") : "";

                    ws.Cells[row, 14].Value = emp.EmailGroupAdd.HasValue ? (emp.EmailGroupAdd.Value ? "Yes" : "No") : "";
                    ws.Cells[row, 15].Value = emp.EmailGroupComments;

                    ws.Cells[row, 16].Value = emp.ClientEmailVPNAccess.HasValue ? (emp.ClientEmailVPNAccess.Value ? "Yes" : "No") : "";
                    ws.Cells[row, 17].Value = emp.ClientEmailComments;

                    ws.Cells[row, 18].Value = emp.IDCardDoorAccess;
                    ws.Cells[row, 19].Value = emp.TUPComputerPolicy;

                   
                    ws.Cells[row, 20].Value = emp.PhysicalAssetSecurity.HasValue ? (emp.PhysicalAssetSecurity.Value ? "Yes" : "No") : "";
                    ws.Cells[row, 21].Value = emp.PhysicalAssetSecurityComments;

                    ws.Cells[row, 22].Value = emp.EmailCommunicationSecurity.HasValue ? (emp.EmailCommunicationSecurity.Value ? "Yes" : "No") : "";
                    ws.Cells[row, 23].Value = emp.EmailCommunicationSecurityComments;

                    ws.Cells[row, 24].Value = emp.InstalledApplications.HasValue ? (emp.InstalledApplications.Value ? "Yes" : "No") : "";
                    ws.Cells[row, 25].Value = emp.InstalledApplicationsComments;

                   
                    ws.Cells[row, 26].Value = emp.SubmittedBy;
                    ws.Cells[row, 27].Value = emp.SubmittedDate?.ToString("dd-MM-yyyy");

                    row++;
                }
                                
                ws.Cells.AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "EmployeesOnBoardDetails.xlsx");
            }
        }


    }
}