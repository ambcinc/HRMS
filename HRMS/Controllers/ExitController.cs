using HRMS.Models;
using System;
using System.Collections.Generic;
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
            var emp = _dbContext.EmployeeExitDetails.FirstOrDefault(e => e.EmployeeID == empId);

            if (emp == null)
                return HttpNotFound();

            var model = new EmployeeExitDetail
            {
                EmployeeID = emp.EmployeeID,
                EmployeeName = emp.EmployeeName,
                Designation = emp.Designation,
                DOJ = emp.DOJ,
                DOR = emp.DOR,
                Location = emp.Location,
                Address = emp.Address  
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

                // Fetch employee info from emp_info table (adjust table/context name)
                var empInfo = _dbContext.emp_info.FirstOrDefault(e => e.EmployeeID == formData.EmployeeID);
                if (empInfo == null)
                    return Json(new { success = false, message = "Employee not found." });

                // Check if feedback already exists for this employee
                var existingFeedback = _dbContext.EmployeeExitDetails
                    .FirstOrDefault(e => e.EmployeeID == formData.EmployeeID);

                if (existingFeedback != null)
                {
                    // Update existing record
                    existingFeedback.Reason_HigherStudies = formData.Reason_HigherStudies;
                    existingFeedback.Reason_HealthFactors = formData.Reason_HealthFactors;
                    existingFeedback.Reason_BetterOpportunity = formData.Reason_BetterOpportunity;
                    existingFeedback.Reason_Relocation = formData.Reason_Relocation;
                    existingFeedback.Reason_PersonalReasons = formData.Reason_PersonalReasons;
                    existingFeedback.Reason_JobDifferent = formData.Reason_JobDifferent;
                    existingFeedback.Reason_OverseasOpportunity = formData.Reason_OverseasOpportunity;
                    existingFeedback.Reason_Others = formData.Reason_Others;
                    existingFeedback.Reason_OthersText = formData.Reason_OthersText;

                    existingFeedback.Rating_WorkEnvironment = formData.Rating_WorkEnvironment;
                    existingFeedback.Rating_CompanyCulture = formData.Rating_CompanyCulture;
                    existingFeedback.Rating_RoleResponsibilities = formData.Rating_RoleResponsibilities;
                    existingFeedback.Rating_CareerGrowth = formData.Rating_CareerGrowth;
                    existingFeedback.Rating_WorkLifeBalance = formData.Rating_WorkLifeBalance;
                    existingFeedback.Rating_Recognition = formData.Rating_Recognition;

                    existingFeedback.ResourcesProvided = formData.ResourcesProvided;
                    existingFeedback.ResourcesProvided_Comments = formData.ResourcesProvided_Comments;

                    existingFeedback.TeamSupport = formData.TeamSupport;
                    existingFeedback.TeamSupport_Comments = formData.TeamSupport_Comments;

                    existingFeedback.SkillsUtilized = formData.SkillsUtilized;
                    existingFeedback.SkillsUtilized_Comments = formData.SkillsUtilized_Comments;

                    existingFeedback.CompensationSatisfaction = formData.CompensationSatisfaction;
                    existingFeedback.CompensationSatisfaction_Comments = formData.CompensationSatisfaction_Comments;

                    existingFeedback.WorkAcknowledged = formData.WorkAcknowledged;
                    existingFeedback.WorkAcknowledged_Comments = formData.WorkAcknowledged_Comments;

                    existingFeedback.RejoinFuture = formData.RejoinFuture;
                    existingFeedback.RejoinFuture_Comments = formData.RejoinFuture_Comments;

                    existingFeedback.RecommendCompany = formData.RecommendCompany;
                    existingFeedback.RecommendCompany_Comments = formData.RecommendCompany_Comments;

                    existingFeedback.UpdatedDate = DateTime.Now;
                    existingFeedback.UpdatedByName = empInfo.EmployeeName;

                    _dbContext.SaveChanges();
                }
                else
                {
                    // Create new record
                    var feedback = new EmployeeExitDetail
                    {
                        EmployeeID = formData.EmployeeID,
                        EmployeeName = empInfo.EmployeeName,
                        Designation = empInfo.Designation,
                        DOJ = empInfo.DOJ,
                        DOR = DateTime.Now,
                        Location = empInfo.Location,
                        Address = empInfo.PresentAddress,

                        Reason_HigherStudies = formData.Reason_HigherStudies,
                        Reason_HealthFactors = formData.Reason_HealthFactors,
                        Reason_BetterOpportunity = formData.Reason_BetterOpportunity,
                        Reason_Relocation = formData.Reason_Relocation,
                        Reason_PersonalReasons = formData.Reason_PersonalReasons,
                        Reason_JobDifferent = formData.Reason_JobDifferent,
                        Reason_OverseasOpportunity = formData.Reason_OverseasOpportunity,
                        Reason_Others = formData.Reason_Others,
                        Reason_OthersText = formData.Reason_OthersText,

                        Rating_WorkEnvironment = formData.Rating_WorkEnvironment,
                        Rating_CompanyCulture = formData.Rating_CompanyCulture,
                        Rating_RoleResponsibilities = formData.Rating_RoleResponsibilities,
                        Rating_CareerGrowth = formData.Rating_CareerGrowth,
                        Rating_WorkLifeBalance = formData.Rating_WorkLifeBalance,
                        Rating_Recognition = formData.Rating_Recognition,

                        ResourcesProvided = formData.ResourcesProvided,
                        ResourcesProvided_Comments = formData.ResourcesProvided_Comments,

                        TeamSupport = formData.TeamSupport,
                        TeamSupport_Comments = formData.TeamSupport_Comments,

                        SkillsUtilized = formData.SkillsUtilized,
                        SkillsUtilized_Comments = formData.SkillsUtilized_Comments,

                        CompensationSatisfaction = formData.CompensationSatisfaction,
                        CompensationSatisfaction_Comments = formData.CompensationSatisfaction_Comments,

                        WorkAcknowledged = formData.WorkAcknowledged,
                        WorkAcknowledged_Comments = formData.WorkAcknowledged_Comments,

                        RejoinFuture = formData.RejoinFuture,
                        RejoinFuture_Comments = formData.RejoinFuture_Comments,

                        RecommendCompany = formData.RecommendCompany,
                        RecommendCompany_Comments = formData.RecommendCompany_Comments,
                        CreatedDate = DateTime.Now
                    };

                    _dbContext.EmployeeExitDetails.Add(feedback);
                    _dbContext.SaveChanges();
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



    }
}