using HRMS.Helpers;
using HRMS.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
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
                OnboardingEmployees = _dbContext.ITOnboardings
                    .OrderBy(o => o.OnboardingStatus == "Completed")
                    .ThenByDescending(o => o.CreatedDate)
                    .ToList()
            };

            return View("~/Views/Onboarding/OnboardEmployeeList.cshtml", model);
        }

        public ActionResult BulkImport()
        {
            return View("~/Views/Onboarding/OnboardBulkImport.cshtml");
        }

        //[HttpPost]
        //public JsonResult ImportOnboarding(HttpPostedFileBase file)
        //{
        //    var cuserContext = SiteContext.GetCurrentUserContext();
        //    var model = new JsonResponse();

        //    try
        //    {
        //        if (file != null && file.ContentLength > 0)
        //        {
        //            List<ITOnboarding> onboardingList = new List<ITOnboarding>();

        //            using (ExcelPackage package = new ExcelPackage(file.InputStream))
        //            {
        //                ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
        //                DataTable dt = new DataTable();

        //                int colCount = worksheet.Dimension.End.Column;
        //                for (int col = 1; col <= colCount; col++)
        //                {
        //                    dt.Columns.Add(worksheet.Cells[1, col].Value?.ToString());
        //                }

        //                int rowCount = worksheet.Dimension.End.Row;
        //                for (int row = 2; row <= rowCount; row++)
        //                {
        //                    bool isEmptyRow = true;
        //                    for (int col = 1; col <= colCount; col++)
        //                    {
        //                        if (worksheet.Cells[row, col].Value != null)
        //                        {
        //                            isEmptyRow = false;
        //                            break;
        //                        }
        //                    }
        //                    if (isEmptyRow) continue;

        //                    DataRow dataRow = dt.NewRow();
        //                    for (int col = 1; col <= colCount; col++)
        //                    {
        //                        dataRow[col - 1] = worksheet.Cells[row, col].Value;
        //                    }
        //                    dt.Rows.Add(dataRow);

        //                    var onboard = new ITOnboarding
        //                    {
        //                        EmployeeCode = dataRow["EmployeeCode"].ToString(),
        //                        EmployeeName = dataRow["EmployeeName"].ToString(),
        //                        DOJ = string.IsNullOrWhiteSpace(dataRow["DOJ"].ToString()) ? (DateTime?)null : Convert.ToDateTime(dataRow["DOJ"]),
        //                        EmploymentType = dataRow["EmploymentType"].ToString(),
        //                        Location = dataRow["Location"].ToString(),
        //                        Department = dataRow["Department"].ToString(),
        //                        Designation = dataRow["Designation"].ToString(),

        //                        CapitalAsset = dataRow["CapitalAsset"].ToString(),
        //                        OtherAsset = dataRow["OtherAsset"].ToString(),

        //                        OutlookAccess = ParseBool(dataRow["OutlookAccess"].ToString()),
        //                        TeamsAccess = ParseBool(dataRow["TeamsAccess"].ToString()),
        //                        OneDriveAccess = ParseBool(dataRow["OneDriveAccess"].ToString()),
        //                        SharePointAccess = ParseBool(dataRow["SharePointAccess"].ToString()),

        //                        EmailGroupAdd = ParseBool(dataRow["EmailGroupAdd"].ToString()),
        //                        EmailGroupComments = dataRow["EmailGroupComments"].ToString(),

        //                        ClientEmailVPNAccess = ParseBool(dataRow["ClientEmailVPNAccess"].ToString()),
        //                        ClientEmailComments = dataRow["ClientEmailComments"].ToString(),

        //                        IDCardDoorAccess = dataRow["IDCardDoorAccess"].ToString(),
        //                        TUPComputerPolicy = dataRow["TUPComputerPolicy"].ToString(),

        //                        PhysicalAssetSecurity = ParseBool(dataRow["PhysicalAssetSecurity"].ToString()),
        //                        PhysicalAssetSecurityComments = dataRow["PhysicalAssetSecurityComments"].ToString(),

        //                        EmailCommunicationSecurity = ParseBool(dataRow["EmailCommunicationSecurity"].ToString()),
        //                        EmailCommunicationSecurityComments = dataRow["EmailCommunicationSecurityComments"].ToString(),

        //                        InstalledApplications = ParseBool(dataRow["InstalledApplications"].ToString()),
        //                        InstalledApplicationsComments = dataRow["InstalledApplicationsComments"].ToString(),

        //                        Status = string.IsNullOrWhiteSpace(dataRow["Status"].ToString()) ? "Pending" : dataRow["Status"].ToString(),
        //                        SubmittedBy = cuserContext.EmpInfo.EmployeeName,
        //                        SubmittedDate = DateTime.Now,
        //                        CreatedBy = cuserContext.EmpInfo.EmployeeName,
        //                        CreatedDate = DateTime.Now
        //                    };


        //                    onboardingList.Add(onboard);
        //                }
        //            }

        //            if (onboardingList.Count > 0)
        //            {
        //                using (var context = new HRMS_EntityFramework())
        //                {
        //                    context.ITOnboardings.AddRange(onboardingList);
        //                    context.SaveChanges();

        //                    model.Message = "Onboarding data imported successfully";
        //                    model.StatusCode = 200;
        //                }
        //            }
        //        }

        //        return Json(model, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
        //    {
        //        model.StatusCode = 500;
        //        model.Message = "Duplicate EmployeeCode found. Please check your file. Details: " + dbEx.InnerException?.InnerException?.Message;
        //        return Json(model, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (FormatException fex)
        //    {
        //        model.StatusCode = 500;
        //        model.Message = "Invalid data format in Excel. " + fex.Message;
        //        return Json(model, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        model = ErrorHelper.CaptureError(ex);
        //        return Json(model, JsonRequestBehavior.AllowGet);
        //    }
        //}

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

            var emp = _dbContext.ITOnboardings
                .Where(e => e.EmployeeCode == employeeCode)
                .Select(e => new OnboardingModel
                {
            // Basic Info
            EmployeeCode = e.EmployeeCode,
                    EmployeeName = e.EmployeeName,
                    DOJ = e.DOJ,
                    EmploymentType = e.EmploymentType,
                    Location = e.Location,
                    Department = e.Department,
                    Designation = e.Designation,
                    EmpImagePath = e.EmpImagePath,
                    ReportingManager = e.ReportingManager,
                    EmployeeEmialId= e.EmployeeEmailID,
                    CapitalAsset = e.CapitalAsset,
                    OtherAsset = e.OtherAsset,
         
            EmailAccountAccess = e.EmailAccountAccess,
                    IdentityDoorAccess = e.IdentityDoorAccess,
                    SysNetworkAccess = e.SysNetworkAccess,
                    VPNAccess = e.VPNAccess,
                    MFA2FAAccess = e.MFA2FAAccess,
           
            TeamsAccess = e.TeamsAccess,
                    OutlookAccess = e.OutlookAccess,
                    OneDriveAccess = e.OneDriveAccess,
                    SharePointAccess = e.SharePointAccess,
                    CommunicationRemarks = e.CommunicationRemarks,
                               
            Jira = e.Jira,
                    Asana = e.Asana,
                    Trello = e.Trello,
                    ProjectManageNA = e.ProjectManageNA,
                    ProjectManageRemarks = e.ProjectManageRemarks,
                              
            AWS = e.AWS,
                    Azure = e.Azure,
                    CloudFlare = e.CloudFlare,
                    CloudNotApplicable = e.CloudNotApplicable,
                    CloudAccessRemarks = e.CloudAccessRemarks,
                               
            EmailGroupNames = e.EmailGroupNames,
                    DesignToolNames = e.DesignToolNames,
                    DevelopmentToolNames = e.DevelopmentToolNames,
                                
            TupPolicyDocument = e.TupPolicyDocument,
                    InformationSecurityAwareness = e.InformationSecurityAwareness,
                            
            OnboardingStatus = e.OnboardingStatus,
                    SubmittedByName = e.SubmittedByName,
                    SubmittedByID=e.SubmittedByID,
                    SubmittedDate = e.SubmittedDate
                })
                .FirstOrDefault();

            if (emp == null)
            {
                return HttpNotFound("Employee not found");
            }
          
            emp.ITEmployees = _dbContext.emp_info
                .Where(x => x.EmployeeStatus == "Active" && x.Department.Contains("IT Support"))
                .ToList();
                       
            emp.AllAssets = _dbContext.Assets
                .Where(a => a.AllocatedStatus == "Unassigned")
                .ToList();
                       
            emp.AllOtherAssets = _dbContext.OtherAssets
                .Where(a => a.AllocatedStatus == "Unassigned")
                .ToList();

            return View("~/Views/Onboarding/AddEmployee.cshtml", emp);
        }


        [HttpPost]
        public JsonResult SaveOnboarding(OnboardingModel model)
        {
            try
            {
                using (var _dbContext = new HRMS_EntityFramework())
                {
                    if (model == null)
                        return Json(new { success = false, message = "Invalid onboarding data received." });

                    // --- Check existing record ---
                    var existingOnboarding = _dbContext.ITOnboardings
                        .FirstOrDefault(o => o.EmployeeCode == model.EmployeeCode);

                    // If not found, return (because it should already exist)
                    if (existingOnboarding == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Onboarding record not found for this employee. Please verify employee details."
                        });
                    }

                    // --- Update existing record ---
                    existingOnboarding.CapitalAsset = model.CapitalAsset;
                    existingOnboarding.OtherAsset = model.OtherAsset;

                    existingOnboarding.EmailAccountAccess = model.EmailAccountAccess;
                    existingOnboarding.TeamsAccess = model.TeamsAccess;
                    existingOnboarding.OutlookAccess = model.OutlookAccess;
                    existingOnboarding.OneDriveAccess = model.OneDriveAccess;
                    existingOnboarding.SharePointAccess = model.SharePointAccess;
                    existingOnboarding.CommunicationRemarks = model.CommunicationRemarks;

                    existingOnboarding.IdentityDoorAccess = model.IdentityDoorAccess;
                    existingOnboarding.Jira = model.Jira;
                    existingOnboarding.Asana = model.Asana;
                    existingOnboarding.Trello = model.Trello;
                    existingOnboarding.ProjectManageNA = model.ProjectManageNA;
                    existingOnboarding.ProjectManageRemarks = model.ProjectManageRemarks;

                    existingOnboarding.SysNetworkAccess = model.SysNetworkAccess;
                    existingOnboarding.AWS = model.AWS;
                    existingOnboarding.Azure = model.Azure;
                    existingOnboarding.CloudFlare = model.CloudFlare;
                    existingOnboarding.CloudNotApplicable = model.CloudNotApplicable;
                    existingOnboarding.CloudAccessRemarks = model.CloudAccessRemarks;

                    existingOnboarding.VPNAccess = model.VPNAccess;
                    existingOnboarding.MFA2FAAccess = model.MFA2FAAccess;

                    existingOnboarding.EmailGroupNames = model.EmailGroupNames;
                    existingOnboarding.DesignToolNames = model.DesignToolNames;
                    existingOnboarding.DevelopmentToolNames = model.DevelopmentToolNames;

                    existingOnboarding.TupPolicyDocument = model.TupPolicyDocument;
                    existingOnboarding.InformationSecurityAwareness = model.InformationSecurityAwareness;

                    existingOnboarding.SubmittedByID = model.SubmittedByID;
                    existingOnboarding.SubmittedByName = _dbContext.emp_info
                        .Where(e => e.EmployeeID == model.SubmittedByID)
                        .Select(e => e.EmployeeName)
                        .FirstOrDefault();
                    existingOnboarding.SubmittedDate = model.SubmittedDate;

                    existingOnboarding.OnboardingStatus = model.OnboardingStatus;
                    existingOnboarding.UpdatedDate = DateTime.Now;
                    existingOnboarding.UpdatedBy = model.SubmittedByID;

                    _dbContext.Entry(existingOnboarding).State = EntityState.Modified;
                    _dbContext.SaveChanges();

                    return Json(new { success = true, message = "Onboarding details updated successfully." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error updating onboarding: " + ex.Message });
            }
        }
        [HttpGet]
        public ActionResult ViewEmployee(string employeeCode)
        {
            if (string.IsNullOrEmpty(employeeCode))
            {
                return HttpNotFound("Employee code is required");
            }

            // Fetch employee onboarding details
            var emp = _dbContext.ITOnboardings
                .Where(e => e.EmployeeCode == employeeCode)
                .Select(e => new OnboardingModel
                {
            // Basic Info
            EmployeeCode = e.EmployeeCode,
                    EmployeeName = e.EmployeeName,
                    DOJ = e.DOJ,
                    EmploymentType = e.EmploymentType,
                    Location = e.Location,
                    Department = e.Department,
                    Designation = e.Designation,
                    EmpImagePath = e.EmpImagePath,
                    ReportingManager = e.ReportingManager,
                    EmployeeEmialId = e.EmployeeEmailID,
                    CapitalAsset = e.CapitalAsset,
                    OtherAsset = e.OtherAsset,

            // Access & Permissions
            EmailAccountAccess = e.EmailAccountAccess,
                    IdentityDoorAccess = e.IdentityDoorAccess,
                    SysNetworkAccess = e.SysNetworkAccess,
                    VPNAccess = e.VPNAccess,
                    MFA2FAAccess = e.MFA2FAAccess,

                    TeamsAccess = e.TeamsAccess,
                    OutlookAccess = e.OutlookAccess,
                    OneDriveAccess = e.OneDriveAccess,
                    SharePointAccess = e.SharePointAccess,
                    CommunicationRemarks = e.CommunicationRemarks,

                    Jira = e.Jira,
                    Asana = e.Asana,
                    Trello = e.Trello,
                    ProjectManageNA = e.ProjectManageNA,
                    ProjectManageRemarks = e.ProjectManageRemarks,

                    AWS = e.AWS,
                    Azure = e.Azure,
                    CloudFlare = e.CloudFlare,
                    CloudNotApplicable = e.CloudNotApplicable,
                    CloudAccessRemarks = e.CloudAccessRemarks,

                    EmailGroupNames = e.EmailGroupNames,
                    DesignToolNames = e.DesignToolNames,
                    DevelopmentToolNames = e.DevelopmentToolNames,

                    TupPolicyDocument = e.TupPolicyDocument,
                    InformationSecurityAwareness = e.InformationSecurityAwareness,

                    OnboardingStatus = e.OnboardingStatus,
                    SubmittedByName = e.SubmittedByName,
                    SubmittedByID = e.SubmittedByID,
                    SubmittedDate = e.SubmittedDate
                })
                .FirstOrDefault();

            if (emp == null)
            {
                return HttpNotFound("Employee not found");
            }

            // Fetch IT Employees list
            emp.ITEmployees = _dbContext.emp_info
                .Where(x => x.EmployeeStatus == "Active" && x.Department.Contains("IT Support"))
                .ToList();

            // Populate AllAssets
            var assets = _dbContext.Assets
     .Where(a => a.AllocatedEmployeeID == employeeCode && a.AllocatedStatus == "Assigned")
     .ToList();

            emp.AllEmpAssets = new List<EmployeeAsset>();

            foreach (var a in assets)
            {
                // Manually loop through AssetType1 to AssetType7
                for (int i = 1; i <= 7; i++)
                {
                    var assetType = a.GetType().GetProperty($"AssetType{i}")?.GetValue(a)?.ToString();
                    var assetSerial = a.GetType().GetProperty($"AssetSerialNo{i}")?.GetValue(a)?.ToString();
                    var assetImage = a.GetType().GetProperty($"AssetType{i}Image")?.GetValue(a)?.ToString();

                    if (!string.IsNullOrEmpty(assetType))
                    {
                        emp.AllEmpAssets.Add(new EmployeeAsset
                        {
                            AssetType = assetType,
                            AssetID=a.AssetID,
                            AssetSerialNo = assetSerial,
                            AssetImage = assetImage ?? "/Assets/01_Laptop.png",
                            Model = a.Model,
                            AssignedBy = a.AssignedBy,
                            AssignedDate = a.AssignedDate
                        }); ;
                    }
                }
            }

            
            var otherAssetsData = _dbContext.OtherAssets
                .Where(o => o.AllocatedEmployeeID == employeeCode && o.AllocatedStatus == "Assigned")
                .ToList();  
            
            emp.AllOtherAssets = otherAssetsData.Select(o => new OtherAsset
            {
                AssetID= o.AssetID,
                AssetType1 = o.AssetType1,
                AssetSerialNo1 = o.AssetSerialNo1,
                AssetType1Image = string.IsNullOrEmpty(o.AssetType1Image) ? "/Assets/01_Laptop.png" : o.AssetType1Image,
                Model = o.Model,
                AssignedBy = o.AssignedBy,
                AssignedDate = o.AssignedDate
            }).ToList();


            // Return the view with employee onboarding model
            return View("~/Views/Onboarding/OnboardingEmpView.cshtml", emp);
        }



        //[HttpPost]
        //public ActionResult ExportEmployees(List<string> employeeCodes)
        //{
        //    if (employeeCodes == null || employeeCodes.Count == 0)
        //    {
        //        return new HttpStatusCodeResult(400, "No employees selected");
        //    }

        //    var employees = _dbContext.ITOnboardings
        //        .Where(e => employeeCodes.Contains(e.EmployeeCode))
        //        .ToList();

        //    using (var package = new ExcelPackage())
        //    {
        //        var ws = package.Workbook.Worksheets.Add("Employees");

        //        string[] headers = new string[]
        //        {
        //    "Employee Code", "Employee Name", "Date of Joining", "Employment Type", "Department", "Location", "Status",
        //    "Capital Asset", "Other Asset",
        //    "Outlook Access", "Teams Access", "OneDrive Access", "SharePoint Access",
        //    "Email Group Add", "Email Group Comments",
        //    "Client Email VPN Access", "Client Email Comments",
        //    "ID Card / Door Access", "TUP Computer Policy",
        //    "Physical Asset Security", "Physical Asset Security Comments",
        //    "Email Communication Security", "Email Communication Security Comments",
        //    "Installed Applications", "Installed Applications Comments",
        //    "Submitted By", "Submitted Date"
        //        };

        //        for (int i = 0; i < headers.Length; i++)
        //        {
        //            ws.Cells[1, i + 1].Value = headers[i];
        //        }

        //        using (var range = ws.Cells[1, 1, 1, headers.Length])
        //        {
        //            range.Style.Font.Bold = true;
        //            range.Style.Font.Color.SetColor(Color.White);
        //            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
        //            range.Style.Fill.BackgroundColor.SetColor(Color.SkyBlue);
        //            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //        }


        //        int row = 2;
        //        foreach (var emp in employees)
        //        {
        //            ws.Cells[row, 1].Value = emp.EmployeeCode;
        //            ws.Cells[row, 2].Value = emp.EmployeeName;
        //            ws.Cells[row, 3].Value = emp.DOJ?.ToString("dd-MM-yyyy");
        //            ws.Cells[row, 4].Value = emp.EmploymentType;
        //            ws.Cells[row, 5].Value = emp.Department;
        //            ws.Cells[row, 6].Value = emp.Location;
        //            ws.Cells[row, 7].Value = emp.Status;


        //            ws.Cells[row, 8].Value = emp.CapitalAsset;
        //            ws.Cells[row, 9].Value = emp.OtherAsset;


        //            ws.Cells[row, 10].Value = emp.OutlookAccess.HasValue ? (emp.OutlookAccess.Value ? "Yes" : "No") : "";
        //            ws.Cells[row, 11].Value = emp.TeamsAccess.HasValue ? (emp.TeamsAccess.Value ? "Yes" : "No") : "";
        //            ws.Cells[row, 12].Value = emp.OneDriveAccess.HasValue ? (emp.OneDriveAccess.Value ? "Yes" : "No") : "";
        //            ws.Cells[row, 13].Value = emp.SharePointAccess.HasValue ? (emp.SharePointAccess.Value ? "Yes" : "No") : "";

        //            ws.Cells[row, 14].Value = emp.EmailGroupAdd.HasValue ? (emp.EmailGroupAdd.Value ? "Yes" : "No") : "";
        //            ws.Cells[row, 15].Value = emp.EmailGroupComments;

        //            ws.Cells[row, 16].Value = emp.ClientEmailVPNAccess.HasValue ? (emp.ClientEmailVPNAccess.Value ? "Yes" : "No") : "";
        //            ws.Cells[row, 17].Value = emp.ClientEmailComments;

        //            ws.Cells[row, 18].Value = emp.IDCardDoorAccess;
        //            ws.Cells[row, 19].Value = emp.TUPComputerPolicy;


        //            ws.Cells[row, 20].Value = emp.PhysicalAssetSecurity.HasValue ? (emp.PhysicalAssetSecurity.Value ? "Yes" : "No") : "";
        //            ws.Cells[row, 21].Value = emp.PhysicalAssetSecurityComments;

        //            ws.Cells[row, 22].Value = emp.EmailCommunicationSecurity.HasValue ? (emp.EmailCommunicationSecurity.Value ? "Yes" : "No") : "";
        //            ws.Cells[row, 23].Value = emp.EmailCommunicationSecurityComments;

        //            ws.Cells[row, 24].Value = emp.InstalledApplications.HasValue ? (emp.InstalledApplications.Value ? "Yes" : "No") : "";
        //            ws.Cells[row, 25].Value = emp.InstalledApplicationsComments;


        //            ws.Cells[row, 26].Value = emp.SubmittedBy;
        //            ws.Cells[row, 27].Value = emp.SubmittedDate?.ToString("dd-MM-yyyy");

        //            row++;
        //        }

        //        ws.Cells.AutoFitColumns();

        //        var stream = new MemoryStream();
        //        package.SaveAs(stream);
        //        stream.Position = 0;

        //        return File(stream,
        //            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //            "EmployeesOnBoardDetails.xlsx");
        //    }
        //}


    }
}