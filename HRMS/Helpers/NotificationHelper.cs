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
                                title = $"{notification.NotificationFromName} leave request was approved.";
                                break;
                            case "Rejected":
                                title = $"{notification.NotificationFromName} leave request was rejected.";
                                break;
                            case "Submitted":
                                title = $"{notification.NotificationFromName} has submitted a leave request for approval.";
                                break;
                            case "Updated":
                                title = $"{notification.NotificationFromName} leave request has been updated.";
                                break;
                            case "Cancelled":
                                title = $"{notification.NotificationFromName} leave request has been cancelled";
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
                                title = $"{notification.NotificationFromName} has submitted the timesheet.";
                                break;

                            default:
                                title = $"{notification.NotificationFromName} has submitted the timesheet.";
                                break;
                        }
                        break;

                    default:
                        if (caseType == "Ticket")
                        {
                            switch (notification.Status)
                            {
                                case "Resolved":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} has been resolved.";
                                    break;
                                case "Re-Open":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} has been re-opened.";
                                    break;
                                case "Closed":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} has been closed.";
                                    break;
                                case "Acknowledged":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} has been acknowledged.";
                                    break;
                                case "Submitted":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} has been submitted.";
                                    break;
                                case "Cancelled":
                                    title = $"{notification.NotificationFromName} Ticket #{notification.ReferenceNumber} was cancelled.";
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
                                    title = $"Ticket #{notification.ReferenceNumber} has been submitted.";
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