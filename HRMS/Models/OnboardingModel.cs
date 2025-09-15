using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class OnboardingModel
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? DOJ { get; set; }
        public string EmploymentType { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }

        public string Empimagepath { get; set; }

        public string CapitalAsset { get; set; }
        public string OtherAsset { get; set; }

        public bool? OutlookAccess { get; set; }
        public bool? TeamsAccess { get; set; }
        public bool? OneDriveAccess { get; set; }
        public bool? SharePointAccess { get; set; }

        public bool? EmailGroupAdd { get; set; }
        public string EmailGroupComments { get; set; }

        public bool? ClientEmailVPNAccess { get; set; }
        public string ClientEmailComments { get; set; }

        public string IDCardDoorAccess { get; set; }
        public string TUPComputerPolicy { get; set; }

        public bool? PhysicalAssetSecurity { get; set; }
        public string PhysicalAssetSecurityComments { get; set; }

        public bool? EmailCommunicationSecurity { get; set; }
        public string EmailCommunicationSecurityComments { get; set; }

        public bool? InstalledApplications { get; set; }
        public string InstalledApplicationsComments { get; set; }

        public string Status { get; set; }
        public string SubmittedBy { get; set; }
        public DateTime? SubmittedDate { get; set; }

        public string SubmittedByName { get; set; }
        public List<Asset> allAssets { get; set; } = new List<Asset>();
        public List<OtherAsset> allOtherAssets { get; set; } = new List<OtherAsset>();

        public List<emp_info> ITEmployees { get; set; } = new List<emp_info>();        
    }

    public class OnboardingListModel{

        public List<Onboarding> OnboardingEmployees { get; set; } = new List<Onboarding>();
    }
}