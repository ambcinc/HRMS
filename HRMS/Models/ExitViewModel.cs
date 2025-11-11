using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class ExitViewModel
    {
    }

    public class EmployeeExitAdminDetailsViewModel
    {
        public string EmployeeID { get; set; }
        public string EmployeName { get; set; }
        public DateTime? DoE { get; set; }       
        public string EmployeeType { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string Location { get; set; }
        public string AssetID { get; set; }
        public string ExitStatus { get; set; }
        public string SubmittedBy { get; set; }
        public string EmpImage { get; set; }
    }

    public class EmpExitFormModel
    {
       
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Designation { get; set; }
        public DateTime? DOJ { get; set; }
        public DateTime? DOR { get; set; }
        public string Location { get; set; }
        public string Address { get; set; }
              
        public bool Reason_HigherStudies { get; set; }
        public bool Reason_HealthFactors { get; set; }
        public bool Reason_BetterOpportunity { get; set; }
        public bool Reason_Relocation { get; set; }
        public bool Reason_PersonalReasons { get; set; }
        public bool Reason_JobDifferent { get; set; }
        public bool Reason_OverseasOpportunity { get; set; }
        public bool Reason_Others { get; set; }
        public string Reason_OthersText { get; set; }
               
        public int? Rating_WorkEnvironment { get; set; }
        public int? Rating_CompanyCulture { get; set; }
        public int? Rating_RoleResponsibilities { get; set; }
        public int? Rating_CareerGrowth { get; set; }
        public int? Rating_WorkLifeBalance { get; set; }
        public int? Rating_Recognition { get; set; }
                
        public string ResourcesProvided { get; set; }
        public string ResourcesProvided_Comments { get; set; }

        public string TeamSupport { get; set; }
        public string TeamSupport_Comments { get; set; }

        public string SkillsUtilized { get; set; }
        public string SkillsUtilized_Comments { get; set; }

        public string CompensationSatisfaction { get; set; }
        public string CompensationSatisfaction_Comments { get; set; }

        public string WorkAcknowledged { get; set; }
        public string WorkAcknowledged_Comments { get; set; }

        public string RejoinFuture { get; set; }
        public string RejoinFuture_Comments { get; set; }

        public string RecommendCompany { get; set; }
        public string RecommendCompany_Comments { get; set; }

        public bool IT_Acknowledge { get; set; }

        public List<EmployeeAssetModel> EmployeeAssets { get; set; } = new List<EmployeeAssetModel>();

        public List<OtherAsset> EmpOtherAssets { get; set; } = new List<OtherAsset>();

        public ITOnboarding empOnboardingDetails = new ITOnboarding();
        public bool? AgreementSigned { get; set; }
        public string AgreementSignatureImagePath { get; set; }
        public DateTime? AgreementSignedDate { get; set; }
        public string AgreementDocumentPath { get; set; }
    }

   
    public class EmployeeAssetModel
    {
        public string AssetID { get; set; }
        public string AssetType { get; set; }
        public string AssetSerialNo { get; set; }
        public string AssetImage { get; set; }
        public string AllocatedBy { get; set; }
        public DateTime? AssignedDate { get; set; }
        public string Remarks { get; set; }
    }


    public class EmployeeExitReviewViewModel
    {        
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }

        public string EmployeeImage { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }

        public string ReportingManager { get; set; }
        public string Location { get; set; }
        public DateTime? DOJ { get; set; }
        public DateTime? DOR { get; set; }
        public string EmpStatus { get; set; }

        public List<emp_info> ITDeptEmployees { get; set; } = new List<emp_info>();
        public List<AssetViewModel> MainAssets { get; set; } = new List<AssetViewModel>();
        public List<AssetViewModel> OtherAssets { get; set; } = new List<AssetViewModel>();
       
        public EmployeeExitITAdminDetail ExitDetails { get; set; }
    }

    public class AssetViewModel {
        public int SNo { get; set; } 
        public string AssetID { get; set; } 
        public string AssetType { get; set; }

        public string AllocatedEmployeeName { get; set; }

        public string AllocatedEmployeeID { get; set; }
        public string Model { get; set; }
        public string AssetSerialNo { get; set; } 
        public string AssetImage { get; set; } 
        public string AllocatedStatus { get; set; } 
        public string ConditionStatus { get; set; } 
        public DateTime? AssignedDate { get; set; }
        public string Remarks { get; set; }
        public string AssignedBy { get; set; }
        public string AssignedByEmpID { get; set; }      
        public string DamageCost { get; set; }
        public string DamageComments { get; set; }
        public string DamageImagePath { get; set; }
    }

    public class AssetExitPayload
    {
        public List<AssetReturnViewModel> assets { get; set; }
        public EmployeeExitITAdminDetail exitDetails { get; set; }
    }

    // --- Asset ViewModel for AJAX ---
    public class AssetReturnViewModel
    {
        public string EmployeeID { get; set; }
        public string AssetID { get; set; }
        public string AssetType { get; set; }
        public string AssetSerialNo { get; set; }
        public string ReturnedStatus { get; set; }
        public string Condition { get; set; }
        public string Remarks { get; set; }

        [JsonIgnore]  
        public HttpPostedFileBase DamageFile { get; set; }

        public string DamageFilePath { get; set; }        
        public string DamageCost { get; set; }
        public string DamageComments { get; set; }
    }
}