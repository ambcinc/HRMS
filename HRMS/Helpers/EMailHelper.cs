using HRMS.Models.Employee;
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;

namespace HRMS.Helpers
{
    public class EMailHelper
    {
        public static EmailRequest SendEmail(EmailRequest request)
        {
            var model = request;
            try
            {
                string fromEmail = ConfigurationManager.AppSettings["SMTPUserName"]; 
                string fromPassword = ConfigurationManager.AppSettings["SMTPPassword"]; 
                string smtpHost = ConfigurationManager.AppSettings["SMTPHost"]; 
                string smtpPort = ConfigurationManager.AppSettings["SMTPPort"]; 

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromEmail);
                mail.To.Add(request.ToEmail);
                if (!string.IsNullOrWhiteSpace(request.CCEmail))
                {
                    mail.CC.Add(request.CCEmail);
                }
                mail.Subject = request.Subject;
                mail.Body = request.Body;
                mail.IsBodyHtml = true;

                SmtpClient smtpClient = new SmtpClient(smtpHost, System.Convert.ToInt32(smtpPort));
                smtpClient.Credentials = new NetworkCredential(fromEmail, fromPassword);
                smtpClient.EnableSsl = true;
                               
                if (!string.IsNullOrEmpty(request.AttachmentPath) && System.IO.File.Exists(request.AttachmentPath))
                {
                    var attachment = new Attachment(request.AttachmentPath);
                    mail.Attachments.Add(attachment);
                }               
                            
                if (request.InMemoryAttachments != null && request.InMemoryAttachments.Any())
                {
                    foreach (var attach in request.InMemoryAttachments)
                    {
                        mail.Attachments.Add(attach);
                    }
                }

                smtpClient.Send(mail);
                model.JsonResponse.StatusCode = 200;
                model.JsonResponse.Message = "Email Sent Successfully!";
                return model;
            }
            
            catch (Exception ex)
            {
                model.JsonResponse.StatusCode = 500;
                model.JsonResponse.Message = "Error when sending Email!";
                return model;
            }
        }

        public static string FormatTimeSpan(TimeSpan? time)
        {
           
            if (!time.HasValue)
            {
                return "Not specified"; 
            }
                      
            TimeSpan t = time.Value;
          
            int hours = t.Hours;
            int minutes = t.Minutes;
           
            string period = hours >= 12 ? "PM" : "AM";
            
            hours = (hours > 12) ? hours - 12 : (hours == 0 ? 12 : hours);
            
            return $"{hours:D2}:{minutes:D2} {period}";
        }

    }
}