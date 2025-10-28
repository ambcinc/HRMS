using HRMS.Helpers;
using HRMS.Models;
using HRMS.Models.Employee;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    public class EmpTicketingController : BaseController
    {
        private readonly HRMS_EntityFramework _dbContext;

        public EmpTicketingController()
        {
            _dbContext = new HRMS_EntityFramework();
        }

        // GET: EmpTicketing
        public ActionResult Index()
        {
            var model = new TicketingModel();
            var cuserContext = SiteContext.GetCurrentUserContext();
            var employeeId = cuserContext.EmpInfo.EmployeeID;

            var employeeTickets = _dbContext.IT_Ticket.Where(t => t.EmployeeID == employeeId).OrderByDescending(x => x.Created_date).ToList();
            model.empTickets = employeeTickets;

            if (employeeTickets.Any())
            {
                model.ticketinfo = employeeTickets.First();
            }

            return View("~/Views/EmployeeDashboard/EmpTicketing.cshtml", model);
        }

        public ActionResult EmpTicketRaise(int ticketnumber = 0)
        {
            var model = new TicketingModel();
            var cuserContext = SiteContext.GetCurrentUserContext();

            if (ticketnumber != 0)
            {
                model.IsEditRecord = true;
                model.ticketinfo = _dbContext.IT_Ticket.Where(t => t.TicketNo == ticketnumber).FirstOrDefault();
            }

            return View("~/Views/EmployeeDashboard/EmpRaiseTicket.cshtml", model);
        }

        public ActionResult EmpTicketView(int ticketNumber)
        {
            var model = new TicketingModel();
            model.ticketinfo = _dbContext.IT_Ticket
                                        .Where(t => t.TicketNo == ticketNumber)
                                        .FirstOrDefault();

            if (model.ticketinfo != null)
            {
                if (!string.IsNullOrWhiteSpace(model.ticketinfo.TicketcloseImage))
                    model.TicketImages.Add(model.ticketinfo.TicketcloseImage);

                if (!string.IsNullOrWhiteSpace(model.ticketinfo.TicketcloseImage1))
                    model.TicketImages.Add(model.ticketinfo.TicketcloseImage1);

                if (!string.IsNullOrWhiteSpace(model.ticketinfo.TicketcloseImage2))
                    model.TicketImages.Add(model.ticketinfo.TicketcloseImage2);

                if (!string.IsNullOrWhiteSpace(model.ticketinfo.TicketcloseImage3))
                    model.TicketImages.Add(model.ticketinfo.TicketcloseImage3);
            }

            return View("~/Views/EmployeeDashboard/EmpTicketView.cshtml", model);
        }



        [HttpPost]
        public JsonResult RaiseTicket()
        {
            var cuserContext = SiteContext.GetCurrentUserContext();

            try
            {              
                string ticketType = Request.Form["TicketType"];
                string category = Request.Form["Category"];
                string subject = Request.Form["Subject"];
                string description = Request.Form["Description"];
                string priority = Request.Form["Priority"];
                string employeeId = Request.Form["EmployeeID"];
                string employeeName = Request.Form["EmployeeName"];
                string officialEmail = Request.Form["OfficialEmailID"];
                string status = Request.Form["Status"];
                string location = Request.Form["Location"];

                string isEdiatbleRecord = Request.Form["IsEditRecord"].ToString().ToLowerInvariant();
                string isEdiatbleRecordTicketNumber = Request.Form["EdiatbleRecordNumber"].ToString().ToLowerInvariant();

                // Get file from FormData
                HttpPostedFileBase file = Request.Files["File"];

                string fileName = "";
                string filePath = "";

                // Validate file
                if (file != null)
                {
                    if ((file.ContentType == "image/jpeg" || file.ContentType == "image/png") && file.ContentLength <= 2097152)
                    {                       
                        fileName = Path.GetFileName(file.FileName);
                        var TicketingFolderPath = ConfigurationManager.AppSettings["TicketingFolderPath"];

                        TicketingFolderPath = TicketingFolderPath + "/" + ticketType;

                        filePath = Path.Combine(TicketingFolderPath, fileName);
                        file.SaveAs(filePath);                      
                    }
                    else
                    {
                        return Json(new { success = false, message = "Invalid file type or size." });
                    }
                }

                var raisedTicket = new IT_Ticket();

                var Message = "Ticket has been raised successfully.";

                if (isEdiatbleRecord == "false")
                {
                    // Create and populate the IT_Ticket model
                    var ticketModel = new IT_Ticket
                    {
                        TicketType = ticketType,
                        Category = category,
                        Subject = subject,
                        Description = description,
                        Priority = priority,
                        EmployeeID = employeeId,
                        EmployeeName = employeeName,
                        OfficialEmailID = officialEmail,
                        Status = status,
                        Location = location,
                        Created_date = DateTime.Now,
                        AttatchimageFile = filePath // Save file path to model
                    };

                    // Save the model to the database
                    raisedTicket = _dbContext.IT_Ticket.Add(ticketModel);
                    Message = "Ticket has been raised successfully.";
                }
                else
                {
                    var ticketNum = System.Convert.ToInt32(isEdiatbleRecordTicketNumber);
                    raisedTicket = _dbContext.IT_Ticket.Where(x => x.TicketNo == ticketNum).FirstOrDefault();

                    if (raisedTicket != null)
                    {
                        raisedTicket.TicketType = ticketType;
                        raisedTicket.Category = category;
                        raisedTicket.Subject = subject;
                        raisedTicket.Description = description;
                        raisedTicket.Priority = priority;
                        raisedTicket.EmployeeID = employeeId;
                        raisedTicket.EmployeeName = employeeName;
                        raisedTicket.OfficialEmailID = officialEmail;
                        raisedTicket.Status = status;
                        raisedTicket.Location = location;
                        raisedTicket.Created_date = DateTime.Now;
                        if (file != null)
                        {
                            raisedTicket.AttatchimageFile = filePath;
                        }

                        Message = "Ticket has been updated successfully.";
                    }
                }


                _dbContext.SaveChanges();


                var newNotification = new Notification
                {
                    NotificationDate = DateTime.Now,
                    NotificationFromName = cuserContext.EmpInfo.EmployeeName,
                    NotificationFromID = cuserContext.EmpInfo.EmployeeID,
                    NotificationToName = employeeName,
                    NotificationToID = employeeId,
                    NotificationType = ticketType + " Ticket",
                    Status = "Submitted",
                    ReferenceNumber = raisedTicket.TicketNo.ToString(),
                    Comments = "",
                    CreatedDate = DateTime.Now
                };

                _dbContext.Notifications.Add(newNotification);
                _dbContext.SaveChanges();


                TicketingHelper.SendTicketConfirmationEmail(raisedTicket);
                return Json(new { success = true, message = Message });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost]
        public JsonResult UpdateITTicketStatus(IT_Ticket ticketModel,
    HttpPostedFileBase TicketcloseImage,
    HttpPostedFileBase TicketcloseImage1,
    HttpPostedFileBase TicketcloseImage2,
    HttpPostedFileBase TicketcloseImage3)
        {
            var cuserContext = SiteContext.GetCurrentUserContext();
            var notificationFromID = "";
            var notificationFromName = "";

            try
            {
                var ticket = _dbContext.IT_Ticket.FirstOrDefault(x => x.TicketNo == ticketModel.TicketNo);

                ticket.Status = ticketModel.Status;

                if (ticket != null)
                {

                    string ticketingFolderPath = ConfigurationManager.AppSettings["TicketingFolderPath"];
                    ticketingFolderPath = Path.Combine(ticketingFolderPath, ticket.TicketType);
                    if (!Directory.Exists(ticketingFolderPath))
                        Directory.CreateDirectory(ticketingFolderPath);

                    // ✅ Save up to 4 images
                    if (TicketcloseImage != null && TicketcloseImage.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(TicketcloseImage.FileName);
                        string filePath = Path.Combine(ticketingFolderPath, fileName);
                        TicketcloseImage.SaveAs(filePath);
                        ticket.TicketcloseImage = fileName;
                    }

                    if (TicketcloseImage1 != null && TicketcloseImage1.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(TicketcloseImage1.FileName);
                        string filePath = Path.Combine(ticketingFolderPath, fileName);
                        TicketcloseImage1.SaveAs(filePath);
                        ticket.TicketcloseImage1 = fileName;
                    }

                    if (TicketcloseImage2 != null && TicketcloseImage2.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(TicketcloseImage2.FileName);
                        string filePath = Path.Combine(ticketingFolderPath, fileName);
                        TicketcloseImage2.SaveAs(filePath);
                        ticket.TicketcloseImage2 = fileName;
                    }

                    if (TicketcloseImage3 != null && TicketcloseImage3.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(TicketcloseImage3.FileName);
                        string filePath = Path.Combine(ticketingFolderPath, fileName);
                        TicketcloseImage3.SaveAs(filePath);
                        ticket.TicketcloseImage3 = fileName;
                    }

                    if (ticket.Status == "Resolved")
                    {
                        ticket.Status = ticketModel.Status;
                        ticket.ResolvedByName = cuserContext.LoginInfo.EmployeeName;
                        ticket.Resolved_by = cuserContext.LoginInfo.EmployeeID;
                        ticket.ResolvedDate = DateTime.Now;
                        ticket.Comment = ticketModel.Comment;

                        if (ticket.Created_date.HasValue)
                        {
                            TimeSpan timeDifference = ticket.ResolvedDate.Value - ticket.Created_date.Value;
                            ticket.ResponseTime = (long)timeDifference.TotalSeconds;
                        }

                        notificationFromID = ticketModel.Resolved_by;
                        notificationFromName = ticketModel.ResolvedByName;
                    }

                    else if (ticket.Status == "Re-Open")
                    {
                        ticket.ReopenedDate = DateTime.Now;
                        ticket.ReopenedComments = ticketModel.ReopenedComments;
                    }

                    else if (ticket.Status == "Closed")
                    {
                        ticket.Closedby = cuserContext.LoginInfo.EmployeeID;
                        ticket.AcknowledgeComments = ticketModel.AcknowledgeComments;
                        ticket.Closed_date = DateTime.Now;
                        ticket.ClosedByName = cuserContext.LoginInfo.EmployeeName;
                        ticket.Comment = ticketModel.Comment;

                        notificationFromID = ticketModel.Closedby;
                        notificationFromName = ticketModel.ClosedByName;
                    }

                    else if (ticket.Status == "In Process")
                    {
                        ticket.InProcessDate = DateTime.Now;
                        ticket.InProcessBy = ticketModel.InProcessBy;
                        ticket.InProcessByName = ticketModel.InProcessByName;
                        ticket.Comment = ticketModel.Comment;

                        notificationFromID = ticket.InProcessBy;
                        notificationFromName = ticket.InProcessByName;
                    }

                    else if (ticket.Status == "On Hold")
                    {
                        ticket.OnHoldDate = DateTime.Now;
                        ticket.OnHoldBy = cuserContext.LoginInfo.EmployeeID;
                        ticket.OnHoldByName = cuserContext.LoginInfo.EmployeeName;
                        ticket.OnHoldReason = ticketModel.Comment;
                        ticket.Comment = ticketModel.Comment;

                        notificationFromID = ticket.OnHoldBy;
                        notificationFromName = ticket.OnHoldByName;
                    }

                    else if (ticket.Status == "Cancelled")
                    {
                        ticket.CancelledDate = DateTime.Now;
                        ticket.CancelledBy = cuserContext.LoginInfo.EmployeeID;
                        ticket.CancelledByName = cuserContext.LoginInfo.EmployeeName;
                        ticket.CancelledReason = ticketModel.Comment;
                        ticket.Comment = ticketModel.Comment;

                        notificationFromID = ticket.CancelledBy;
                        notificationFromName = ticket.CancelledByName;
                    }


                    _dbContext.SaveChanges();

                    if (ticket.Status != "Re-Open")
                    {
                        var newNotification = new Notification
                        {
                            NotificationDate = DateTime.Now,
                            NotificationFromName = notificationFromName,
                            NotificationFromID = notificationFromID,
                            NotificationToName = ticket.EmployeeName,
                            NotificationToID = ticket.EmployeeID,
                            NotificationType = "Ticket",
                            Status = ticket.isacknowledge == "true" ? "Acknowledged" : ticket.Status,
                            ReferenceNumber = ticket.TicketNo.ToString(),
                            Comments = ticket.Comment ?? "",
                            CreatedDate = DateTime.Now
                        };

                        _dbContext.Notifications.Add(newNotification);
                        _dbContext.SaveChanges();
                    }

                    TicketingHelper.SendTicketConfirmationEmail(ticket);
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult CancelTicket(int ticketName, string status)
        {
            var cuserContext = SiteContext.GetCurrentUserContext();

            try
            {
                var cancellTicket = _dbContext.IT_Ticket.Where(x => x.TicketNo == ticketName).FirstOrDefault();
                if (cancellTicket != null)
                {
                    cancellTicket.Status = status;
                    _dbContext.SaveChanges();

                    var newNotification = new Notification
                    {
                        NotificationDate = DateTime.Now,
                        NotificationFromName = cuserContext.EmpInfo.EmployeeName,
                        NotificationFromID = cuserContext.EmpInfo.EmployeeID,
                        NotificationToName = cancellTicket.EmployeeName,
                        NotificationToID = cancellTicket.EmployeeID,
                        NotificationType = "Ticket",
                        Status = status,
                        ReferenceNumber = cancellTicket.TicketNo.ToString(),
                        Comments = "",
                        CreatedDate = DateTime.Now
                    };

                    _dbContext.Notifications.Add(newNotification);
                    _dbContext.SaveChanges();


                    TicketingHelper.SendTicketConfirmationEmail(cancellTicket);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult TicketStatusChangeByEmp(int ticketName, string status, string comments, string updateby, string updatebyID)
        {
            var cuserContext = SiteContext.GetCurrentUserContext();


            try
            {
                var ticket = _dbContext.IT_Ticket.Where(x => x.TicketNo == ticketName).FirstOrDefault();
                if (ticket != null)
                {
                    if (status == "Re-Open")
                    {
                        ticket.Status = "Re-Open";
                        ticket.ReopenedComments = comments;
                        ticket.ReopenedDate = DateTime.Now;
                        ticket.ResolvedByName = updateby;
                    }

                    if (status == "Closed")
                    {
                        ticket.Status = "Closed";
                        ticket.AcknowledgeComments = comments;
                        ticket.isacknowledge = "true";
                        ticket.Closed_date = DateTime.Now;
                        ticket.ClosedByName = updateby;
                        ticket.Closedby = updatebyID;
                    }

                    _dbContext.SaveChanges();

                    var newNotification = new Notification
                    {
                        NotificationDate = DateTime.Now,
                        NotificationFromName = cuserContext.EmpInfo.EmployeeName,
                        NotificationFromID = cuserContext.EmpInfo.EmployeeID,
                        NotificationToName = ticket.EmployeeName,
                        NotificationToID = ticket.EmployeeID,
                        NotificationType = "Ticket",
                        Status = status,
                        ReferenceNumber = ticket.TicketNo.ToString(),
                        Comments = "",
                        CreatedDate = DateTime.Now
                    };

                    _dbContext.Notifications.Add(newNotification);
                    _dbContext.SaveChanges();

                    TicketingHelper.SendTicketConfirmationEmail(ticket);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        public ActionResult ItTicketResolve()
        {
            var cuserContext = SiteContext.GetCurrentUserContext();
            var employeeId = cuserContext.EmpInfo.EmployeeID;

            var statusOrder = new List<string>
            {
                "Open", "Re-Open", "In Process", "On Hold", "Resolved", "Closed", "Cancelled"
            };

            var tickets = _dbContext.IT_Ticket
                .Where(x => x.AssignedToID == employeeId && x.TicketType == "IT")
                .AsEnumerable()
                .OrderBy(x => statusOrder.IndexOf(x.Status))
                .ThenByDescending(x => x.Created_date)
                .ToList();

            return View("~/Views/EmployeeDashboard/ITTicketResolveView.cshtml", tickets);
        }

        public ActionResult ItTicketView(int ticketNo)
        {
            var model = new TicketDetailsViewModel();

            var ticket = _dbContext.IT_Ticket.FirstOrDefault(t => t.TicketNo == ticketNo);

            if (ticket != null)
            {
                model.TicketViewModel = ticket;
              
                var imagePath = System.Configuration.ConfigurationManager.AppSettings["TicketingAbsolutePath"];
                var uploadedImages = new List<string>();

                if (!string.IsNullOrEmpty(ticket.TicketcloseImage))
                    uploadedImages.Add($"{imagePath}/IT/{ticket.TicketcloseImage}");
                if (!string.IsNullOrEmpty(ticket.TicketcloseImage1))
                    uploadedImages.Add($"{imagePath}/IT/{ticket.TicketcloseImage1}");
                if (!string.IsNullOrEmpty(ticket.TicketcloseImage2))
                    uploadedImages.Add($"{imagePath}/IT/{ticket.TicketcloseImage2}");
                if (!string.IsNullOrEmpty(ticket.TicketcloseImage3))
                    uploadedImages.Add($"{imagePath}/IT/{ticket.TicketcloseImage3}");
                              
                model.UploadedImages = uploadedImages;
            }

            var itEmployees = _dbContext.emp_info
                .Where(x => x.Department.Contains("IT Support"))
                .ToList();

            model.ITEmployees = itEmployees;

            return View("~/Views/EmployeeDashboard/ItTicketView.cshtml", model);
        }

    }
}