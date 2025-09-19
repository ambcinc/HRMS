using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
       public class EmployeeExitModel
    {
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Designation { get; set; }
        public DateTime DOJ { get; set; }
        public DateTime? DOR { get; set; }
        public string Location { get; set; }
        public string Address { get; set; }

        // Reasons
        public bool Reason_HigherStudies { get; set; }
        public bool Reason_HealthFactors { get; set; }
        public bool Reason_BetterOpportunity { get; set; }
        public bool Reason_Relocation { get; set; }
        public bool Reason_PersonalReasons { get; set; }
        public bool Reason_JobDifferent { get; set; }
        public bool Reason_OverseasOpportunity { get; set; }
        public bool Reason_Others { get; set; }
        public string Reason_OthersText { get; set; }

        // Ratings
        public int? Rating_WorkEnvironment { get; set; }
        public int? Rating_CompanyCulture { get; set; }
        public int? Rating_RoleResponsibilities { get; set; }
        public int? Rating_CareerGrowth { get; set; }
        public int? Rating_WorkLifeBalance { get; set; }
        public int? Rating_Recognition { get; set; }

        // Yes/No groups
        public string JobEffective { get; set; }
        public string JobEffectiveComment { get; set; }

        public string TeamSupport { get; set; }
        public string TeamSupportComment { get; set; }

        public string SkillsUtilized { get; set; }
        public string SkillsUtilizedComment { get; set; }

        public string CompBenefits { get; set; }
        public string CompBenefitsComment { get; set; }

        public string Acknowledged { get; set; }
        public string AcknowledgedComment { get; set; }

        public string FutureReturn { get; set; }
        public string FutureReturnComment { get; set; }

        public string RecommendCompany { get; set; }
        public string RecommendCompanyComment { get; set; }
    }

}