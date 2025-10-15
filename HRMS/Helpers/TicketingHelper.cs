using HRMS.Models.Employee;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace HRMS.Helpers
{
    public static class TicketingHelper
    {
        public static string GetPriorityColor(string priority)
        {
            switch (priority.ToLower())
            {
                case "high":
                    return "res-emp-ticketlisting-color-red";
                case "mid":
                    return "res-emp-ticketlisting-color-orange";
                case "medium":
                    return "res-emp-ticketlisting-color-orange";
                case "low":
                    return "res-emp-ticketlisting-color-green";
                default:
                    return ""; // Default or unknown priority
            }
        }


        public static string GetItPriorityColor(string priority)
        {
            switch (priority.ToLower())
            {
                case "high":
                    return "res-admin-itticketlisting-color-high";
                case "mid":
                    return "res-admin-itticketlisting-color-medium";
                case "medium":
                    return "res-admin-itticketlisting-color-medium";
                case "low":
                    return "res-admin-itticketlisting-color-low";
                default:
                    return "";
            }
        }
        public static string GetTicketStatusEmpClass(string status)
        {
            switch (status.ToLower())
            {
                case "open":
                    return "status-pending";
                case "closed":
                    return "status-resolved";
                case "resolved":
                    return "status-resolved";
                case "re-open":
                    return "status-pending";
                case "cancelled":
                    return "status-pending";
                case "in process":
                    return "status-inprocess";
                case "on hold":
                    return "status-onhold";
                default:
                    return "";
            }
        }

        public static string GetTicketStatusDashClass(string status)
        {
            switch (status.ToLower())
            {
                case "open":
                    return "status-pending";
                case "closed":
                    return "status-closed";
                case "resolved":
                    return "status-closed";
                case "re-open":
                    return "status-pending";
                case "cancelled":
                    return "status-pending";
                case "in process":
                    return "status-inprocess";
                case "on hold":
                    return "status-onhold";
                default:
                    return "";
            }
        }

        public static string GetTicketStatusCssClass(string status)
        {
            switch (status.ToLower())
            {
                case "open":
                    return "ithrticket-status-open";
                case "closed":
                    return "ithrticket-status-closed";
                case "resolved":
                    return "ticket-status-pending";
                case "re-open":
                    return "ticket-status-re-open";
                case "cancelled":
                    return "ticket-status-cancelled";
                case "in process":
                    return "ticket-status-inprocess";
                case "on hold":
                    return "ticket-status-onhold";
                default:
                    return "";
            }
        }

        public static string GetTicketPriorityDashCssClass(string status)
        {
            switch (status.ToLower())
            {
                case "low":
                    return "badge-low";
                case "mid":
                    return "badge-mid";
                case "medium":
                    return "badge-mid";
                case "high":
                    return "badge-danger";
                default:
                    return "";
            }
        }

        public static string GetMyticketDashPriorityColor(string priority)
        {
            switch (priority.ToLower())
            {
                case "high":
                    return "dash-ticket-priority-high";
                case "mid":
                    return "dash-ticket-priority-mid";
                case "medium":
                    return "dash-ticket-priority-mid";
                case "low":
                    return "dash-ticket-priority-low";
                default:
                    return ""; // Default or unknown priority
            }
        }


        public static void SendTicketConfirmationEmail(IT_Ticket ticket)
        {
            var siteURL = ConfigurationManager.AppSettings["siteURL"];
            var logoURL = siteURL + "/Assets/AMBC_Logo.png";

            string body = $@"
             <html>
    <body style='margin:0; padding:20px; font-family: Arial, sans-serif; background-color:#f4f4f4;'>
        <div style='background-color:#ffffff; padding:20px; border:1px solid #dddddd;'>
            <table width='100%' cellpadding='0' cellspacing='0' style='margin-bottom:20px;'>
                <tr>
                    <td style='vertical-align:top;'>
                        <h2 style='margin:0; padding:0; font-size:18px; color:#333;'>Hi Team,</h2>
                        <p style='margin:5px 0;'>Employee <strong>{ticket.EmployeeName}</strong> with ID <strong>{ticket.EmployeeID}</strong> has raised a ticket no #<strong>{ticket.TicketNo}</strong>.</p>
                        <p style='margin:5px 0;'><strong>Category:</strong> {ticket.Category}</p>
                        <p style='margin:5px 0;'><strong>Subject:</strong> {ticket.Subject}</p>
                        <p style='margin:5px 0;'><strong>Status:</strong> {ticket.Status}</p>
                        <p style='margin:5px 0;'><strong>Date:</strong> {System.DateTime.Now:dd/MM/yyyy hh:mm tt}</p>
                    </td>
                    <td style='text-align:right;'>
                        <img src='{logoURL}' alt='Company Logo' width='70' style='display:block;'>
                    </td>
                </tr>
            </table>

            <table cellpadding='0' cellspacing='0' border='1' width='100%' 
                   style='border-collapse:collapse; border:1px solid #dddddd;'>
                <tr>
                    <th style='background-color:#f2f2f2; padding:8px; text-align:left; border:1px solid #dddddd;'>Field</th>
                    <th style='background-color:#f2f2f2; padding:8px; text-align:left; border:1px solid #dddddd;'>Details</th>
                </tr>
                <tr>
                    <td style='padding:8px; border:1px solid #dddddd;'>Ticket Type</td>
                    <td style='padding:8px; border:1px solid #dddddd;'>{ticket.TicketType}</td>
                </tr>
                <tr>
                    <td style='padding:8px; border:1px solid #dddddd;'>Category</td>
                    <td style='padding:8px; border:1px solid #dddddd;'>{ticket.Category}</td>
                </tr>
                <tr>
                    <td style='padding:8px; border:1px solid #dddddd;'>Subject</td>
                    <td style='padding:8px; border:1px solid #dddddd;'>{ticket.Subject}</td>
                </tr>
                <tr>
                    <td style='padding:8px; border:1px solid #dddddd;'>Description</td>
                    <td style='padding:8px; border:1px solid #dddddd;'>{ticket.Description}</td>
                </tr>
                <tr>
                    <td style='padding:8px; border:1px solid #dddddd;'>Priority</td>
                    <td style='padding:8px; border:1px solid #dddddd;'>{ticket.Priority}</td>
                </tr>
                <tr>
                    <td style='padding:8px; border:1px solid #dddddd;'>Location</td>
                    <td style='padding:8px; border:1px solid #dddddd;'>{ticket.Location}</td>
                </tr>
            </table>

            <div style='margin-top:20px; text-align:center; font-size:12px; color:#888888;'>
                <p style='margin:5px 0;'>This is an automated email, please do not reply.</p>
                <p style='margin:5px 0;'>Automated mail from <a href='{siteURL}' style='color:#0066cc; text-decoration:none;'>{siteURL}</a></p>
            </div>
        </div>
    </body>
    </html>";

            // Determine the recipient email based on ticket type
            string recipientEmail;
            if (ticket.TicketType.Equals("IT", StringComparison.OrdinalIgnoreCase))
            {
                recipientEmail = ConfigurationManager.AppSettings["ITSupportGroupEmail"];
            }
            else
            {
                recipientEmail = ConfigurationManager.AppSettings["HRSupportGroupEmail"];
            }

            // Create the email request with the determined recipient email
            var emailRequest = new EmailRequest()
            {
                Body = body,
                ToEmail = recipientEmail,
                Subject = "Ticket Notification: #" + ticket.TicketNo + " - " + ticket.Status,
                CCEmail = ticket.OfficialEmailID
            };

            EMailHelper.SendEmail(emailRequest);
        }
    }

}