using HRMS.Helpers;
using HRMS.Models;
using HRMS.Models.Employee;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    public class ExitController : Controller
    {
        private readonly HRMS_EntityFramework _dbContext;

        public ExitController()
        {
            _dbContext = new HRMS_EntityFramework();
        }
        public ActionResult Index()
        {
            var model = _dbContext.EmployeeExitITAdminDetails
                .OrderByDescending(e => e.CreatedDate)
                .Select(e => new EmployeeExitAdminDetailsViewModel
                {
                    EmployeeID = e.EmployeeID,
                    EmployeName = e.EmployeeName,
                    DoJ = e.DOJ,
                    EmployeeType = e.EmpStatus,
                    Department = e.Department,
                    Location = e.Location,
                    ExitStatus = e.ReviewStatus,
                    SubmittedBy = e.SubmittedByName,
                    EmpImage = _dbContext.emp_info
                                .Where(emp => emp.EmployeeID == e.EmployeeID)
                                .Select(emp => emp.imagepath)
                                .FirstOrDefault(),
                    AssetID = _dbContext.Assets
                                .Where(a => a.AllocatedEmployeeID == e.EmployeeID)
                                .Select(a => a.AssetID)
                                .FirstOrDefault()
                })
                .ToList();

            return View("~/Views/Exit/ItAdminExitList.cshtml", model);
        }


        public ActionResult ReviewExit(string empId)
        {
            if (string.IsNullOrEmpty(empId))
                return RedirectToAction("Index", "Exit");

            
            var exitDetails = _dbContext.EmployeeExitITAdminDetails
                .FirstOrDefault(e => e.EmployeeID == empId);
            var ITemployees = _dbContext.emp_info.Where(x => x.Department.Contains("IT Support")).ToList();
            
            var employeeAssets = _dbContext.Assets
                .FirstOrDefault(a => a.AllocatedEmployeeID == empId);

            var mainAssets = new List<AssetViewModel>();

            if (employeeAssets != null)
            {
                for (int i = 1; i <= 7; i++)
                {
                    var type = (string)employeeAssets.GetType().GetProperty($"AssetType{i}")?.GetValue(employeeAssets);
                    var serial = (string)employeeAssets.GetType().GetProperty($"AssetSerialNo{i}")?.GetValue(employeeAssets);
                    var image = (string)employeeAssets.GetType().GetProperty($"AssetType{i}Image")?.GetValue(employeeAssets);

                    if (!string.IsNullOrEmpty(type))
                    {
                        mainAssets.Add(new AssetViewModel
                        {
                            SNo = i,
                            AssetID = employeeAssets.AssetID,
                            AssetType = type,
                            AssetSerialNo = serial,
                            AssetImage = image,
                            AllocatedStatus = employeeAssets.AllocatedStatus,
                            ConditionStatus = "",
                            Remarks = "",
                            Model = employeeAssets.Model,
                            AllocatedEmployeeName = employeeAssets.AllocatedEmployeeName,
                            AllocatedEmployeeID = employeeAssets.AllocatedEmployeeID,
                            AssignedDate = employeeAssets.AssignedDate
                        });
                    }
                }
            }
                       
            var otherAssets = _dbContext.OtherAssets
                .Where(a => a.AllocatedEmployeeID == empId)
                .Select(a => new AssetViewModel
                {
                    SNo = a.SNo,
                    AssetID = a.AssetID,
                    AssetType = a.AssetType1,
                    AssetSerialNo = a.AssetSerialNo1,
                    AssetImage = a.AssetType1Image,
                    AllocatedStatus = a.AllocatedStatus,
                    ConditionStatus = "",
                    Remarks = "",
                    Model = a.Model,
                    AllocatedEmployeeName = a.AllocatedEmployeeName,
                    AllocatedEmployeeID = a.AllocatedEmployeeID,
                    AssignedDate = a.AssignedDate
                }).ToList();
            
            var model = new EmployeeExitReviewViewModel
            {
                EmployeeID = exitDetails?.EmployeeID,
                EmployeeName = exitDetails?.EmployeeName,
                Designation = exitDetails?.Designation,
                Department = exitDetails?.Department,
                Location = exitDetails?.Location,
                DOJ = exitDetails?.DOJ,
                DOR = exitDetails?.DOE,
                EmpStatus = exitDetails?.EmpStatus,
                ExitDetails = exitDetails,
                ITDeptEmployees = ITemployees,
                MainAssets = mainAssets,
                OtherAssets = otherAssets
            };

            return View("~/Views/Exit/ReviewExitView.cshtml", model);
        }

        private string SaveFile(HttpPostedFileBase file, string assetID)
        {
            if (file != null && file.ContentLength > 0)
            {
                var ticketingFolderPath = ConfigurationManager.AppSettings["TicketingFolderPath"];
                string assetsFolderPath = Path.Combine(ticketingFolderPath, "DamagedAssets");

                if (!Directory.Exists(assetsFolderPath))
                    Directory.CreateDirectory(assetsFolderPath);

                string assetFolderPath = Path.Combine(assetsFolderPath, assetID);
                if (!Directory.Exists(assetFolderPath))
                    Directory.CreateDirectory(assetFolderPath);

                string fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Path.GetFileName(file.FileName)}";
                string filePath = Path.Combine(assetFolderPath, fileName);
                file.SaveAs(filePath);

                return Path.Combine(assetID, fileName); // save relative path in DB
            }
            return null;
        }


        [HttpPost]
        public JsonResult SaveExitReview(List<HttpPostedFileBase> files, AssetExitPayload payload)
        {
            if (payload == null || string.IsNullOrEmpty(payload.exitDetails.EmployeeID))
                return Json(new { success = false, message = "Invalid payload" });

            using (var transaction = _dbContext.Database.BeginTransaction())
            {
                try
                {
                    // --- Save / Update Asset Returns ---
                    for (int i = 0; i < payload.assets.Count; i++)
                    {
                        var asset = payload.assets[i];
                        var assetReturn = new EmployeeAssetReturn
                        {
                            EmployeeID = asset.EmployeeID,
                            AssetID = asset.AssetID,
                            AssetType = asset.AssetType,
                            AssetSerialNo = asset.AssetSerialNo,
                            ReturnedStatus = asset.ReturnedStatus,
                            Condition = asset.Condition,
                            Remarks = asset.Remarks,
                            ReturnDate = DateTime.Now,
                            CreatedBy = User.Identity.Name
                        };

                        if (files != null && i < files.Count && files[i] != null)
                        {
                            string savedFilePath = SaveFile(files[i], asset.AssetID);
                            if (!string.IsNullOrEmpty(savedFilePath))
                            {
                                assetReturn.DamageImagePath = "/DamagedAssets/" + savedFilePath;
                                assetReturn.DamageCost = asset.DamageCost;
                                assetReturn.DamageComments = asset.DamageComments;
                            }
                        }

                        _dbContext.EmployeeAssetReturns.Add(assetReturn);
                    }

                    _dbContext.SaveChanges();

                    // --- Fetch and update existing EmployeeExitITAdminDetail ---
                    var form = payload.exitDetails;
                    var exitDetail = _dbContext.EmployeeExitITAdminDetails
                                        .FirstOrDefault(x => x.EmployeeID == form.EmployeeID);

                    if (exitDetail == null)
                        return Json(new { success = false, message = "Employee exit details not found." });

                    // Update existing record
                    exitDetail.EmailAccountDisabled = form.EmailAccountDisabled;
                    exitDetail.EmailAccountRemarks = form.EmailAccountRemarks;
                    exitDetail.IdentityAccessRemoved = form.IdentityAccessRemoved;
                    exitDetail.IdentityAccessRemarks = form.IdentityAccessRemarks;
                    exitDetail.SystemNetworkAccessTerminated = form.SystemNetworkAccessTerminated;
                    exitDetail.SystemNetworkRemarks = form.SystemNetworkRemarks;
                    exitDetail.VPNAccessRevoked = form.VPNAccessRevoked;
                    exitDetail.VPNRemarks = form.VPNRemarks;
                    exitDetail.MFARemoved = form.MFARemoved;
                    exitDetail.MFARemarks = form.MFARemarks;
                    exitDetail.CommunicationPlatform = form.CommunicationPlatform;
                    exitDetail.CommunicationRemarks = form.CommunicationRemarks;
                    exitDetail.ProjectManagementTool = form.ProjectManagementTool;
                    exitDetail.ProjectToolRemarks = form.ProjectToolRemarks;
                    exitDetail.CloudAccessRevoked = form.CloudAccessRevoked;
                    exitDetail.CloudRemarks = form.CloudRemarks;
                    exitDetail.EmaiGroupsAccess = form.EmaiGroupsAccess;
                    exitDetail.EmaiGroupsRemarks = form.EmaiGroupsRemarks;
                    exitDetail.DevelopmentToolAccess = form.DevelopmentToolAccess;
                    exitDetail.DevelopmentToolRemarks = form.DevelopmentToolRemarks;
                    exitDetail.AccesPermissionsOverallComments = form.AccesPermissionsOverallComments;
                    exitDetail.BackupData = form.BackupData;
                    exitDetail.BackupDataRemarks = form.BackupDataRemarks;
                    exitDetail.ClientDataSecured = form.ClientDataSecured;
                    exitDetail.ClientDataSecuredRemarks = form.ClientDataSecuredRemarks;
                    exitDetail.PersonalData = form.PersonalData;
                    exitDetail.PersonalDataRemarks = form.PersonalDataRemarks;
                    exitDetail.DataWiping = form.DataWiping;
                    exitDetail.DataWipingRemarks = form.DataWipingRemarks;
                    exitDetail.AccessManagementRemoval = form.AccessManagementRemoval;
                    exitDetail.AccessManagementRemarks = form.AccessManagementRemarks;
                    exitDetail.TransferCredentials = form.TransferCredentials;
                    exitDetail.TransferCredentialRemarks = form.TransferCredentialRemarks;
                    exitDetail.DataBackupTransferOverallComments = form.DataBackupTransferOverallComments;
                    exitDetail.SubmittedByName = form.SubmittedByName;
                    exitDetail.SubmittedById = form.SubmittedById;
                    exitDetail.ReviewStatus = form.ReviewStatus;
                    exitDetail.UpdatedBy = User.Identity.Name;
                    exitDetail.UpdatedDate = DateTime.Now;

                    _dbContext.Entry(exitDetail).State = System.Data.Entity.EntityState.Modified;
                    _dbContext.SaveChanges();

                    transaction.Commit();
                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }



        [HttpPost]
        public JsonResult SendDamageNotification(
     string EmployeeID,
     string AssetID,
     string AssetType,
     string Remarks,
     string Cost,
     HttpPostedFileBase DamageImageFile)  // <-- use file instead of Base64
        {
            try
            {
                Attachment imageAttachment = null;

                if (DamageImageFile != null && DamageImageFile.ContentLength > 0)
                {
                    // Optional: save the file to server
                    string savedFilePath = SaveFile(DamageImageFile, AssetID);

                    // Attach file directly from stream
                    var stream = DamageImageFile.InputStream;
                    imageAttachment = new Attachment(stream, $"{AssetID}_DamageImage{Path.GetExtension(DamageImageFile.FileName)}");
                }

                string body = $@"
        <html>
        <body style='font-family:Segoe UI, Arial, sans-serif; font-size:14px; color:#333;'>
            <h3 style='color:#2b5797;'>Asset Damage Report</h3>
            <p>The following asset has been reported as damaged:</p>
            <table style='border-collapse:collapse; width:100%;'>
                <tr><td><b>Employee ID:</b></td><td>{EmployeeID}</td></tr>
                <tr><td><b>Asset ID:</b></td><td>{AssetID}</td></tr>
                <tr><td><b>Asset Type:</b></td><td>{AssetType}</td></tr>
                <tr><td><b>Estimated Cost:</b></td><td>₹{Cost}</td></tr>
                <tr><td><b>Remarks:</b></td><td>{Remarks}</td></tr>
            </table>
            {(imageAttachment != null ? "<p><b>Attached Image:</b> Damaged photo attached below.</p>" : "")}
            <p>Regards,<br><b>HRMS Exit Team</b></p>
        </body>
        </html>";

                var emailRequest = new EmailRequest
                {
                    ToEmail = ConfigurationManager.AppSettings["AssetDamageToEmail"],
                    CCEmail = ConfigurationManager.AppSettings["AssetDamageCCEmail"],
                    Subject = $"Asset Damage Notification - {AssetType} ({AssetID})",
                    Body = body,
                    InMemoryAttachments = imageAttachment != null ? new List<Attachment> { imageAttachment } : null
                };

                EMailHelper.SendEmail(emailRequest);

                return Json(new { success = true, message = "Damage email sent successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        public ActionResult EmpExitForms(string empId)
        {
            if (string.IsNullOrEmpty(empId))
                return HttpNotFound();

            var empInfo = _dbContext.emp_info.FirstOrDefault(e => e.EmployeeID == empId);
            if (empInfo == null)
                return HttpNotFound();
            
            var exitFeedback = _dbContext.EmployeeExitDetails.FirstOrDefault(e => e.EmployeeID == empId);
          
            var assets = _dbContext.Assets
                        .Where(a => a.AllocatedEmployeeID == empId)
                        .Select(a => new EmployeeAssetModel
                        {
                            AssetID = a.AssetID,                           
                            AssetType = a.AssetType1,                            
                            Remarks = a.Remarks
                        }).ToList();

            var model = new EmpExitFormModel
            {
                EmployeeID = empInfo.EmployeeID,
                EmployeeName = empInfo.EmployeeName,
                Designation = empInfo.Designation,
                DOJ = empInfo.DOJ,
                DOR = exitFeedback?.DOR ?? DateTime.Now,
                Location = empInfo.Location,
                Address = empInfo.PresentAddress,

                // Exit Feedback
                Reason_HigherStudies = exitFeedback?.Reason_HigherStudies ?? false,
                Reason_HealthFactors = exitFeedback?.Reason_HealthFactors ?? false,
                Reason_BetterOpportunity = exitFeedback?.Reason_BetterOpportunity ?? false,
                Reason_Relocation = exitFeedback?.Reason_Relocation ?? false,
                Reason_PersonalReasons = exitFeedback?.Reason_PersonalReasons ?? false,
                Reason_JobDifferent = exitFeedback?.Reason_JobDifferent ?? false,
                Reason_OverseasOpportunity = exitFeedback?.Reason_OverseasOpportunity ?? false,
                Reason_Others = exitFeedback?.Reason_Others ?? false,
                Reason_OthersText = exitFeedback?.Reason_OthersText,

                Rating_WorkEnvironment = exitFeedback?.Rating_WorkEnvironment,
                Rating_CompanyCulture = exitFeedback?.Rating_CompanyCulture,
                Rating_RoleResponsibilities = exitFeedback?.Rating_RoleResponsibilities,
                Rating_CareerGrowth = exitFeedback?.Rating_CareerGrowth,
                Rating_WorkLifeBalance = exitFeedback?.Rating_WorkLifeBalance,
                Rating_Recognition = exitFeedback?.Rating_Recognition,

                ResourcesProvided = exitFeedback?.ResourcesProvided,
                ResourcesProvided_Comments = exitFeedback?.ResourcesProvided_Comments,

                TeamSupport = exitFeedback?.TeamSupport,
                TeamSupport_Comments = exitFeedback?.TeamSupport_Comments,

                SkillsUtilized = exitFeedback?.SkillsUtilized,
                SkillsUtilized_Comments = exitFeedback?.SkillsUtilized_Comments,

                CompensationSatisfaction = exitFeedback?.CompensationSatisfaction,
                CompensationSatisfaction_Comments = exitFeedback?.CompensationSatisfaction_Comments,

                WorkAcknowledged = exitFeedback?.WorkAcknowledged,
                WorkAcknowledged_Comments = exitFeedback?.WorkAcknowledged_Comments,

                RejoinFuture = exitFeedback?.RejoinFuture,
                RejoinFuture_Comments = exitFeedback?.RejoinFuture_Comments,

                RecommendCompany = exitFeedback?.RecommendCompany,
                RecommendCompany_Comments = exitFeedback?.RecommendCompany_Comments,

                // IT / Assets
                EmployeeAssets = assets                
               
            };

            return View("~/Views/Exit/EmpExitForms.cshtml", model);
        }


        [HttpPost]
        public JsonResult SaveFeedback(EmployeeExitDetail formData)
        {
            try
            {
                if (string.IsNullOrEmpty(formData.EmployeeID))
                    return Json(new { success = false, message = "Employee ID is missing." });

                var empInfo = _dbContext.emp_info.FirstOrDefault(e => e.EmployeeID == formData.EmployeeID);
                if (empInfo == null)
                    return Json(new { success = false, message = "Employee not found." });

                var feedback = _dbContext.EmployeeExitDetails
                    .FirstOrDefault(e => e.EmployeeID == formData.EmployeeID);

                if (feedback == null)
                {
                    feedback = new EmployeeExitDetail
                    {
                        EmployeeID = formData.EmployeeID,
                        EmployeeName = empInfo.EmployeeName,
                        Designation = empInfo.Designation,
                        DOJ = empInfo.DOJ,
                        DOR = DateTime.Now,
                        Location = empInfo.Location,
                        Address = empInfo.PresentAddress,
                        CreatedDate = DateTime.Now
                    };
                    _dbContext.EmployeeExitDetails.Add(feedback);
                }
                else
                {
                    feedback.UpdatedDate = DateTime.Now;
                    feedback.UpdatedByName = empInfo.EmployeeName;
                }

                // ✅ Map feedback fields
                feedback.Reason_HigherStudies = formData.Reason_HigherStudies;
                feedback.Reason_HealthFactors = formData.Reason_HealthFactors;
                feedback.Reason_BetterOpportunity = formData.Reason_BetterOpportunity;
                feedback.Reason_Relocation = formData.Reason_Relocation;
                feedback.Reason_PersonalReasons = formData.Reason_PersonalReasons;
                feedback.Reason_JobDifferent = formData.Reason_JobDifferent;
                feedback.Reason_OverseasOpportunity = formData.Reason_OverseasOpportunity;
                feedback.Reason_Others = formData.Reason_Others;
                feedback.Reason_OthersText = formData.Reason_OthersText;

                feedback.Rating_WorkEnvironment = formData.Rating_WorkEnvironment;
                feedback.Rating_CompanyCulture = formData.Rating_CompanyCulture;
                feedback.Rating_RoleResponsibilities = formData.Rating_RoleResponsibilities;
                feedback.Rating_CareerGrowth = formData.Rating_CareerGrowth;
                feedback.Rating_WorkLifeBalance = formData.Rating_WorkLifeBalance;
                feedback.Rating_Recognition = formData.Rating_Recognition;

                feedback.ResourcesProvided = formData.ResourcesProvided;
                feedback.ResourcesProvided_Comments = formData.ResourcesProvided_Comments;
                feedback.TeamSupport = formData.TeamSupport;
                feedback.TeamSupport_Comments = formData.TeamSupport_Comments;
                feedback.SkillsUtilized = formData.SkillsUtilized;
                feedback.SkillsUtilized_Comments = formData.SkillsUtilized_Comments;
                feedback.CompensationSatisfaction = formData.CompensationSatisfaction;
                feedback.CompensationSatisfaction_Comments = formData.CompensationSatisfaction_Comments;
                feedback.WorkAcknowledged = formData.WorkAcknowledged;
                feedback.WorkAcknowledged_Comments = formData.WorkAcknowledged_Comments;
                feedback.RejoinFuture = formData.RejoinFuture;
                feedback.RejoinFuture_Comments = formData.RejoinFuture_Comments;
                feedback.RecommendCompany = formData.RecommendCompany;
                feedback.RecommendCompany_Comments = formData.RecommendCompany_Comments;

                _dbContext.SaveChanges();
              
                var ticketingFolderPath = ConfigurationManager.AppSettings["TicketingFolderPath"];
                string pdfFolder = Path.Combine(ticketingFolderPath, "ExitDocuments"); 
                                
                if (!Directory.Exists(pdfFolder))
                    Directory.CreateDirectory(pdfFolder);

                
                var pdfFileName = $"ExitFeedback_{feedback.EmployeeID}.pdf";
                var pdfFullPath = Path.Combine(pdfFolder, pdfFileName);

                
                var pdfResult = new Rotativa.ViewAsPdf("ExitFeedbackPDF", feedback)
                {
                    FileName = pdfFileName
                };

                byte[] pdfBytes = pdfResult.BuildFile(ControllerContext);
                System.IO.File.WriteAllBytes(pdfFullPath, pdfBytes);
             
                feedback.ExitFeedbackPDFPath = Path.Combine("ExitDocuments", pdfFileName);
                _dbContext.SaveChanges();

                return Json(new { success = true, pdfPath = feedback.ExitFeedbackPDFPath });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult ExitView()
        {
              return View("~/Views/Exit/AdminExitView.cshtml");
        }


        public ActionResult Sample2()
        {
            return View("~/Views/Exit/Sample2View.cshtml");
        }
    }
}