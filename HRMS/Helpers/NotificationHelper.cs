using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Helpers
{
    public class NotificationHelper
    {
        public static string GetNotificationTitle(Notification notification)
        {
            if (notification == null) return "Notification";
            string title = string.Empty;
            var cuserContext = SiteContext.GetCurrentUserContext();
            var caseType = "";

            if (notification.NotificationType == "Ticket" || notification.NotificationType == "IT Ticket" || notification.NotificationType == "HR Ticket")
            {
                caseType = "Ticket";
            }           

            if (cuserContext.IsAdmin || cuserContext.IsSuperAdmin || cuserContext.IsITAdmin)
            {
                switch (notification.NotificationType)
                {
                    case "Leave":
                        switch (notification.Status)
                        {
                            case "Approved":
                                title = $"{notification.NotificationFromName} leave request was Approved.";
                                break;
                            case "Rejected":
                                title = $"{notification.NotificationFromName} leave request was Rejected.";
                                break;
                            case "Submitted":
                                title = $"{notification.NotificationFromName} has submitted a leave request for approval.";
                                break;
                            case "Updated":
                                title = $"{notification.NotificationFromName} leave request has been Updated.";
                                break;
                            case "Cancelled":
                                title = $"{notification.NotificationFromName} leave request has been Cancelled";
                                break;
                            default:
                                title = $"Leave request status changed by {notification.NotificationFromName}.";
                                break;
                        }
                        break;

                    case "Timesheet":
                        switch (notification.Status)
                        {
                            case "Submitted":
                                title = $"{notification.NotificationFromName} has submitted the Timesheet.";
                                break;

                            default:
                                title = $"{notification.NotificationFromName} has submitted the Timesheet.";
                                break;
                        }
                        break;

                    case "Maintanance":
                        switch (notification.Status)
                        {
                            case "Pending":
                                title = $"{notification.NotificationToName} Maintanace Scheduled Successfully";
                                break;

                            case "Completed":
                                title = $"{notification.NotificationFromName} has completed the Maintanance for {notification.NotificationToName}.";
                                break;
                            
                            default:                                
                            title = $"{notification.NotificationToName} Maintance Acknowledged.";
                                break;
                        }
                        break;

                    case "Asset":
                        switch (notification.Status)
                        {
                            case "Assigned":
                                title = $"{notification.ReferenceNumber} Asset has been assigned to {notification.NotificationToName}";
                                break;

                            case "Unassigned":
                                title = $"{notification.ReferenceNumber} Status changed to Unassigned.";
                                break;

                            default:
                                title = $"{notification.ReferenceNumber} Asset moved to Scrap.";
                                break;
                        }
                        break;

                    default:
                        if (caseType == "Ticket")
                        {
                            switch (notification.Status)
                            {

                                case "InProcess":
                                case "In Process": 
                                    title = $" Ticket #{notification.ReferenceNumber} has been assigned to you.";
                                    break;

                                case "OnHold":
                                case "On Hold":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} has been put On Hold.";
                                    break;

                                case "Resolved":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} has been Resolved.";
                                    break;
                                case "Re-Open":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} has been Re-opened.";
                                    break;
                                case "Closed":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} has been Closed.";
                                    break;
                                case "Acknowledged":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} has been Acknowledged.";
                                    break;
                                case "Submitted":
                                    title = $"{notification.NotificationFromName} has raised the Ticket #{notification.ReferenceNumber}.";
                                    break;
                                case "Cancelled":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} was Cancelled.";
                                    break;
                                default:
                                    title = $"{notification.NotificationFromName} New ticket update for #{notification.ReferenceNumber}.";
                                    break;
                            }
                        }
                        else
                        {
                            title = "Notification";
                        }

                        break;
                }
            }
            else
            {
                switch (notification.NotificationType)
                {
                    case "Leave":
                        switch (notification.Status)
                        {
                            case "Approved":
                                title = $"Your leave request was approved by {notification.NotificationFromName}.";
                                break;
                            case "Rejected":
                                title = $"Your leave request was rejected by {notification.NotificationFromName}.";
                                break;
                            case "Submitted":
                                title = $"{notification.NotificationFromName} has submitted a leave request for approval.";
                                break;
                            case "Updated":
                                title = $"Your leave request has been updated by {notification.NotificationFromName}.";
                                break;
                            case "Cancelled":
                                title = $"Your leave request has been cancelled by {notification.NotificationFromName}.";
                                break;
                            default:
                                title = $"Leave request status changed by {notification.NotificationFromName}.";
                                break;
                        }
                        break;

                    case "Birthday":
                        if (notification.RepiedSno != 0)
                        {
                            title = $"{notification.Comments} from {notification.NotificationFromName}!";
                        }
                        else
                        {
                            title = $"Birthday wish from {notification.NotificationFromName}!";
                        }

                        break;

                    case "Anniversary":
                        if (notification.RepiedSno != 0)
                        {
                            title = $"{notification.Comments} from {notification.NotificationFromName}!";
                        }
                        else
                        {
                            title = $"Anniversary wish from {notification.NotificationFromName}!";
                        }
                        break;

                    case "NewJoining":
                        if (notification.RepiedSno != 0)
                        {
                            title = $"{notification.Comments} from {notification.NotificationFromName}!";
                        }
                        else
                        {
                            title = $"Welcome to the team from {notification.NotificationFromName}!";
                        }
                        break;

                    case "CheckIn":
                        switch (notification.Status)
                        {
                            case "CheckIn":
                                title = "Reminder: Please check-in.";
                                break;
                            case "CheckOut":
                                title = "Reminder: Please check-out.";
                                break;
                            default:
                                title = "Reminder notification.";
                                break;
                        }
                        break;

                    case "Maintanance":
                        switch (notification.Status)
                        {
                            case "Pending":
                                title = $"{notification.NotificationFromName} Scheduled Maintanace on {notification.CreatedDate}";
                                break;

                            case "Completed":
                                title = $"Your Maintanance has completed by {notification.NotificationFromName}.";
                                break;

                            default:
                                title = $"Your Maintance has been Acknowledged.";
                                break;
                        }
                        break;

                    case "Asset":
                        switch (notification.Status)
                        {
                            case "Assigned":
                                title = $"{notification.ReferenceNumber} Asset has been assigned to you by {notification.NotificationFromName}";
                                break;                           
                        }
                        break;

                    default:
                        if (caseType == "Ticket")
                        {

                            switch (notification.Status)
                            {
                                case "Resolved":
                                    title = $"Ticket #{notification.ReferenceNumber} has been resolved.";
                                    break;
                                case "Re-Open":
                                    title = $"Ticket #{notification.ReferenceNumber} has been re-opened.";
                                    break;
                                case "Closed":
                                    title = $"Ticket #{notification.ReferenceNumber} has been closed.";
                                    break;
                                case "Acknowledged":
                                    title = $"Ticket #{notification.ReferenceNumber} has been acknowledged.";
                                    break;
                                case "Submitted":
                                    title = $"Ticket #{notification.ReferenceNumber} has been Open.";
                                    break;
                                case "Cancelled":
                                    title = $"Ticket #{notification.ReferenceNumber} was cancelled.";
                                    break;
                                default:
                                    title = $"New ticket update for #{notification.ReferenceNumber}.";
                                    break;
                            }
                        }
                        else
                        {
                            title = "Notification";
                        }

                        break;
                }
            }

            return title;
        }
    }
}