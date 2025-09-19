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
            return View("~/Views/Exit/ItAdminExitList.cshtml");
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
        public JsonResult SaveFeedback(EmployeeExitModel model)
        {
            try
            {
                using (var db = new HRMS_EntityFramework())
                {
                    // Fetch existing record by EmployeeID
                    var entity = db.EmployeeExitDetails.FirstOrDefault(e => e.EmployeeID == model.EmployeeID);

                    if (entity == null)
                    {
                        // Create new record if not exists
                        entity = new EmployeeExitDetail
                        {
                            EmployeeID = model.EmployeeID,
                            CreatedDate = DateTime.Now
                        };
                        db.EmployeeExitDetails.Add(entity); // Add only once
                    }

                    // Update all fields
                    entity.EmployeeName = model.EmployeeName;
                    entity.Designation = model.Designation;
                    entity.DOJ = model.DOJ;
                    entity.DOR = model.DOR;
                    entity.Location = model.Location;
                    entity.Address = model.Address;

                    entity.Reason_HigherStudies = model.Reason_HigherStudies;
                    entity.Reason_HealthFactors = model.Reason_HealthFactors;
                    entity.Reason_BetterOpportunity = model.Reason_BetterOpportunity;
                    entity.Reason_Relocation = model.Reason_Relocation;
                    entity.Reason_PersonalReasons = model.Reason_PersonalReasons;
                    entity.Reason_JobDifferent = model.Reason_JobDifferent;
                    entity.Reason_OverseasOpportunity = model.Reason_OverseasOpportunity;
                    entity.Reason_Others = model.Reason_Others;
                    entity.Reason_OthersText = model.Reason_OthersText;

                    entity.Rating_WorkEnvironment = model.Rating_WorkEnvironment;
                    entity.Rating_CompanyCulture = model.Rating_CompanyCulture;
                    entity.Rating_RoleResponsibilities = model.Rating_RoleResponsibilities;
                    entity.Rating_CareerGrowth = model.Rating_CareerGrowth;
                    entity.Rating_WorkLifeBalance = model.Rating_WorkLifeBalance;
                    entity.Rating_Recognition = model.Rating_Recognition;

                    entity.ResourcesProvided = model.JobEffective;
                    entity.ResourcesProvided_Comments = model.JobEffectiveComment;

                    entity.TeamSupport = model.TeamSupport;
                    entity.TeamSupport_Comments = model.TeamSupportComment;

                    entity.SkillsUtilized = model.SkillsUtilized;
                    entity.SkillsUtilized_Comments = model.SkillsUtilizedComment;

                    entity.CompensationSatisfaction = model.CompBenefits;
                    entity.CompensationSatisfaction_Comments = model.CompBenefitsComment;

                    entity.WorkAcknowledged = model.Acknowledged;
                    entity.WorkAcknowledged_Comments = model.AcknowledgedComment;

                    entity.RejoinFuture = model.FutureReturn;
                    entity.RejoinFuture_Comments = model.FutureReturnComment;

                    entity.RecommendCompany = model.RecommendCompany;
                    entity.RecommendCompany_Comments = model.RecommendCompanyComment;

                    entity.ExitStatus = "Submitted";
                    entity.UpdatedDate = DateTime.Now;
                    entity.UpdatedByName = User.Identity.Name; // or from session

                    db.SaveChanges();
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