using HRMS.Helpers;
using HRMS.Models.Employee;
using Quartz;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace HRMS
{
    public class ExitReminderJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            using (var _dbContext = new HRMS_EntityFramework())
            {
                var holidays = _dbContext.tblambcholidays
                    .Where(h => h.holiday_date.HasValue)
                    .Select(h => h.holiday_date.Value)
                    .ToList();

                DateTime today = DateTime.Today;
                
                var employeesToNotify = _dbContext.emp_info
                    .Where(e => e.DateofExit != null && (e.ExitReminderSent == null || e.ExitReminderSent == false))
                    .AsEnumerable()
                    .Where(e => GetReminderDate(e.DateofExit.Value, holidays) == today)
                    .ToList();

                foreach (var emp in employeesToNotify)
                {
                    var ccEmails = string.Join(",",
                        ConfigurationManager.AppSettings["ITOnboardingToEmail"],
                        ConfigurationManager.AppSettings["HRExitCCEmail"]);

                    var emailBody = $@"
                Dear {emp.EmployeeName},<br/>
                This is a reminder that your exit formalities are scheduled on {emp.DateofExit:dd-MMM-yyyy}.<br/>
                Please complete all formalities accordingly.
            ";

                    var emailRequest = new EmailRequest
                    {
                        ToEmail = emp.OfficalEmailid,
                        CCEmail = ccEmails,
                        Subject = $"Exit Formalities Reminder - {emp.EmployeeName}",
                        Body = emailBody
                    };

                    EMailHelper.SendEmail(emailRequest);
                   
                    emp.ExitReminderSent = true;
                }

                if (employeesToNotify.Any())
                {
                    _dbContext.SaveChanges();
                }
            }

            await Task.CompletedTask;
        }

        private DateTime GetReminderDate(DateTime exitDate, List<DateTime> holidays)
        {
            DateTime reminderDate = exitDate;
            int workingDaysCounted = 0;

            while (workingDaysCounted < 2)
            {
                reminderDate = reminderDate.AddDays(-1);
                if (reminderDate.DayOfWeek != DayOfWeek.Saturday &&
                    reminderDate.DayOfWeek != DayOfWeek.Sunday &&
                    !holidays.Contains(reminderDate.Date))
                {
                    workingDaysCounted++;
                }
            }

            return reminderDate;
        }
    }
}