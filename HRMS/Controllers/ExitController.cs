using HRMS.Helpers;
using HRMS.Models;
using HRMS.Models.Employee;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    using static HRMS.Helpers.PartialViewHelper;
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
                    DoE = e.DOE,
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
         
            var ITemployees = _dbContext.emp_info
                .Where(x => x.Department.Contains("IT Support"))
                .ToList();
          
            var employeeAssets = _dbContext.Assets
                .FirstOrDefault(a => a.AllocatedEmployeeID == empId);
                       
            var assetReturns = _dbContext.EmployeeAssetReturns
                .Where(r => r.EmployeeID == empId)
                .ToList();

            var mainAssets = new List<AssetViewModel>();
            var otherAssets = new List<AssetViewModel>();

            if (employeeAssets != null)
            {
                for (int i = 1; i <= 7; i++)
                {
                    var type = (string)employeeAssets.GetType().GetProperty($"AssetType{i}")?.GetValue(employeeAssets);
                    var serial = (string)employeeAssets.GetType().GetProperty($"AssetSerialNo{i}")?.GetValue(employeeAssets);
                    var image = (string)employeeAssets.GetType().GetProperty($"AssetType{i}Image")?.GetValue(employeeAssets);

                    if (!string.IsNullOrEmpty(type))
                    {
                        var returned = assetReturns.FirstOrDefault(r =>
                            r.AssetID == employeeAssets.AssetID &&
                            r.AssetType == type &&
                            r.AssetSerialNo == serial);

                        mainAssets.Add(new AssetViewModel
                        {
                            SNo = i,
                            AssetID = employeeAssets.AssetID,
                            AssetType = type,
                            AssetSerialNo = serial,
                            AssetImage = image,
                            AllocatedStatus = employeeAssets.AllocatedStatus,
                            ConditionStatus = returned?.Condition ?? "",
                            Remarks = returned?.Remarks ?? "",
                            Model = employeeAssets.Model,
                            AllocatedEmployeeName = employeeAssets.AllocatedEmployeeName,
                            AllocatedEmployeeID = employeeAssets.AllocatedEmployeeID,
                            AssignedDate = employeeAssets.AssignedDate,
                          AssignedBy= employeeAssets.AssignedBy,
                          AssignedByEmpID = employeeAssets.AssignedByEmpID,
                            DamageCost = returned?.DamageCost,
                            DamageComments = returned?.DamageComments,
                            DamageImagePath = returned?.DamageImagePath
                        });
                    }
                }
            }

            var employeeOtherAssets = _dbContext.OtherAssets
            .Where(o => o.AllocatedEmployeeID == empId)
            .ToList();

            foreach (var other in employeeOtherAssets)
            {
                var returned = assetReturns.FirstOrDefault(r =>
                    r.AssetID == other.AssetID &&
                    r.AssetType == other.AssetType1 &&
                    r.AssetSerialNo == other.AssetSerialNo1);

                otherAssets.Add(new AssetViewModel
                {
                    SNo = otherAssets.Count + 1,
                    AssetID = other.AssetID,
                    AssetType = other.AssetType1,
                    AssetSerialNo = other.AssetSerialNo1,
                    AssetImage = other.AssetType1Image,
                    AllocatedStatus = other.AllocatedStatus,
                    Model = other.Model,
                    AllocatedEmployeeName = other.AllocatedEmployeeName,
                    AllocatedEmployeeID = other.AllocatedEmployeeID,
                    AssignedDate = other.AssignedDate,
                    AssignedBy = other.AssignedBy,
                    AssignedByEmpID = other.AssignedByEmpID,
                    ConditionStatus = returned?.Condition ?? "",
                    Remarks = returned?.Remarks ?? "",
                    DamageCost = returned?.DamageCost,
                    DamageComments = returned?.DamageComments,
                    DamageImagePath = returned?.DamageImagePath
                });
            }
        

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
                
                string safeAssetID = string.Concat(assetID.Split(Path.GetInvalidFileNameChars()));

                string assetFolderPath = Path.Combine(assetsFolderPath, safeAssetID);
                if (!Directory.Exists(assetFolderPath))
                    Directory.CreateDirectory(assetFolderPath);
                            
                string safeFileName = $"{DateTime.Now:yyyyMMddHHmmss}_{string.Concat(Path.GetFileName(file.FileName).Split(Path.GetInvalidFileNameChars()))}";

                string filePath = Path.Combine(assetFolderPath, safeFileName);
                file.SaveAs(filePath);
                               
                return Path.Combine(safeAssetID, safeFileName).Replace("\\", "/");
            }
            return null;
        }



        [HttpPost]
        public JsonResult SaveExitReview()
        {
            try
            {
                
                var assetsJson = Request.Form["AssetsJson"];
                var exitDetailsJson = Request.Form["ExitDetailsJson"];

                if (string.IsNullOrEmpty(exitDetailsJson))
                    return Json(new { success = false, message = "Exit details not received" });

                
                var payload = new AssetExitPayload
                {
                    assets = !string.IsNullOrEmpty(assetsJson)
                                ? JsonConvert.DeserializeObject<List<AssetReturnViewModel>>(assetsJson)
                                : new List<AssetReturnViewModel>(),
                    exitDetails = JsonConvert.DeserializeObject<EmployeeExitITAdminDetail>(exitDetailsJson)
                };

                var files = Request.Files; 

                using (var transaction = _dbContext.Database.BeginTransaction())
                {                
                    for (int i = 0; i < payload.assets.Count; i++)
                    {
                        var asset = payload.assets[i];
                                             
                        var existingAssetReturn = _dbContext.EmployeeAssetReturns
                            .FirstOrDefault(a => a.EmployeeID == asset.EmployeeID && a.AssetType == asset.AssetType);

                        if (existingAssetReturn != null)
                        {                           
                            existingAssetReturn.AssetType = asset.AssetType;
                            existingAssetReturn.AssetSerialNo = asset.AssetSerialNo;
                            existingAssetReturn.ReturnedStatus = asset.ReturnedStatus;
                            existingAssetReturn.Condition = asset.Condition;
                            existingAssetReturn.Remarks = asset.Remarks;
                            existingAssetReturn.ReturnDate = DateTime.Now;
                            existingAssetReturn.DamageCost = asset.DamageCost;
                            existingAssetReturn.DamageComments = asset.DamageComments;
                            
                            var expectedKey = $"Assets[{i}].DamageFile";
                            var file = files[expectedKey];
                            if (file != null && file.ContentLength > 0)
                            {
                                string relativePath = SaveFile(file, asset.AssetID);
                                if (!string.IsNullOrEmpty(relativePath))
                                {
                                    existingAssetReturn.DamageImagePath = relativePath;
                                }
                            }

                            _dbContext.Entry(existingAssetReturn).State = System.Data.Entity.EntityState.Modified;
                        }
                        else
                        {                            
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
                                CreatedBy = User.Identity.Name,
                                DamageCost = asset.DamageCost,
                                DamageComments = asset.DamageComments
                            };

                            var expectedKey = $"Assets[{i}].DamageFile";
                            var file = files[expectedKey];
                            if (file != null && file.ContentLength > 0)
                            {
                                string relativePath = SaveFile(file, asset.AssetID);
                                if (!string.IsNullOrEmpty(relativePath))
                                {
                                    assetReturn.DamageImagePath = relativePath;
                                }
                            }

                            _dbContext.EmployeeAssetReturns.Add(assetReturn);
                        }
                    }

                    _dbContext.SaveChanges();

                    var form = payload.exitDetails;
                    var exitDetail = _dbContext.EmployeeExitITAdminDetails
                        .FirstOrDefault(x => x.EmployeeID == form.EmployeeID);

                    if (exitDetail == null)
                        return Json(new { success = false, message = "Employee record not found." });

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
                    exitDetail.OverallAssetsComments = form.OverallAssetsComments;
                    exitDetail.SubmittedByName = form.SubmittedByName;
                    exitDetail.SubmittedById = form.SubmittedById;
                    exitDetail.SubmissionDate = form.SubmissionDate;
                    exitDetail.ReviewStatus = form.ReviewStatus;                   
                    exitDetail.ItAdminAcknowledge = form.ItAdminAcknowledge;
                    exitDetail.UpdatedBy = User.Identity.Name;
                    exitDetail.UpdatedDate = DateTime.Now;

                    _dbContext.Entry(exitDetail).State = System.Data.Entity.EntityState.Modified;
                    _dbContext.SaveChanges();


                    if (exitDetail.ReviewStatus == "Completed")
                    {
                        string emailBody = RenderPartialToString(
                            this,
                            "~/Views/Shared/_EmployeeExitReviewCompletedEmail.cshtml",
                            exitDetail,
                            ViewData,
                            TempData
                        );

                        string subject = $"Employee Exit Review Completed by IT - {exitDetail.SubmittedByName} ({exitDetail.SubmittedById})";
                        subject = Regex.Replace(subject, @"\s+", " ").Trim();

                        var emailRequest = new EmailRequest
                        {
                            ToEmail = ConfigurationManager.AppSettings["HRAdminEmail"],
                            CCEmail = ConfigurationManager.AppSettings["ITAdminEmail"],
                            Subject = subject,
                            Body = emailBody
                        };

                        EMailHelper.SendEmail(emailRequest);
                    }


                    transaction.Commit();
                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult UploadSignatureAndGeneratePdf(string empId, HttpPostedFileBase SignatureFile)
        {
            if (SignatureFile == null || SignatureFile.ContentLength == 0)
                return Json(new { success = false, message = "Please upload a signature file." });
           
            string signatureFolder = Server.MapPath("~/Assets/EmpSignatures/");
            if (!Directory.Exists(signatureFolder))
                Directory.CreateDirectory(signatureFolder);
            
            string fileExtension = Path.GetExtension(SignatureFile.FileName);
            string signatureFileName = $"Emp_{empId}{fileExtension}";
            string signatureFilePath = Path.Combine(signatureFolder, signatureFileName);
                        
            if (System.IO.File.Exists(signatureFilePath))
                System.IO.File.Delete(signatureFilePath);
         
            SignatureFile.SaveAs(signatureFilePath);
         
            var emp = _dbContext.EmployeeExitDetails.FirstOrDefault(e => e.EmployeeID == empId);

            if (emp == null)
                return Json(new { success = false, message = "Employee not found." });

            emp.AgreementSignatureImagePath = "/Assets/EmpSignatures/" + signatureFileName;
            _dbContext.SaveChanges();
           
            var model = new EmpExitFormModel
            {
                EmployeeName = emp.EmployeeName,
                DOR = emp.DOR,
                Designation = emp.Designation,
                DOJ = emp.DOJ,
                Location= emp.Location,
                EmployeeID= emp.EmployeeID,
                AgreementSignatureImagePath = emp.AgreementSignatureImagePath               
            };
                      
            var pdfResult = new Rotativa.ViewAsPdf("~/Views/Exit/ExitAgreementPDF.cshtml", model)
            {
                FileName = $"Exit_Agreement_{empId}.pdf"
            };
            byte[] pdfBytes = pdfResult.BuildFile(ControllerContext);

            var ticketingFolderPath = ConfigurationManager.AppSettings["TicketingFolderPath"];
            var pdfFolder = Path.Combine(ticketingFolderPath, "ExitDocuments");
            if (!Directory.Exists(pdfFolder))
                Directory.CreateDirectory(pdfFolder);

            var pdfFileName = $"Exit_Agreement_{empId}.pdf";
            var pdfFullPath = Path.Combine(pdfFolder, pdfFileName);
            System.IO.File.WriteAllBytes(pdfFullPath, pdfBytes);

            {
                emp.ExitAgreementPDFPath = pdfFullPath;
                _dbContext.SaveChanges();
            }                
                   
            return Json(new
            {
                success = true,
                imagePath = emp.AgreementSignatureImagePath,
                pdfPath = emp.ExitAgreementPDFPath
            });
        }


        [HttpPost]
        public JsonResult SendDamageNotification(string EmployeeID, string AssetID, string AssetType, string Remarks, string Cost,
         HttpPostedFileBase DamageImageFile) 
        {
            try
            {
                Attachment imageAttachment = null;

                if (DamageImageFile != null && DamageImageFile.ContentLength > 0)
                {
                    string savedFilePath = SaveFile(DamageImageFile, AssetID);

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
            {(imageAttachment != null ? "<p><b>Attached Image:</b> Damaged Image attached please find.</p>" : "")}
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

        [HttpPost]
        public ActionResult SendExitCompletionEmail(string empId)
        {
            try
            {
                using (var _dbContext = new HRMS_EntityFramework())
                {                    
                    var exitDetail = _dbContext.EmployeeExitDetails
                        .FirstOrDefault(e => e.EmployeeID == empId);

                    if (exitDetail == null)
                        return Json(new { success = false, message = "Employee exit details not found." });

                    var attachments = new List<Attachment>();

                    if (!string.IsNullOrEmpty(exitDetail.ExitFeedbackPDFPath) && System.IO.File.Exists(exitDetail.ExitFeedbackPDFPath))
                        attachments.Add(new Attachment(exitDetail.ExitFeedbackPDFPath));

                    if (!string.IsNullOrEmpty(exitDetail.ITClearancePDFPath) && System.IO.File.Exists(exitDetail.ITClearancePDFPath))
                        attachments.Add(new Attachment(exitDetail.ITClearancePDFPath));

                    if (!string.IsNullOrEmpty(exitDetail.ExitAgreementPDFPath) && System.IO.File.Exists(exitDetail.ExitAgreementPDFPath))
                        attachments.Add(new Attachment(exitDetail.ExitAgreementPDFPath));

                    if (!attachments.Any())
                        return Json(new { success = false, message = "No documents found to send." });

                    string emailBody = $@"Dear HR,<br/><br/>" +
                                       $"Employee <b>{exitDetail.EmployeeName}</b> (Employee Code: {exitDetail.EmployeeID}) has completed all exit formalities.<br/>" +
                                       $"Please find the attached documents.<br/><br/>";

                    var emailRequest = new EmailRequest
                    {
                        ToEmail = ConfigurationManager.AppSettings["HRExitToEmail"],
                        CCEmail = ConfigurationManager.AppSettings["HRExitCCEmail"],
                        Subject = $"Employee Exit Completion - {exitDetail.EmployeeName}",
                        Body = emailBody,
                        InMemoryAttachments = attachments.Any() ? attachments : null
                    };

                    EMailHelper.SendEmail(emailRequest);

                    exitDetail.EmpExitFeedbackform = true;
                    exitDetail.EmpExitITclearance = true;
                    exitDetail.EmpExitAgreement = true;
                    exitDetail.EmpExitDocumentSent = true;

                    _dbContext.SaveChanges();

                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        [HttpPost]
        public ActionResult SubmitITClearance(string empId, bool itAcknowledge)
        {
            if (string.IsNullOrEmpty(empId))
                return Json(new { success = false, message = "Employee ID missing" });

            // 🔹 Get employee info first
            var empInfo = _dbContext.emp_info.FirstOrDefault(e => e.EmployeeID == empId);
            if (empInfo == null)
                return Json(new { success = false, message = "Employee not found" });

            // 🔹 Check if exit record exists; create one if not
            var exitDetail = _dbContext.EmployeeExitDetails.FirstOrDefault(e => e.EmployeeID == empId);
            if (exitDetail == null)
            {
                exitDetail = new EmployeeExitDetail
                {
                    EmployeeID = empInfo.EmployeeID,
                    EmployeeName = empInfo.EmployeeName,
                    Designation = empInfo.Designation,
                    DOJ = empInfo.DOJ,
                    DOR = empInfo.DateofExit,
                    Location = empInfo.Location,
                    Address = empInfo.PresentAddress,
                    IT_Acknowledge = itAcknowledge,
                    CreatedDate = DateTime.Now                    
            };

                _dbContext.EmployeeExitDetails.Add(exitDetail);
            }
            else
            {
                exitDetail.IT_Acknowledge = itAcknowledge;
            }

            _dbContext.SaveChanges();

            // 🔹 Fetch related data
            var empOnboardDetails = _dbContext.ITOnboardings.FirstOrDefault(e => e.EmployeeCode == empId);
            var employeeAssets = _dbContext.Assets.FirstOrDefault(a => a.AllocatedEmployeeID == empId);
            var mainAssets = new List<EmployeeAssetModel>();

            if (employeeAssets != null)
            {
                for (int i = 1; i <= 7; i++)
                {
                    var type = (string)employeeAssets.GetType().GetProperty($"AssetType{i}")?.GetValue(employeeAssets);
                    var serial = (string)employeeAssets.GetType().GetProperty($"AssetSerialNo{i}")?.GetValue(employeeAssets);
                    var image = (string)employeeAssets.GetType().GetProperty($"AssetType{i}Image")?.GetValue(employeeAssets);

                    if (!string.IsNullOrEmpty(type))
                    {
                        mainAssets.Add(new EmployeeAssetModel
                        {
                            AssetID = employeeAssets.AssetID,
                            AssetType = type,
                            AssetSerialNo = serial,
                            AssetImage = image,
                            AllocatedBy = employeeAssets.AssignedBy,
                            AssignedDate = employeeAssets.AssignedDate
                        });
                    }
                }
            }

            var otherAssets = _dbContext.OtherAssets
                .Where(a => a.AllocatedEmployeeID == empId)
                .ToList();
                        
            var model = new EmpExitFormModel
            {
                EmployeeID = empId,
                EmployeeName = empInfo.EmployeeName,
                Designation = empInfo.Designation,
                DOJ = empInfo.DOJ,
                DOR = exitDetail.DOR,
                Location = empInfo.Location,
                Address = empInfo.PresentAddress,
                EmployeeAssets = mainAssets,
                EmpOtherAssets = otherAssets,
                empOnboardingDetails = empOnboardDetails,
                IT_Acknowledge = itAcknowledge
            };

            // 🔹 Generate and save PDF
            var pdfResult = new Rotativa.ViewAsPdf("~/Views/Exit/ITClearancePDF.cshtml", model)
            {
                FileName = $"IT_Clearance_{empId}.pdf"
            };
            byte[] pdfBytes = pdfResult.BuildFile(ControllerContext);

            var ticketingFolderPath = ConfigurationManager.AppSettings["TicketingFolderPath"];
            var pdfFolder = Path.Combine(ticketingFolderPath, "ExitDocuments");
            if (!Directory.Exists(pdfFolder))
                Directory.CreateDirectory(pdfFolder);

            var pdfFileName = $"IT_Clearance_{empId}.pdf";
            var pdfFullPath = Path.Combine(pdfFolder, pdfFileName);
            System.IO.File.WriteAllBytes(pdfFullPath, pdfBytes);

            // 🔹 Update PDF path
            exitDetail.ITClearancePDFPath = pdfFullPath;
            _dbContext.SaveChanges();

            // 🔹 Send email
            using (var ms = new MemoryStream(pdfBytes))
            {
                var pdfAttachment = new Attachment(ms, $"IT_Clearance_{empId}.pdf", "application/pdf");

                var toEmail = ConfigurationManager.AppSettings["ITOnboardingToEmail"];
                var subject = $"IT Clearance Completed - {empId}";
                var acknowledgeText = itAcknowledge
                    ? $"Employee <b>{empOnboardDetails?.EmployeeName}</b> has acknowledged IT Clearance."
                    : $"Employee <b>{empOnboardDetails?.EmployeeName}</b> has NOT yet acknowledged IT Clearance.";

                var body = $@"
Dear Team,<br/><br/>
Please find attached the IT Clearance form for Employee ID: <b>{empId}</b>.<br/>
<b>Acknowledgement Status:</b> {acknowledgeText}<br/><br/>";

                var emailRequest = new EmailRequest
                {
                    ToEmail = toEmail,
                    Subject = subject,
                    Body = body,
                    InMemoryAttachments = new List<Attachment> { pdfAttachment }
                };

                EMailHelper.SendEmail(emailRequest);
            }

            return Json(new { success = true, message = "IT Clearance submitted, email sent, and PDF path saved successfully." });
        }


        public ActionResult EmpExitForms(string empId)
        {
            if (string.IsNullOrEmpty(empId))
                return HttpNotFound();

            var empInfo = _dbContext.emp_info.FirstOrDefault(e => e.EmployeeID == empId);
            if (empInfo == null)
                return HttpNotFound();
           
            var exitFeedback = _dbContext.EmployeeExitDetails
                .FirstOrDefault(e => e.EmployeeID == empId);

            var assets = _dbContext.Assets
                .Where(a => a.AllocatedEmployeeID == empId && a.AllocatedStatus == "Assigned")
                .ToList();

            var otherAssetsData = _dbContext.OtherAssets
                .Where(o => o.AllocatedEmployeeID == empId && o.AllocatedStatus == "Assigned")
                .ToList();

            var model = new EmpExitFormModel
            {
                EmployeeID = empInfo.EmployeeID,
                EmployeeName = empInfo.EmployeeName,
                Designation = empInfo.Designation,
                DOJ = empInfo.DOJ,
                DOR = exitFeedback?.DOR ?? DateTime.Now,
                Location = empInfo.Location,
                Address = empInfo.PresentAddress,
           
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

                IT_Acknowledge = exitFeedback?.IT_Acknowledge ?? false,
               
                EmpOtherAssets = otherAssetsData.Select(o => new OtherAsset
                {
                    AssetID = o.AssetID,
                    AssetType1 = o.AssetType1,
                    AssetSerialNo1 = o.AssetSerialNo1,
                    AssetType1Image = string.IsNullOrEmpty(o.AssetType1Image) ? "/Assets/01_Laptop.png" : o.AssetType1Image,
                    Model = o.Model,
                    AssignedBy = o.AssignedBy,
                    AssignedDate = o.AssignedDate
                }).ToList()
            };
                      
            model.EmployeeAssets = new List<EmployeeAssetModel>();
            foreach (var a in assets)
            {
                for (int i = 1; i <= 7; i++)
                {
                    var assetType = a.GetType().GetProperty($"AssetType{i}")?.GetValue(a)?.ToString();
                    var assetSerial = a.GetType().GetProperty($"AssetSerialNo{i}")?.GetValue(a)?.ToString();
                    var assetImage = a.GetType().GetProperty($"AssetType{i}Image")?.GetValue(a)?.ToString();

                    if (!string.IsNullOrEmpty(assetType))
                    {
                        model.EmployeeAssets.Add(new EmployeeAssetModel
                        {
                            AssetType = assetType,
                            AssetID = a.AssetID,
                            AssetSerialNo = assetSerial,
                            AssetImage = assetImage,
                            AllocatedBy = a.AssignedBy,
                            AssignedDate = a.AssignedDate
                        });
                    }
                }
            }

            model.empOnboardingDetails = _dbContext.ITOnboardings.FirstOrDefault(x => x.EmployeeCode == empId);
           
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
                    FileName = $"ExitFeedback_{feedback.EmployeeID}.pdf"
                };

                byte[] pdfBytes = pdfResult.BuildFile(ControllerContext);
                System.IO.File.WriteAllBytes(pdfFullPath, pdfBytes);
             
                feedback.ExitFeedbackPDFPath = pdfFullPath;
                _dbContext.SaveChanges();

                return Json(new { success = true, pdfPath = feedback.ExitFeedbackPDFPath });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpPost]
        public ActionResult ExportSelectedEmployees(string empIds)
        {
            if (string.IsNullOrEmpty(empIds))
                return new HttpStatusCodeResult(400, "No employees selected.");
         
            var selectedEmpIds = empIds.Split(',').ToList();
         
            var basicDetails = _dbContext.EmployeeExitITAdminDetails
                .Where(e => selectedEmpIds.Contains(e.EmployeeID))
                .ToList();
         
            var assetData = _dbContext.EmployeeAssetReturns
                .Where(a => selectedEmpIds.Contains(a.EmployeeID))
                .ToList();

            using (var package = new OfficeOpenXml.ExcelPackage())
            {               
                var basicSheet = package.Workbook.Worksheets.Add("Employee Details");
                basicSheet.Cells[1, 1].Value = "EmployeeID";
                basicSheet.Cells[1, 2].Value = "EmployeeName";
                basicSheet.Cells[1, 3].Value = "Designation";
                basicSheet.Cells[1, 4].Value = "Department";
                basicSheet.Cells[1, 5].Value = "EmpStatus";
                basicSheet.Cells[1, 6].Value = "DOJ";
                basicSheet.Cells[1, 7].Value = "DOE";
                basicSheet.Cells[1, 8].Value = "Location";
                basicSheet.Cells[1, 9].Value = "Address";

                int row = 2;
                foreach (var emp in basicDetails)
                {
                    basicSheet.Cells[row, 1].Value = emp.EmployeeID;
                    basicSheet.Cells[row, 2].Value = emp.EmployeeName;
                    basicSheet.Cells[row, 3].Value = emp.Designation;
                    basicSheet.Cells[row, 4].Value = emp.Department;
                    basicSheet.Cells[row, 5].Value = emp.EmpStatus;
                    basicSheet.Cells[row, 6].Value = emp.DOJ?.ToString("dd-MM-yyyy");
                    basicSheet.Cells[row, 7].Value = emp.DOE?.ToString("dd-MM-yyyy");
                    basicSheet.Cells[row, 8].Value = emp.Location;
                    basicSheet.Cells[row, 9].Value = emp.Address;
                    row++;
                }

                var assetSheet = package.Workbook.Worksheets.Add("Asset Details");
                assetSheet.Cells[1, 1].Value = "EmployeeID";
                assetSheet.Cells[1, 2].Value = "AssetID";
                assetSheet.Cells[1, 3].Value = "AssetType";
                assetSheet.Cells[1, 4].Value = "SerialNo";
                assetSheet.Cells[1, 5].Value = "ReturnedStatus";
                assetSheet.Cells[1, 6].Value = "Condition";
                assetSheet.Cells[1, 7].Value = "Remarks";

                int assetRow = 2;
                foreach (var asset in assetData)
                {
                    assetSheet.Cells[assetRow, 1].Value = asset.EmployeeID;
                    assetSheet.Cells[assetRow, 2].Value = asset.AssetID;
                    assetSheet.Cells[assetRow, 3].Value = asset.AssetType;
                    assetSheet.Cells[assetRow, 4].Value = asset.AssetSerialNo;
                    assetSheet.Cells[assetRow, 5].Value = asset.ReturnedStatus;
                    assetSheet.Cells[assetRow, 6].Value = asset.Condition;
                    assetSheet.Cells[assetRow, 7].Value = asset.Remarks;
                    assetRow++;
                }
                             
                var exitSheet = package.Workbook.Worksheets.Add("Exit Details");
                var headers = new string[]
                {
            "EmployeeID","EmailAccountDisabled","EmailAccountRemarks","IdentityAccessRemoved","IdentityAccessRemarks",
            "SystemNetworkAccessTerminated","SystemNetworkRemarks","VPNAccessRevoked","VPNRemarks","MFARemoved","MFARemarks",
            "CommunicationPlatform","CommunicationRemarks","ProjectManagementTool","ProjectToolRemarks","CloudAccessRevoked",
            "CloudRemarks","EmaiGroupsAccess","EmaiGroupsRemarks","DevelopmentToolAccess","DevelopmentToolRemarks",
            "AccesPermissionsOverallComments","BackupData","BackupDataRemarks","ClientDataSecured","ClientDataSecuredRemarks",
            "PersonalData","PersonalDataRemarks","DataWiping","DataWipingRemarks","AccessManagementRemoval","AccessManagementRemarks",
            "TransferCredentials","TransferCredentialRemarks","DataBackupTransferOverallComments","ItAdminAcknowledge",
            "OverallAssetsComments","SubmittedByName","SubmittedById","ReviewStatus","SubmissionDate"
                };
                for (int i = 0; i < headers.Length; i++)
                    exitSheet.Cells[1, i + 1].Value = headers[i];

                int exitRow = 2;
                foreach (var e in basicDetails)
                {
                    exitSheet.Cells[exitRow, 1].Value = e.EmployeeID;
                    exitSheet.Cells[exitRow, 2].Value = e.EmailAccountDisabled;
                    exitSheet.Cells[exitRow, 3].Value = e.EmailAccountRemarks;
                    exitSheet.Cells[exitRow, 4].Value = e.IdentityAccessRemoved;
                    exitSheet.Cells[exitRow, 5].Value = e.IdentityAccessRemarks;
                    exitSheet.Cells[exitRow, 6].Value = e.SystemNetworkAccessTerminated;
                    exitSheet.Cells[exitRow, 7].Value = e.SystemNetworkRemarks;
                    exitSheet.Cells[exitRow, 8].Value = e.VPNAccessRevoked;
                    exitSheet.Cells[exitRow, 9].Value = e.VPNRemarks;
                    exitSheet.Cells[exitRow, 10].Value = e.MFARemoved;
                    exitSheet.Cells[exitRow, 11].Value = e.MFARemarks;
                    exitSheet.Cells[exitRow, 12].Value = e.CommunicationPlatform;
                    exitSheet.Cells[exitRow, 13].Value = e.CommunicationRemarks;
                    exitSheet.Cells[exitRow, 14].Value = e.ProjectManagementTool;
                    exitSheet.Cells[exitRow, 15].Value = e.ProjectToolRemarks;
                    exitSheet.Cells[exitRow, 16].Value = e.CloudAccessRevoked;
                    exitSheet.Cells[exitRow, 17].Value = e.CloudRemarks;
                    exitSheet.Cells[exitRow, 18].Value = e.EmaiGroupsAccess;
                    exitSheet.Cells[exitRow, 19].Value = e.EmaiGroupsRemarks;
                    exitSheet.Cells[exitRow, 20].Value = e.DevelopmentToolAccess;
                    exitSheet.Cells[exitRow, 21].Value = e.DevelopmentToolRemarks;
                    exitSheet.Cells[exitRow, 22].Value = e.AccesPermissionsOverallComments;
                    exitSheet.Cells[exitRow, 23].Value = e.BackupData;
                    exitSheet.Cells[exitRow, 24].Value = e.BackupDataRemarks;
                    exitSheet.Cells[exitRow, 25].Value = e.ClientDataSecured;
                    exitSheet.Cells[exitRow, 26].Value = e.ClientDataSecuredRemarks;
                    exitSheet.Cells[exitRow, 27].Value = e.PersonalData;
                    exitSheet.Cells[exitRow, 28].Value = e.PersonalDataRemarks;
                    exitSheet.Cells[exitRow, 29].Value = e.DataWiping;
                    exitSheet.Cells[exitRow, 30].Value = e.DataWipingRemarks;
                    exitSheet.Cells[exitRow, 31].Value = e.AccessManagementRemoval;
                    exitSheet.Cells[exitRow, 32].Value = e.AccessManagementRemarks;
                    exitSheet.Cells[exitRow, 33].Value = e.TransferCredentials;
                    exitSheet.Cells[exitRow, 34].Value = e.TransferCredentialRemarks;
                    exitSheet.Cells[exitRow, 35].Value = e.DataBackupTransferOverallComments;
                    exitSheet.Cells[exitRow, 36].Value = e.ItAdminAcknowledge;
                    exitSheet.Cells[exitRow, 37].Value = e.OverallAssetsComments;
                    exitSheet.Cells[exitRow, 38].Value = e.SubmittedByName;
                    exitSheet.Cells[exitRow, 39].Value = e.SubmittedById;
                    exitSheet.Cells[exitRow, 40].Value = e.ReviewStatus;
                    exitSheet.Cells[exitRow, 41].Value = e.SubmissionDate?.ToString("dd-MM-yyyy");
                    exitRow++;
                }

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EmployeeExitDetails.xlsx");
            }
        }

        public ActionResult ExitView()
        {
              return View("~/Views/Exit/AdminExitView.cshtml");
        }


        public ActionResult Sample2()
        {
            return View("~/Views/Exit/ExitAgreementPDF.cshtml");
        }
    }
}