using HRMS.Helpers;
using HRMS.Models;
using HRMS.Models.Employee;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    using static HRMS.Helpers.PartialViewHelper;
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
        public ActionResult AddEmployee(string employeeCode, bool isEditMode = false)
        {
            if (string.IsNullOrEmpty(employeeCode))
            {
                return HttpNotFound("Employee code is required");
            }

            var emp = _dbContext.ITOnboardings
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
                        EmpImagePath = e.EmpImagePath,
                        ReportingManager = e.ReportingManager,
                        EmployeeEmialId = e.EmployeeEmailID,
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
                        SubmittedByID = e.SubmittedByID,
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
                .Where(a => a.AllocatedStatus == "Unassigned" || a.AssetID == emp.CapitalAsset)
                .ToList();

            emp.AllOtherAssets = _dbContext.OtherAssets
                .Where(a => a.AllocatedStatus == "Unassigned" || a.AssetID == emp.OtherAsset)
                .ToList();

            emp.IsEditMode = isEditMode; 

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

                    var existingOnboarding = _dbContext.ITOnboardings
                        .FirstOrDefault(o => o.EmployeeCode == model.EmployeeCode);

                    if (existingOnboarding == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Onboarding record not found for this employee. Please verify employee details."
                        });
                    }

                    // 🌟 Onboarding fields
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
                    var previousStatus = existingOnboarding.OnboardingStatus;
                    existingOnboarding.OnboardingStatus = model.OnboardingStatus;
                    existingOnboarding.UpdatedDate = DateTime.Now;
                    existingOnboarding.UpdatedBy = model.SubmittedByID;

                    _dbContext.Entry(existingOnboarding).State = EntityState.Modified;

                    // 🌟 Update Asset table if Asset IDs are provided
                    if (model.CapitalAsset != null)
                    {
                        var capitalAsset = _dbContext.Assets
                            .FirstOrDefault(a => a.AssetID == model.CapitalAsset);

                        if (capitalAsset != null)
                        {
                            capitalAsset.AllocatedEmployeeID = existingOnboarding.EmployeeCode;
                            capitalAsset.AllocatedEmployeeName = existingOnboarding.EmployeeName;
                            capitalAsset.Location = existingOnboarding.Location; 
                            capitalAsset.AllocatedStatus = "Assigned";
                            capitalAsset.AssignedBy = existingOnboarding.SubmittedByName;
                            capitalAsset.AssignedByEmpID = model.SubmittedByID;
                            capitalAsset.AssignedDate = DateTime.Now;

                            _dbContext.Entry(capitalAsset).State = EntityState.Modified;
                        }
                    }

                    if (model.OtherAsset != null)
                    {
                        var otherAsset = _dbContext.Assets
                            .FirstOrDefault(a => a.AssetID == model.OtherAsset);

                        if (otherAsset != null)
                        {
                            otherAsset.AllocatedEmployeeID = existingOnboarding.EmployeeCode;
                            otherAsset.AllocatedEmployeeName = existingOnboarding.EmployeeName;
                            otherAsset.Location = existingOnboarding.Location;
                            otherAsset.AllocatedStatus = "Assigned";
                            otherAsset.AssignedBy = existingOnboarding.SubmittedByName;
                            otherAsset.AssignedByEmpID = model.SubmittedByID;
                            otherAsset.AssignedDate = DateTime.Now;

                            _dbContext.Entry(otherAsset).State = EntityState.Modified;
                        }
                    }

                    _dbContext.SaveChanges();

                    if (model.OnboardingStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(previousStatus, "Completed", StringComparison.OrdinalIgnoreCase) &&
                        !string.IsNullOrEmpty(existingOnboarding.EmployeeEmailID))
                    {
                        var emailBody = RenderPartialToString(
                            this,
                            "_EmployeeOnboardingNotification",
                            existingOnboarding,
                            ViewData,
                            TempData
                        );

                        var ccEmails = string.Join(",",
                       ConfigurationManager.AppSettings["ITAdminEmail"],
                       ConfigurationManager.AppSettings["HRAdminEmail"]);

                        var emailRequest = new EmailRequest
                        {
                            Body = emailBody,
                            ToEmail = existingOnboarding.EmployeeEmailID,
                            CCEmail = ccEmails,
                            Subject = $"Acknowledge Your Onboarding Details - {existingOnboarding.EmployeeName}"
                        };

                        EMailHelper.SendEmail(emailRequest);
                    }

                    return Json(new { success = true, message = "Onboarding and asset details updated successfully." });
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

            var emp = _dbContext.ITOnboardings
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
                    EmpImagePath = e.EmpImagePath,
                    ReportingManager = e.ReportingManager,
                    EmployeeEmialId = e.EmployeeEmailID,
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
                    SubmittedByID = e.SubmittedByID,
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
            
            var assets = _dbContext.Assets
     .Where(a => a.AllocatedEmployeeID == employeeCode && a.AllocatedStatus == "Assigned")
     .ToList();

            emp.AllEmpAssets = new List<EmployeeAsset>();

            foreach (var a in assets)
            {              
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
                            AssetImage = assetImage,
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
                AssetType1Image = o.AssetType1Image,
                Model = o.Model,
                AssignedBy = o.AssignedBy,
                AssignedDate = o.AssignedDate
            }).ToList();

            return View("~/Views/Onboarding/OnboardingEmpView.cshtml", emp);
        }

        [HttpPost]
        public JsonResult DeleteEmployee(string employeeCode)
        {
            try
            {
                var employee = _dbContext.ITOnboardings
                                         .FirstOrDefault(e => e.EmployeeCode == employeeCode);

                if (employee != null)
                {
                    string name = employee.EmployeeName;

                    _dbContext.ITOnboardings.Remove(employee);
                    _dbContext.SaveChanges();

                    return Json(new { success = true, employeeName = name, message = $"Employee {name} deleted successfully!" });
                }

                return Json(new { success = false, message = "Employee not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        [HttpPost]
        public ActionResult ExportEmployees(List<string> employeeCodes)
        {
            if (employeeCodes == null || employeeCodes.Count == 0)
            {
                return new HttpStatusCodeResult(400, "No employees selected");
            }

            var employees = _dbContext.ITOnboardings
                .Where(e => employeeCodes.Contains(e.EmployeeCode))
                .ToList();

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Onboarding Export");

                
                ws.Cells[1, 1].Value = "Employee Code";
                ws.Cells[1, 2].Value = "Employee Name";
                ws.Cells[1, 3].Value = "Email";
                ws.Cells[1, 4].Value = "DOJ";
                ws.Cells[1, 5].Value = "Location";
                ws.Cells[1, 6].Value = "Department";
                ws.Cells[1, 7].Value = "Designation";
                ws.Cells[1, 8].Value = "Assets";
                ws.Cells[1, 9].Value = "Access Permissions";
                ws.Cells[1, 10].Value = "Communication Platform";
                ws.Cells[1, 11].Value = "Project Management Tools";
                ws.Cells[1, 12].Value = "Cloud Access";
                ws.Cells[1, 13].Value = "Policy Documents";
                ws.Cells[1, 14].Value = "Email Groups";
                ws.Cells[1, 15].Value = "Design Tools";
                ws.Cells[1, 16].Value = "Development Tools";
                ws.Cells[1, 17].Value = "Status";

                
                using (var headerRange = ws.Cells[1, 1, 1, 17])
                {
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 70, 127)); // Hard Blue
                    headerRange.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    headerRange.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                }

                int row = 2;
                foreach (var emp in employees)
                {
                    ws.Cells[row, 1].Value = emp.EmployeeCode;
                    ws.Cells[row, 2].Value = emp.EmployeeName;
                    ws.Cells[row, 3].Value = emp.EmployeeEmailID;
                    ws.Cells[row, 4].Value = emp.DOJ?.ToString("dd-MM-yyyy");
                    ws.Cells[row, 5].Value = emp.Location;
                    ws.Cells[row, 6].Value = emp.Department;
                    ws.Cells[row, 7].Value = emp.Designation;
                    ws.Cells[row, 8].Value = $"{emp.CapitalAsset ?? ""} {(string.IsNullOrEmpty(emp.OtherAsset) ? "" : ", " + emp.OtherAsset)}";

                    
                    var accessPermissions = new List<string>();
                    if (emp.EmailAccountAccess == true) accessPermissions.Add("Email Account Access");
                    if (emp.IdentityDoorAccess == true) accessPermissions.Add("Identity & Door Access");
                    if (emp.SysNetworkAccess == true) accessPermissions.Add("System & Network Access");
                    if (emp.VPNAccess == true) accessPermissions.Add("VPN");
                    if (emp.MFA2FAAccess == true) accessPermissions.Add("MFA/2FA");
                    ws.Cells[row, 9].Value = string.Join(", ", accessPermissions);
                                        
                    var communication = new List<string>();
                    if (emp.OutlookAccess == true) communication.Add("Microsoft Outlook");
                    if (emp.TeamsAccess == true) communication.Add("Microsoft Teams");
                    if (emp.OneDriveAccess == true) communication.Add("Microsoft OneDrive");
                    if (emp.SharePointAccess == true) communication.Add("Microsoft SharePoint");
                    ws.Cells[row, 10].Value = string.Join(", ", communication);
                                        
                    var projectTools = new List<string>();
                    if (emp.Jira == true) projectTools.Add("Jira");
                    if (emp.Asana == true) projectTools.Add("Asana");
                    if (emp.Trello == true) projectTools.Add("Trello");
                    if (emp.ProjectManageNA == true) projectTools.Add("Not Applicable");
                    ws.Cells[row, 11].Value = string.Join(", ", projectTools);
                  
                    var cloud = new List<string>();
                    if (emp.AWS == true) cloud.Add("AWS");
                    if (emp.Azure == true) cloud.Add("Azure");
                    if (emp.CloudFlare == true) cloud.Add("Cloud Flare");
                    if (emp.CloudNotApplicable == true) cloud.Add("Not Applicable");
                    ws.Cells[row, 12].Value = string.Join(", ", cloud);
                    
                    var policies = new List<string>();
                    if (emp.TupPolicyDocument == true) policies.Add("TUP Policy Document");
                    if (emp.InformationSecurityAwareness == true) policies.Add("Information Security Awareness");
                    ws.Cells[row, 13].Value = string.Join(", ", policies);
                                       
                    ws.Cells[row, 14].Value = emp.EmailGroupNames;
                    ws.Cells[row, 15].Value = emp.DesignToolNames;
                    ws.Cells[row, 16].Value = emp.DevelopmentToolNames;
                    ws.Cells[row, 17].Value = emp.OnboardingStatus;

                    row++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                var fileBytes = package.GetAsByteArray();
                return File(
                    fileBytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "EmployeesOnBoardDetails.xlsx"
                );
            }
        }

    }
}