using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class OnboardingModel
    {
        public int OnboardingID { get; set; }     
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }

        public string EmployeeEmialId { get; set; }
        public DateTime? DOJ { get; set; }
        public string EmpImagePath { get; set; }
        public string ReportingManager { get; set; }
        public string EmploymentType { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
      
        public string CapitalAsset { get; set; }
        public string OtherAsset { get; set; }

        public bool? EmailAccountAccess { get; set; }
        public bool? IdentityDoorAccess { get; set; }
        public bool? SysNetworkAccess { get; set; }
        public bool? VPNAccess { get; set; }
        public bool? MFA2FAAccess { get; set; }        
        public bool? TeamsAccess { get; set; }
        public bool? OutlookAccess { get; set; }
        public bool? OneDriveAccess { get; set; }
        public bool? SharePointAccess { get; set; }
        public string CommunicationRemarks { get; set; }        
        public bool? Jira { get; set; }
        public bool? Asana { get; set; }
        public bool? Trello { get; set; }
        public bool? ProjectManageNA { get; set; }
        public string ProjectManageRemarks { get; set; }       
        public bool? AWS { get; set; }
        public bool? Azure { get; set; }
        public bool? CloudFlare { get; set; }
        public bool? CloudNotApplicable { get; set; }
        public string CloudAccessRemarks { get; set; }       
        public string EmailGroupNames { get; set; }
        public string DesignToolNames { get; set; }
        public string DevelopmentToolNames { get; set; }
        
        public bool? TupPolicyDocument { get; set; }
        public bool? InformationSecurityAwareness { get; set; }

       
        public string OnboardingStatus { get; set; }

       
        public string SubmittedByID { get; set; }
        public string SubmittedByName { get; set; }
        public DateTime? SubmittedDate { get; set; }

        public bool IsEditMode { get; set; }


        public List<Asset> AllAssets { get; set; } = new List<Asset>();
        public List<OtherAsset> AllOtherAssets { get; set; } = new List<OtherAsset>();

        public List<EmployeeAsset> AllEmpAssets { get; set; } = new List<EmployeeAsset>();        
        public List<emp_info> ITEmployees { get; set; } = new List<emp_info>();
    }

    public class EmployeeAsset
    {
        public string AssetType { get; set; }

        public string AssetID { get; set; }
        public string AssetSerialNo { get; set; }
        public string AssetImage { get; set; }
        public string Model { get; set; }
        public string AssignedBy { get; set; }
        public DateTime? AssignedDate { get; set; }
    }


    public class OnboardingListModel{
        public List<ITOnboarding> OnboardingEmployees { get; set; } = new List<ITOnboarding>();
    }
}