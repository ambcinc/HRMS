using HRMS.Models.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models.Admin
{
    public class AdminDashView : SiteContextModel
    {
        public List<EmployeeEvent.AnniversaryModel> AnniversaryModel { get; set; } = new List<EmployeeEvent.AnniversaryModel>();
        public List<EmployeeEvent.BirthdayModel> BirthModel { get; set; } = new List<EmployeeEvent.BirthdayModel>();
        public List<EmployeeEvent.UpcomingHoliday> UpcomingHolidays { get; set; } = new List<EmployeeEvent.UpcomingHoliday>();
        public AdminLeaveManagementModel LeavesInfo { get; set; } = new AdminLeaveManagementModel();
        public List<emp_info> Employees { get; set; } = new List<emp_info>();

        public Dictionary<int, int> CompoffApplied = new Dictionary<int, int>();

        public List<LeaveInfo> AllEMployeeLeaves = new List<LeaveInfo>();

        public List<con_leaveupdate> AllEMployeeLeavesToday = new List<con_leaveupdate>();

        public List<IT_Ticket> AllHRTickets = new List<IT_Ticket>();
        public HandBook Handbook { get; set; } = new HandBook();
    }  

    public class AdminEmployeeModel
    {

        public emp_info employeeData { get; set; } = new emp_info();
        public Asset empAsset { get; set; } = new Asset(); 
        public List<IT_Maintenance> empMaintanance { get; set; } = new List<IT_Maintenance>();               
        public List<EmployeeBasedClient> Empbasedclients { get; set; } = new List<EmployeeBasedClient>();
    }
}