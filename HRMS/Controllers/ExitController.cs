using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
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
            var model = _dbContext.EmployeeExitAdminDetails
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
                    SubmittedBy = e.SubmittedBy,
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


        public ActionResult ReviewExit()
        {
            return View("~/Views/Exit/ReviewExitView.cshtml");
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