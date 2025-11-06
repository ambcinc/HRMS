using HRMS.Helpers;
using HRMS.Models;
using HRMS.Models.Employee;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;
using System.Data.Entity;
using System.Net.Mail;

namespace HRMS.Controllers
{    
    using static HRMS.Helpers.PartialViewHelper;
    public class EmployeeDashboardController : BaseController
    {
       
        private readonly HRMS_EntityFramework _dbContext;
       
        public EmployeeDashboardController()
        {
            _dbContext = new HRMS_EntityFramework(); 
        }
        public ActionResult Dashboard()
        {
            var model = new EmpDashBoardModel();
            var cuserContext = SiteContext.GetCurrentUserContext();
            model.EmpInfo = cuserContext.EmpInfo;
            model.LoginInfo = cuserContext.LoginInfo;
            return View("~/Views/EmployeeDashboard/Dashboard.cshtml", model);
        }

        public ActionResult SelfService()
        {
            var model = new SelfServiceViewModel();

            if (Session["SiteContext"] != null)
            {
                var siteContext = Session["SiteContext"] as SiteContextModel;
                var employeeid = siteContext.EmpInfo.EmployeeID;

                model.empAsset = _dbContext.Assets.FirstOrDefault(x => x.AllocatedEmployeeID == employeeid);
                model.empOnboardingDetails = _dbContext.ITOnboardings.FirstOrDefault(x => x.EmployeeCode == employeeid && x.OnboardingStatus == "Completed");

                int currentYear = DateTime.Now.Year;

                model.empMaintanance = _dbContext.IT_Maintenance
      .Where(x => x.EmployeeID == employeeid && x.MaintenanceDate.HasValue && x.MaintenanceDate.Value.Year == currentYear)
      .OrderByDescending(x => x.MaintenanceDate)  
      .ToList();

                model.EmpInfo = siteContext.EmpInfo; 
                model.LoginInfo = siteContext.LoginInfo;
                model.Empbasedclients = _dbContext.EmployeeBasedClients
                                                  .Where(x => x.EmployeeID == employeeid && x.EmployeeStatus == "Active")
                                                  .ToList();
                model.ITEmployees = _dbContext.emp_info.Where(x => x.Department.Contains("IT Support")).ToList();
                                
                if (model.EmpInfo.DateofExit != null)
                {
                    var exitDate = model.EmpInfo.DateofExit.Value.Date;
                    var today = DateTime.Now.Date;
                    
                    model.ShowExitTab = exitDate >= today && exitDate <= today.AddDays(2);
                }

                return View("~/Views/EmployeeDashboard/SelfService.cshtml", model);
            }

            return null;
        }

        [HttpPost]
        public JsonResult EmpOnboardAcknowledge(string employeeCode)
        {
            try
            {
                using (var _dbContext = new HRMS_EntityFramework())
                {
                    var employee = _dbContext.ITOnboardings
                                             .FirstOrDefault(e => e.EmployeeCode == employeeCode);
                    if (employee == null)
                    {
                        return Json(new { success = false, message = "Employee not found." });
                    }

                    employee.EmpAcknowledge = true;
                    employee.EmpAcknowledgeDate = DateTime.Now;
                    _dbContext.Entry(employee).State = EntityState.Modified;
                    _dbContext.SaveChanges();
                                       
                    var emailBody = RenderPartialToString(
                        this,
                        "_EmployeeOnboardAcknowledgeEmail",
                        employee,
                        ViewData,
                        TempData
                    );

                    var toEmails = string.Join(",",
                       ConfigurationManager.AppSettings["ITAdminEmail"],
                       ConfigurationManager.AppSettings["HRAdminEmail"]);

                    var emailRequest = new EmailRequest
                    {
                        Body = emailBody,
                        ToEmail = toEmails,
                        CCEmail= employee.EmployeeEmailID,
                        Subject = $"Onboarding Acknowledgment Completed – {employee.EmployeeName}"
                    };

                    EMailHelper.SendEmail(emailRequest);

                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public SelfServiceViewModel GetMaintenanceDataForYear(int year, string empID)
        {
            var model = new SelfServiceViewModel();           
            using (var context = new HRMS_EntityFramework())
            {
                
                if (string.IsNullOrWhiteSpace(empID))
                {
                    model.empMaintanance = context.IT_Maintenance
                      .Where(m => m.MaintenanceDate.HasValue && m.MaintenanceDate.Value.Year == year)
                      .ToList();
                }
                else
                {
                    model.empMaintanance = context.IT_Maintenance
                       .Where(m => m.MaintenanceDate.HasValue && m.MaintenanceDate.Value.Year == year && m.EmployeeID == empID)
                      .ToList();
                }
            }

            return model;
        }

        public ActionResult GetMaintenanceByYear(int year, string empID)
        {
            var model = new SelfServiceViewModel();
            model = GetMaintenanceDataForYear(year, empID);
            return PartialView("_MaintenanceTableRows", model);
        }


        [HttpPost]
        public JsonResult UploadImage(HttpPostedFileBase file, string empID)
        {
            var model = new SelfServiceEmpImageModel();
            try
            {
                var cuserContext = SiteContext.GetCurrentUserContext();

                if (string.IsNullOrEmpty(empID))
                {
                    empID = cuserContext.LoginInfo.EmployeeID;
                }

                if (file != null && file.ContentLength > 0)
                {
                    
                    var uploadsFolderPath = ConfigurationManager.AppSettings["EmpImagesFolderUpload"];

                    if (!Directory.Exists(uploadsFolderPath))
                        Directory.CreateDirectory(uploadsFolderPath);

                    
                    var oldFileNamePattern = $"{empID}.*";
                    var oldFilePath = Directory.GetFiles(uploadsFolderPath, oldFileNamePattern).FirstOrDefault();
                   
                    if (!string.IsNullOrEmpty(oldFilePath))
                    {
                        try
                        {
                            System.IO.File.Delete(oldFilePath);
                            Console.WriteLine($"Deleted old file: {oldFilePath}");
                        }
                        catch (IOException ex)
                        {
                            Console.WriteLine($"Failed to delete file: {oldFilePath}. Error: {ex.Message}");
                            model.JsonResponse.Message = "Failed to delete the existing image.";
                            model.JsonResponse.StatusCode = 500;
                            return Json(model, JsonRequestBehavior.AllowGet);
                        }
                    }
                                       
                    var fileName = Path.GetFileName(file.FileName);
                    var fileExtension = file.ContentType.Split('/')[1];
                    var updatedFileName = $"{empID}.{fileExtension}";
                    var filePath = Path.Combine(uploadsFolderPath, updatedFileName);
                                       
                    using (var fileStream = file.InputStream)
                    {
                        using (var outputStream = System.IO.File.Create(filePath))
                        {
                            fileStream.CopyTo(outputStream);
                        }
                    }

                    var employee = _dbContext.emp_info.FirstOrDefault(e => e.EmployeeID == empID);

                    if (employee != null)
                    {
                        employee.imagepath = updatedFileName;
                        _dbContext.SaveChanges();
                        model.ImageURl = ConfigurationManager.AppSettings["EmpImagesFolder"] + "/" + $"{empID}.{fileExtension}";
                        model.JsonResponse.Message = "Image Uploaded successfully!";
                        model.JsonResponse.StatusCode = 200;

                        if(empID == cuserContext.EmpInfo.EmployeeID)
                        {                           
                            cuserContext.EmpInfo.imagepath = updatedFileName;
                        }                      

                        Session["SiteContext"] = cuserContext;
                    }
                }
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                model.JsonResponse = ErrorHelper.CaptureError(ex);
                return Json(model, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult MaintananceAck(int Sno)
        {           
            var maintenance = _dbContext.IT_Maintenance.FirstOrDefault(m => m.Sno == Sno);

            if (maintenance == null)
            {               
                return HttpNotFound();
            }

            return View("/Views/EmployeeDashboard/EmpMaintananceAcknowledge.cshtml", maintenance);
        }


        [HttpPost]
        public ActionResult AcknowledgeMaintenance(
    string AcknowledgeDate,
    string ProblemCategory,
    string IssueFacing,
    string NewAssetRequirement,
    string Acknowledge,
    int Sno,
    HttpPostedFileBase Image1,
    HttpPostedFileBase Image2,
    HttpPostedFileBase Image3,
    HttpPostedFileBase Image4)
        {
            using (var context = new HRMS_EntityFramework())
            {
                var maintenanceRecord = context.IT_Maintenance.FirstOrDefault(m => m.Sno == Sno);

                if (maintenanceRecord == null)
                    return Json(new { success = false, message = "No record found." });

                if (maintenanceRecord.AcknowledgeDate != null && maintenanceRecord.AcknowledgeDate != DateTime.MinValue)
                    return Json(new { success = true, message = "You've already acknowledged!" });
                
                maintenanceRecord.AcknowledgeDate = string.IsNullOrEmpty(AcknowledgeDate)
                    ? (DateTime?)null
                    : DateTime.Parse(AcknowledgeDate);
                maintenanceRecord.ProblemCategory = ProblemCategory;
                maintenanceRecord.IssueFacing = IssueFacing;
                maintenanceRecord.NewAssetRequirement = NewAssetRequirement;
                maintenanceRecord.Acknowledge = Acknowledge.Equals("Yes", StringComparison.OrdinalIgnoreCase) ? "Yes" : "No";

               
                string ticketingRoot = ConfigurationManager.AppSettings["TicketingFolderPath"];
                string uploadFolder = Path.Combine(ticketingRoot, "Maintenance");

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);
                
                Func<HttpPostedFileBase, string> saveImage = (file) =>
                {
                    if (file == null || file.ContentLength <= 0)
                        return null;

                    string ext = Path.GetExtension(file.FileName);
                    string fileName;
                    string filePath;
                    var rnd = new Random();

                    do
                    {
                        string randomId = rnd.Next(10000, 99999).ToString();
                        fileName = $"{Sno}_{randomId}{ext}";
                        filePath = Path.Combine(uploadFolder, fileName);
                    } while (System.IO.File.Exists(filePath));

                    file.SaveAs(filePath);
                    return filePath;
                };

                
                List<string> savedImagePaths = new List<string>();

                var f1 = saveImage(Image1);
                if (!string.IsNullOrEmpty(f1))
                {
                    maintenanceRecord.ImagePath1 = Path.GetFileName(f1);
                    savedImagePaths.Add(f1);
                }

                var f2 = saveImage(Image2);
                if (!string.IsNullOrEmpty(f2))
                {
                    maintenanceRecord.ImagePath2 = Path.GetFileName(f2);
                    savedImagePaths.Add(f2);
                }

                var f3 = saveImage(Image3);
                if (!string.IsNullOrEmpty(f3))
                {
                    maintenanceRecord.ImagePath3 = Path.GetFileName(f3);
                    savedImagePaths.Add(f3);
                }

                var f4 = saveImage(Image4);
                if (!string.IsNullOrEmpty(f4))
                {
                    maintenanceRecord.ImagePath4 = Path.GetFileName(f4);
                    savedImagePaths.Add(f4);
                }

                context.SaveChanges();

                
                var newNotification = new Notification
                {
                    NotificationDate = DateTime.Now,
                    NotificationFromName = maintenanceRecord.EmployeeName,
                    NotificationFromID = maintenanceRecord.EmployeeID,
                    NotificationToName = maintenanceRecord.AgentName,
                    NotificationToID = maintenanceRecord.AgentID,
                    NotificationType = "Maintanance",
                    Status = maintenanceRecord.Status,
                    Comments = "Acknowledged by employee",
                    CreatedDate = DateTime.Now
                };

                context.Notifications.Add(newNotification);
                context.SaveChanges();

                
                var emailBody = RenderPartialToString(
                    this,
                    "_EmployeeMaintenanceAcknowledgeEmail",
                    maintenanceRecord,
                    ViewData,
                    TempData
                );
               
                var attachments = new List<Attachment>();
                foreach (var path in savedImagePaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        attachments.Add(new Attachment(path));
                    }
                }
                                
                var emailRequest = new EmailRequest
                {
                    Body = emailBody,
                    ToEmail = ConfigurationManager.AppSettings["MaintenanceEmailCC"],
                    CCEmail = maintenanceRecord.EmailId,
                    Subject = "Maintenance Acknowledgment Notification",
                    InMemoryAttachments = attachments
                };

                
                EMailHelper.SendEmail(emailRequest);

                return Json(new { success = true, message = "Maintenance successfully acknowledged and email sent!" });
            }
        }




        public JsonResult GetEmployeesByClient(string clientname)
        {
            var employees = _dbContext.EmployeeBasedClients.Where(x => x.Client == clientname && x.EmployeeStatus == "Active").ToList();
            return Json(employees, JsonRequestBehavior.AllowGet);
        }

       
    }
}