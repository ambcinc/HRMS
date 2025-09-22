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
        public DateTime? DoJ { get; set; }
        public string EmployeeType { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string Location { get; set; }
        public string AssetID { get; set; }
        public string ExitStatus { get; set; }
        public string SubmittedBy { get; set; }
        public string EmpImage { get; set; }
    }


}