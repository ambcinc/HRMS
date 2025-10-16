using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class TicketingModel : SiteContextModel
    {
        public List<IT_Ticket> empTickets { get; set; } = new List<IT_Ticket>();
        public List<emp_info> itEmployees { get; set; } = new List<emp_info>();
        public IT_Ticket ticketinfo { get; set; } = new IT_Ticket();
        public bool IsEditRecord { get; set; } = false;

        // New property for resolved images
        public List<string> TicketImages { get; set; } = new List<string>();

        public int HardwareCount { get; set; }
        public int SoftwareCount { get; set; }
        public int AccessCount { get; set; }
        public int NetworkCount { get; set; }
        public int OthersCount { get; set; }
    }


    public class RaiseTicketingModel : SiteContextModel
    {
        public List<emp_info> Employees { get; set; } = new List<emp_info>();     

       public IT_Ticket ticket { get; set; }
    }
}