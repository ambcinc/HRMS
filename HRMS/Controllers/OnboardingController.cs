using HRMS.Helpers;
using HRMS.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
                    .OrderBy(o => o.Status == "Completed")   
                    .ThenByDescending(o => o.CreatedDate)  
                    .ToList()
            };

            return View("~/Views/Onboarding/OnboardEmployeeList.cshtml", model);
        }

        public ActionResult BulkImport()
        {
           return View("~/Views/Onboarding/OnboardBulkImport.cshtml");
        }

        [HttpPost]
        public JsonResult ImportOnboarding(HttpPostedFileBase file)
        {
            var cuserContext = SiteContext.GetCurrentUserContext();
            var model = new JsonResponse();

            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    List<Onboarding> onboardingList = new List<Onboarding>();

                    using (ExcelPackage package = new ExcelPackage(file.InputStream))
                    {                       
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                        DataTable dt = new DataTable();

                        int colCount = worksheet.Dimension.End.Column;
                        for (int col = 1; col <= colCount; col++)
                        {
                            dt.Columns.Add(worksheet.Cells[1, col].Value?.ToString());
                        }

                        int rowCount = worksheet.Dimension.End.Row;
                        for (int row = 2; row <= rowCount; row++)
                        {
                            bool isEmptyRow = true;
                            for (int col = 1; col <= colCount; col++)
                            {
                                if (worksheet.Cells[row, col].Value != null)
                                {
                                    isEmptyRow = false;
                                    break;
                                }
                            }
                            if (isEmptyRow) continue;

                            DataRow dataRow = dt.NewRow();
                            for (int col = 1; col <= colCount; col++)
                            {
                                dataRow[col - 1] = worksheet.Cells[row, col].Value;
                            }
                            dt.Rows.Add(dataRow);

                            var onboard = new Onboarding
                            {
                                EmployeeCode = dataRow["EmployeeCode"].ToString(),
                                EmployeeName = dataRow["EmployeeName"].ToString(),
                                DOJ = string.IsNullOrWhiteSpace(dataRow["DOJ"].ToString()) ? (DateTime?)null : Convert.ToDateTime(dataRow["DOJ"]),
                                EmploymentType = dataRow["EmploymentType"].ToString(),
                                Location = dataRow["Location"].ToString(),
                                Department = dataRow["Department"].ToString(),
                                Designation = dataRow["Designation"].ToString(),                                

                                CapitalAsset = dataRow["CapitalAsset"].ToString(),
                                OtherAsset = dataRow["OtherAsset"].ToString(),

                                OutlookAccess = ParseBool(dataRow["OutlookAccess"].ToString()),
                                TeamsAccess = ParseBool(dataRow["TeamsAccess"].ToString()),
                                OneDriveAccess = ParseBool(dataRow["OneDriveAccess"].ToString()),
                                SharePointAccess = ParseBool(dataRow["SharePointAccess"].ToString()),

                                EmailGroupAdd = ParseBool(dataRow["EmailGroupAdd"].ToString()),
                                EmailGroupComments = dataRow["EmailGroupComments"].ToString(),

                                ClientEmailVPNAccess = ParseBool(dataRow["ClientEmailVPNAccess"].ToString()),
                                ClientEmailComments = dataRow["ClientEmailComments"].ToString(),

                                IDCardDoorAccess = dataRow["IDCardDoorAccess"].ToString(),
                                TUPComputerPolicy = dataRow["TUPComputerPolicy"].ToString(),

                                PhysicalAssetSecurity = ParseBool(dataRow["PhysicalAssetSecurity"].ToString()),
                                PhysicalAssetSecurityComments = dataRow["PhysicalAssetSecurityComments"].ToString(),

                                EmailCommunicationSecurity = ParseBool(dataRow["EmailCommunicationSecurity"].ToString()),
                                EmailCommunicationSecurityComments = dataRow["EmailCommunicationSecurityComments"].ToString(),

                                InstalledApplications = ParseBool(dataRow["InstalledApplications"].ToString()),
                                InstalledApplicationsComments = dataRow["InstalledApplicationsComments"].ToString(),

                                Status = string.IsNullOrWhiteSpace(dataRow["Status"].ToString()) ? "Pending" : dataRow["Status"].ToString(),
                                SubmittedBy = cuserContext.EmpInfo.EmployeeName,
                                SubmittedDate = DateTime.Now,
                                CreatedBy = cuserContext.EmpInfo.EmployeeName,
                                CreatedDate = DateTime.Now
                            };


                            onboardingList.Add(onboard);
                        }
                    }

                    if (onboardingList.Count > 0)
                    {
                        using (var context = new HRMS_EntityFramework())
                        {
                            context.Onboardings.AddRange(onboardingList);
                            context.SaveChanges();

                            model.Message = "Onboarding data imported successfully";
                            model.StatusCode = 200;
                        }
                    }
                }

                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
            {                
                model.StatusCode = 500;
                model.Message = "Duplicate EmployeeCode found. Please check your file. Details: " + dbEx.InnerException?.InnerException?.Message;
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch (FormatException fex)
            {                
                model.StatusCode = 500;
                model.Message = "Invalid data format in Excel. " + fex.Message;
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                model = ErrorHelper.CaptureError(ex);
                return Json(model, JsonRequestBehavior.AllowGet);
            }
        }

        private bool? ParseBool(object value)
        {
            if (value == null) return null;

            var str = value.ToString().Trim().ToLower();
            if (string.IsNullOrEmpty(str)) return null;

            if (str == "yes" || str == "true" || str == "1")
                return true;
            if (str == "no" || str == "false" || str == "0")
                return false;
            return null; 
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
                    Empimagepath = e.Empimagepath,

                    CapitalAsset = e.CapitalAsset,
                    OtherAsset = e.OtherAsset,

                    OutlookAccess = e.OutlookAccess,
                    TeamsAccess = e.TeamsAccess,
                    OneDriveAccess = e.OneDriveAccess,
                    SharePointAccess = e.SharePointAccess,

                    EmailGroupAdd = e.EmailGroupAdd,
                    EmailGroupComments = e.EmailGroupComments,

                    ClientEmailVPNAccess = e.ClientEmailVPNAccess,
                    ClientEmailComments = e.ClientEmailComments,

                    IDCardDoorAccess = e.IDCardDoorAccess,
                    TUPComputerPolicy = e.TUPComputerPolicy,

                    PhysicalAssetSecurity = e.PhysicalAssetSecurity,
                    PhysicalAssetSecurityComments = e.PhysicalAssetSecurityComments,

                    EmailCommunicationSecurity = e.EmailCommunicationSecurity,
                    EmailCommunicationSecurityComments = e.EmailCommunicationSecurityComments,

                    InstalledApplications = e.InstalledApplications,
                    InstalledApplicationsComments = e.InstalledApplicationsComments,

                    Status = e.Status,
                    SubmittedBy = e.SubmittedBy,
                    SubmittedDate = e.SubmittedDate
                })
                .FirstOrDefault();

            if (emp == null)
            {
                return HttpNotFound("Employee not found");
            }

            // Populate IT employees + assets
            emp.ITEmployees = _dbContext.emp_info
                .Where(x => x.EmployeeStatus == "Active" && x.Department.Contains("IT Support"))
                .ToList();

            emp.allAssets = _dbContext.Assets
                .Where(a => a.AllocatedStatus == "Unassigned")
                .ToList();

            emp.allOtherAssets = _dbContext.OtherAssets
                .Where(a => a.AllocatedStatus == "Unassigned")
                .ToList();

            return View("~/Views/Onboarding/AddEmployee.cshtml", emp);
        }


        [HttpPost]
        public ActionResult SaveOnboarding(OnboardingModel model)
        {
            var cuserContext = SiteContext.GetCurrentUserContext();

            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Invalid data" });
                }

                // Find onboarding record by EmployeeCode (or EmployeeId)
                var existingOnboarding = _dbContext.Onboardings
                    .FirstOrDefault(o => o.EmployeeCode == model.EmployeeCode);

                if (existingOnboarding == null)
                {
                    return Json(new { success = false, message = "Onboarding record not found for employee." });
                }

                // ✅ Only update IT/HR fields (not EmployeeCode, Name, DOJ, etc.)
                existingOnboarding.CapitalAsset = model.CapitalAsset;
                existingOnboarding.OtherAsset = model.OtherAsset;

                existingOnboarding.OutlookAccess = model.OutlookAccess;
                existingOnboarding.TeamsAccess = model.TeamsAccess;
                existingOnboarding.OneDriveAccess = model.OneDriveAccess;
                existingOnboarding.SharePointAccess = model.SharePointAccess;

                existingOnboarding.EmailGroupAdd = model.EmailGroupAdd;
                existingOnboarding.EmailGroupComments = model.EmailGroupComments;
                existingOnboarding.ClientEmailVPNAccess = model.ClientEmailVPNAccess;
                existingOnboarding.ClientEmailComments = model.ClientEmailComments;

                existingOnboarding.IDCardDoorAccess = model.IDCardDoorAccess;
                existingOnboarding.TUPComputerPolicy = model.TUPComputerPolicy;

                existingOnboarding.PhysicalAssetSecurity = model.PhysicalAssetSecurity;
                existingOnboarding.PhysicalAssetSecurityComments = model.PhysicalAssetSecurityComments;
                existingOnboarding.EmailCommunicationSecurity = model.EmailCommunicationSecurity;
                existingOnboarding.EmailCommunicationSecurityComments = model.EmailCommunicationSecurityComments;
                existingOnboarding.InstalledApplications = model.InstalledApplications;
                existingOnboarding.InstalledApplicationsComments = model.InstalledApplicationsComments;

                existingOnboarding.Status = model.Status;
                existingOnboarding.SubmittedBy = model.SubmittedBy;
                existingOnboarding.SubmittedDate = model.SubmittedDate;

                existingOnboarding.UpdatedDate = DateTime.Now;
                existingOnboarding.UpdatedBy = cuserContext.EmpInfo.EmployeeName;

                _dbContext.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = $"Onboarding updated successfully for {existingOnboarding.EmployeeName} ({existingOnboarding.EmployeeCode})"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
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