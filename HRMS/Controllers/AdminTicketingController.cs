using HRMS.Helpers;
using HRMS.Models;
using HRMS.Models.Employee;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    using static HRMS.Helpers.PartialViewHelper;
    public class AdminTicketingController : BaseController
    {
        private readonly HRMS_EntityFramework _dbContext;

        public AdminTicketingController()
        {
            _dbContext = new HRMS_EntityFramework(); 
        }
              
        public ActionResult Index()
        {
            var tickets = _dbContext.IT_Ticket.ToList();
            return View(tickets);
        }

        public ActionResult EmpTicketList()
        {
            var cuserContext = SiteContext.GetCurrentUserContext();


            var employeeId = cuserContext.EmpInfo.EmployeeID; 
            var employeeTickets = _dbContext.IT_Ticket.Where(t => t.EmployeeID == employeeId).ToList();
            return View(employeeTickets);
        }

        public ActionResult HrTicketing()
        {
            var model = new TicketingModel();

            var employeeTickets = _dbContext.IT_Ticket.Where(x => x.TicketType == "HR").OrderByDescending(x => x.Created_date);
            model.empTickets = employeeTickets.ToList();
            model.itEmployees = _dbContext.emp_info.Where(x => x.Department.Contains("HR")).ToList();
            return View("~/Views/AdminDashboard/AdminHrTicketing.cshtml", model);
        }


        public ActionResult GetHrTicketFilter(string fromDate, string toDate, string status, string location, string closedBy)
        {
            List<IT_Ticket> ticketsList = GetTicketsFilter(fromDate, toDate, status, location, closedBy, "HR");
            var json = JsonConvert.SerializeObject(ticketsList);
            return Json(json, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetHRTicketDetails(int ticketNo)
        {
            var model = new TicketDetailsViewModel();
            var ticket = _dbContext.IT_Ticket.FirstOrDefault(t => t.TicketNo == ticketNo);
            if (ticket != null)
            {
                model.TicketViewModel = ticket;
            }

            var hrEMployees = _dbContext.emp_info.Where(x => x.Department.Contains("HR")).ToList();
            model.ITEmployees = hrEMployees;

            return View("~/Views/AdminDashboard/AdminHrTicketOpenCloseView.cshtml", model);
        }

        public ActionResult GetITTicketFilter(string fromDate, string toDate, string status, string location, string closedBy)
        {
            List<IT_Ticket> ticketsList = GetTicketsFilter(fromDate, toDate, status, location, closedBy, "IT");
            var json = JsonConvert.SerializeObject(ticketsList);
            return Json(json, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AdminRaiseTicket()
        {
            var model = new RaiseTicketingModel
            {
                Employees = _dbContext.emp_info.Where(x => x.EmployeeStatus == "Active").ToList(),
                ticket = new IT_Ticket() // initialize empty ticket
            };

            return View("~/Views/AdminDashboard/AdminRaiseTicket.cshtml", model);
        }

        [HttpPost]
        public JsonResult SaveTicket(RaiseTicketingModel model, HttpPostedFileBase AttatchimageFile)
        {
            var cuserContext = SiteContext.GetCurrentUserContext();
            try
            {
                var ticket = new IT_Ticket
                {
                    TicketType = model.ticket.TicketType,
                    EmployeeID = model.ticket.EmployeeID,
                    EmployeeName = model.ticket.EmployeeName,
                    OfficialEmailID = model.ticket.OfficialEmailID,
                    Subject = model.ticket.Subject,
                    Description = model.ticket.Description,
                    Priority = model.ticket.Priority,
                    Category = model.ticket.Category,
                    Location = _dbContext.emp_info
                  .Where(e => e.EmployeeID == model.ticket.EmployeeID)
                  .Select(e => e.Location)
                  .FirstOrDefault(),
                    Status = "Open",
                    Created_date = DateTime.Now
                };
                // Save uploaded file
                if (AttatchimageFile != null && AttatchimageFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(AttatchimageFile.FileName);
                   
                    var ticketingFolderPath = ConfigurationManager.AppSettings["TicketingFolderPath"];
                    
                    ticketingFolderPath = Path.Combine(ticketingFolderPath, ticket.TicketType.ToString());
                   
                    if (!Directory.Exists(ticketingFolderPath))
                    {
                        Directory.CreateDirectory(ticketingFolderPath);
                    }
                                        
                    var filePath = Path.Combine(ticketingFolderPath, fileName);
                                        
                    AttatchimageFile.SaveAs(filePath);

                    ticket.AttatchimageFile = filePath;
                }

                _dbContext.IT_Ticket.Add(ticket);
                _dbContext.SaveChanges();
              
                TicketingHelper.SendTicketConfirmationEmail(ticket);

                return Json(new { success = true, ticketNo = ticket.TicketNo });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
              
        public ActionResult DownloadTicketFile(int ticketNo)
        {
            var ticket = _dbContext.IT_Ticket.FirstOrDefault(t => t.TicketNo == ticketNo);
            if (ticket == null || string.IsNullOrEmpty(ticket.AttatchimageFile))
                return HttpNotFound();

            string filePath = ticket.AttatchimageFile;
         
            if (!Path.IsPathRooted(filePath))
            {             
                var baseFolder = ConfigurationManager.AppSettings["TicketingFolderPath"];
                var ticketTypeFolder = ticket.TicketType; // e.g., "IT"
                filePath = Path.Combine(baseFolder, ticketTypeFolder, ticket.AttatchimageFile);
            }

            if (!System.IO.File.Exists(filePath))
                return HttpNotFound();

            var fileName = Path.GetFileName(filePath);
            var contentType = MimeMapping.GetMimeMapping(fileName);

            return File(filePath, contentType, fileName);
        }

        [HttpPost]
        public JsonResult AssignTicket(int ticketNo, string status, string assignedToId, string assignedToName)
        {
            try
            {
                var ticket = _dbContext.IT_Ticket.FirstOrDefault(t => t.TicketNo == ticketNo);
                if (ticket == null)
                    return Json(new { success = false, message = "Ticket not found." });

                ticket.Status = status;
                ticket.AssignedToID = assignedToId;
                ticket.AssignedToName = assignedToName;

                var emp = _dbContext.emp_info.FirstOrDefault(e => e.EmployeeID == assignedToId);
                var currentUser = SiteContext.GetCurrentUserContext();

                ticket.AssignedByID = currentUser.EmpInfo.EmployeeID;
                ticket.AssignedByName = currentUser.EmpInfo.EmployeeName;

                _dbContext.SaveChanges();
             
                var emailBody = RenderPartialToString(
                    this,
                    "_TicketAssignNotification",
                    ticket,
                    ViewData,
                    TempData
                );
              
                var emailRequest = new EmailRequest
                {
                    Body = emailBody,
                    ToEmail = emp?.OfficalEmailid,
                    CCEmail = ConfigurationManager.AppSettings["ITSupportGroupEmail"],
                    Subject = $"Ticket #{ticket.TicketNo} has been assigned to you"
                };

                EMailHelper.SendEmail(emailRequest);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult ItTicketing()
        {
            var model = new TicketingModel();

            var statusOrder = new List<string> { "Open", "Re-Open", "In Process", "On Hold", "Resolved", "Closed", "Cancelled" };

            // ✅ Get only IT tickets
            var employeeTickets = _dbContext.IT_Ticket
                .Where(x => x.TicketType == "IT")
                .ToList()
                .OrderBy(x => statusOrder.IndexOf(x.Status))
                .ThenByDescending(x => x.Created_date);

            model.empTickets = employeeTickets.ToList();

            // ✅ Count tickets by category, only IT tickets
            model.HardwareCount = model.empTickets.Count(t => t.Category == "Hardware" && t.TicketType == "IT");
            model.SoftwareCount = model.empTickets.Count(t => t.Category == "Software" && t.TicketType == "IT");
            model.AccessCount = model.empTickets.Count(t => t.Category == "Access" && t.TicketType == "IT");
            model.NetworkCount = model.empTickets.Count(t => t.Category == "Network" && t.TicketType == "IT");
            model.OthersCount = model.empTickets.Count(t => t.Category == "Others" && t.TicketType == "IT");

            model.itEmployees = _dbContext.emp_info
                .Where(x => x.Department.Contains("IT Support"))
                .ToList();

            return View("~/Views/AdminDashboard/AdminTicketingView.cshtml", model);
        }

        [HttpGet]
        public ActionResult FilterItTickets(DateTime? fromDate, DateTime? toDate, string status, string location, string closedBy)
        {
            var statusOrder = new List<string> { "Open", "Re-Open", "In Process", "On Hold", "Resolved", "Closed", "Cancelled" };

            var query = _dbContext.IT_Ticket.Where(x => x.TicketType == "IT");

            if (fromDate.HasValue)
                query = query.Where(x => x.Created_date >= fromDate);

            if (toDate.HasValue)
                query = query.Where(x => x.Created_date <= toDate);

            if (!string.IsNullOrEmpty(status) && status != "All")
                query = query.Where(x => x.Status == status);

            if (!string.IsNullOrEmpty(location) && location != "All")
                query = query.Where(x => x.Location == location);

            if (!string.IsNullOrEmpty(closedBy) && closedBy != "All")
                query = query.Where(x => x.AssignedToID == closedBy);

            var model = new TicketingModel
            {
                empTickets = query
                    .ToList()
                    .OrderBy(x => statusOrder.IndexOf(x.Status))
                    .ThenByDescending(x => x.Created_date)
                    .ToList()
            };

            return PartialView("~/Views/AdminDashboard/_ItTicketingTable.cshtml", model);
        }

        public ActionResult GetItTicketDetails(int ticketNo)
        {
            var model = new TicketDetailsViewModel();
            var ticket = _dbContext.IT_Ticket.FirstOrDefault(t => t.TicketNo == ticketNo);
            if (ticket != null)
            {
                model.TicketViewModel = ticket;

            }

            var itEMployees = _dbContext.emp_info.Where(x => x.Department.Contains("IT Support")).ToList();
            model.ITEmployees = itEMployees;

            return View("~/Views/AdminDashboard/AdminItTicketOpenClose.cshtml", model);
        }

        public ActionResult HRExportToExcel(string fromDate, string toDate, string status, string location, string closedBy)
        {
            List<IT_Ticket> ticketsList = GetTicketsFilter(fromDate, toDate, status, location, closedBy, "HR");

          
            ExcelPackage excelPackage = new ExcelPackage();
            var worksheet = excelPackage.Workbook.Worksheets.Add("Tickets");

           
            worksheet.Cells["A1"].Value = "From Date:";
            worksheet.Cells["B1"].Value = fromDate;
            worksheet.Cells["C1"].Value = "To Date:";
            worksheet.Cells["D1"].Value = toDate;
            worksheet.Cells["E1"].Value = "Status:";
            worksheet.Cells["F1"].Value = status;
            worksheet.Cells["G1"].Value = "Location:";
            worksheet.Cells["H1"].Value = location;
            worksheet.Cells["I1"].Value = "Closed By:";
            worksheet.Cells["J1"].Value = closedBy;


            worksheet.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            worksheet.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(Color.LightGray);            
            worksheet.Cells["A2"].Value = "Employee ID";
            worksheet.Cells["B2"].Value = "Subject";
            worksheet.Cells["C2"].Value = "Priority";
            worksheet.Cells["D2"].Value = "Location";
            worksheet.Cells["E2"].Value = "Status";
            worksheet.Cells["F2"].Value = "Created Date";

                       
            int row = 3; 
            foreach (var ticket in ticketsList)
            {
                worksheet.Cells[string.Format("A{0}", row)].Value = ticket.EmployeeID;
                worksheet.Cells[string.Format("B{0}", row)].Value = ticket.Subject;
                worksheet.Cells[string.Format("C{0}", row)].Value = ticket.Priority;
                worksheet.Cells[string.Format("D{0}", row)].Value = ticket.Location;
                worksheet.Cells[string.Format("E{0}", row)].Value = ticket.Status;
                worksheet.Cells[string.Format("F{0}", row)].Value = ticket.Created_date.HasValue ? ticket.Created_date.Value.ToString("yyyy-MM-dd HH:mm:ss") : "N/A";

                row++;
            }

           
            worksheet.Cells.AutoFitColumns();
            
            var memoryStream = new MemoryStream();
            excelPackage.SaveAs(memoryStream);
            memoryStream.Position = 0;

            string excelName = $"HR-TickcketHistory-{DateTime.Now:yyyyMMddHHmmssfff}.xlsx";

            return File(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }


        private List<IT_Ticket> GetTicketsFilter(string fromDate, string toDate, string status, string location, string closedBy, string type)
        {
           
            var statusOrder = new List<string> { "Open", "Re-Open","In Process", "On Hold", "Resolved", "Closed", "Cancelled" };

            DateTime dateStart = !string.IsNullOrEmpty(fromDate) ? DateTime.Parse(fromDate) : DateTime.MinValue;
            DateTime dateEnd = !string.IsNullOrEmpty(toDate) ? DateTime.Parse(toDate) : DateTime.MaxValue;

            var employeeTickets = _dbContext.IT_Ticket
                .Where(x => x.TicketType == type);

            if (!string.IsNullOrEmpty(fromDate) && fromDate != "null")
            {
                employeeTickets = employeeTickets.Where(x => DbFunctions.TruncateTime(x.Created_date) >= DbFunctions.TruncateTime(dateStart));
            }

            if (!string.IsNullOrEmpty(toDate) && toDate != "null")
            {
                employeeTickets = employeeTickets.Where(x => DbFunctions.TruncateTime(x.Created_date) <= DbFunctions.TruncateTime(dateEnd));
            }

            if (!string.IsNullOrEmpty(status) && status != "All" && status != "null")
            {
                employeeTickets = employeeTickets.Where(x => x.Status == status);
            }

            if (!string.IsNullOrEmpty(location) && location != "All" && location != "null")
            {
                employeeTickets = employeeTickets.Where(x => x.Location == location);
            }

            if (!string.IsNullOrEmpty(closedBy) && closedBy != "All" && closedBy != "null")
            {
                employeeTickets = employeeTickets.Where(x => x.Closedby == closedBy);
            }

            // Move to memory to apply custom ordering
            var ticketsList = employeeTickets
                .ToList()
                .OrderBy(x => statusOrder.IndexOf(x.Status))
                .ThenByDescending(x => x.Created_date)
                .ToList();

            return ticketsList;
        }

        [HttpPost]
        public JsonResult UpdateTicketStatus(IT_Ticket ticketModel)
        {
            var cuserContext = SiteContext.GetCurrentUserContext();
            var notificationFromID = "";
            var notificationFromName = "";
            try
            {
                var ticket = _dbContext.IT_Ticket.FirstOrDefault(x => x.TicketNo == ticketModel.TicketNo);
                if (ticket != null)
                {
                    ticket.Status = ticketModel.Status;

                    if (ticket.Status == "Resolved")
                    {
                        ticket.Resolved_by = ticketModel.Resolved_by;
                        ticket.ResolvedByName = ticketModel.ResolvedByName;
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
                        ticket.Comment = ticketModel.Comment;
                    }
                    else if (ticket.Status == "Closed")
                    {
                        ticket.Closedby = ticketModel.Closedby;
                        ticket.AcknowledgeComments = ticketModel.AcknowledgeComments;
                        ticket.Closed_date = DateTime.Now;
                        ticket.ClosedByName = ticketModel.ResolvedByName;
                        ticket.Comment = ticketModel.Comment;

                        notificationFromID = ticketModel.Closedby;
                        notificationFromName = ticketModel.ResolvedByName;
                    }

                    else if (ticket.isacknowledge == "true")
                    {
                        ticket.Closedby = ticketModel.Closedby;
                        ticket.AcknowledgeComments = ticketModel.AcknowledgeComments;

                        notificationFromID = cuserContext.EmpInfo.EmployeeName;
                        notificationFromName = cuserContext.EmpInfo.EmployeeID;
                    }


                    _dbContext.SaveChanges();

                    if (ticket.Status != "Re-Open")
                    {
                        var newNotification = new Notification
                        {
                            NotificationDate = DateTime.Now,
                            NotificationFromName = cuserContext.EmpInfo.EmployeeName,
                            NotificationFromID = cuserContext.EmpInfo.EmployeeID,
                            NotificationToName = ticket.EmployeeName,
                            NotificationToID = ticket.EmployeeID,
                            NotificationType = "Ticket",
                            Status = ticket.isacknowledge == "true" ? "Acknowledged" : ticket.Status,
                            ReferenceNumber = ticket.TicketNo.ToString(),
                            Comments = "",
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
                if (ticket != null)
                {
                    ticket.Status = ticketModel.Status;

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

                    // ===== RESOLVED =====
                    if (ticket.Status == "Resolved")
                    {
                        ticket.Resolved_by = ticketModel.Resolved_by;
                        ticket.ResolvedByName = ticketModel.ResolvedByName;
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
                    // ===== RE-OPEN =====
                    else if (ticket.Status == "Re-Open")
                    {
                        ticket.ReopenedDate = DateTime.Now;
                        ticket.ReopenedComments = ticketModel.ReopenedComments;
                        ticket.Comment = ticketModel.Comment;
                    }

                    else if (ticket.Status == "Closed")
                    {
                        ticket.Closedby = ticketModel.Closedby;
                        ticket.AcknowledgeComments = ticketModel.AcknowledgeComments;
                        ticket.Closed_date = DateTime.Now;
                        ticket.ClosedByName = ticketModel.ClosedByName;
                        ticket.Comment = ticketModel.Comment;

                        notificationFromID = ticketModel.Closedby;
                        notificationFromName = ticketModel.ClosedByName; // fixed wrong assignment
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
                        ticket.OnHoldBy = ticketModel.OnHoldBy;
                        ticket.OnHoldByName = ticketModel.OnHoldByName;
                        ticket.OnHoldReason = ticketModel.Comment;
                        ticket.Comment = ticketModel.Comment;

                        notificationFromID = ticket.OnHoldBy;
                        notificationFromName = ticket.OnHoldByName;
                    }

                    else if (ticket.Status == "Cancelled")
                    {
                        ticket.CancelledDate = DateTime.Now;
                        ticket.CancelledBy = ticketModel.CancelledBy;
                        ticket.CancelledByName = ticketModel.CancelledByName;
                        ticket.CancelledReason = ticketModel.Comment;
                        ticket.Comment = ticketModel.Comment;

                        notificationFromID = ticket.CancelledBy;
                        notificationFromName = ticket.CancelledByName;
                    }

                    // ===== Acknowledgement =====
                    else if (ticket.isacknowledge == "true")
                    {
                        ticket.Closedby = ticketModel.Closedby;
                        ticket.AcknowledgeComments = ticketModel.AcknowledgeComments;

                        notificationFromID = cuserContext.EmpInfo.EmployeeID;
                        notificationFromName = cuserContext.EmpInfo.EmployeeName;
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


        public ActionResult ITExportToExcel(string fromDate, string toDate, string status, string location, string closedBy)
        {
            List<IT_Ticket> ticketsList = GetTicketsFilter(fromDate, toDate, status, location, closedBy, "IT");

            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                var worksheet = excelPackage.Workbook.Worksheets.Add("Tickets");
                     
                worksheet.Cells["A1"].Value = "Ticket No";
                worksheet.Cells["B1"].Value = "Category";
                worksheet.Cells["C1"].Value = "Employee ID";
                worksheet.Cells["D1"].Value = "Employee Name";
                worksheet.Cells["E1"].Value = "Priority";
                worksheet.Cells["F1"].Value = "Subject";
                worksheet.Cells["G1"].Value = "Description";
                worksheet.Cells["H1"].Value = "Status";
                worksheet.Cells["I1"].Value = "Resolved By Name";
                worksheet.Cells["J1"].Value = "Resolved Date";
                worksheet.Cells["K1"].Value = "Resolved Comments";
                          
                using (var headerRange = worksheet.Cells[1, 1, 1, 11])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                }

                int row = 2;
                foreach (var ticket in ticketsList)
                {
                    worksheet.Cells[row, 1].Value = ticket.TicketNo;
                    worksheet.Cells[row, 2].Value = ticket.Category;
                    worksheet.Cells[row, 3].Value = ticket.EmployeeID;
                    worksheet.Cells[row, 4].Value = ticket.EmployeeName;
                    worksheet.Cells[row, 5].Value = ticket.Priority;
                    worksheet.Cells[row, 6].Value = ticket.Subject;
                    worksheet.Cells[row, 7].Value = ticket.Description;
                    worksheet.Cells[row, 8].Value = ticket.Status;
                    worksheet.Cells[row, 9].Value = ticket.ResolvedByName;
                    worksheet.Cells[row, 10].Value = ticket.ResolvedDate.HasValue
                                                    ? ticket.ResolvedDate.Value.ToString("dd-MMM-yyyy HH:mm")
                                                    : "N/A";
                    worksheet.Cells[row, 11].Value = ticket.Comment;
                    row++;
                }
                               
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
           
                string fileName = $"IT-TicketHistory-{DateTime.Now:dd-MM-yyyy}.xlsx";

                var excelBytes = excelPackage.GetAsByteArray();

                Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileName}\"");

                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }


        public ActionResult GetTicketDetailsByNumber(int ticketNo)
        {
            var ticket = _dbContext.IT_Ticket.FirstOrDefault(t => t.TicketNo == ticketNo);
            var json = JsonConvert.SerializeObject(ticket);
            return Json(json, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetTicketsByCategory(string category)
        {
            var tickets = _dbContext.IT_Ticket
                .Where(t => t.Category == category)
                .OrderByDescending(t => t.TicketNo)
                .ToList();

            return PartialView("~/Views/AdminDashboard/_TicketCategoryTable.cshtml", tickets);
        }

        [HttpGet]
        public ActionResult ExportSelectedTickets(string ticketNos)
        {
            if (string.IsNullOrWhiteSpace(ticketNos))
                return new HttpStatusCodeResult(400, "No tickets selected.");

            var ticketList = ticketNos.Split(',').Select(x => x.Trim()).ToList();

            var tickets = _dbContext.IT_Ticket
                .Where(t => ticketList.Contains(t.TicketNo.ToString()))
                .ToList();

            if (!tickets.Any())
                return new HttpStatusCodeResult(404, "No matching tickets found.");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Tickets");
                             
                worksheet.Cells["A1"].Value = "Ticket No";
                worksheet.Cells["B1"].Value = "Category";
                worksheet.Cells["C1"].Value = "Employee ID";
                worksheet.Cells["D1"].Value = "Employee Name";
                worksheet.Cells["E1"].Value = "Priority";
                worksheet.Cells["F1"].Value = "Subject";
                worksheet.Cells["G1"].Value = "Description";
                worksheet.Cells["H1"].Value = "Status";
                worksheet.Cells["I1"].Value = "Resolved By Name";
                worksheet.Cells["J1"].Value = "Resolved Date";
                worksheet.Cells["K1"].Value = "Resolved Comments";
           
                using (var headerRange = worksheet.Cells[1, 1, 1, 11])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                }
                               
                int row = 2;
                foreach (var ticket in tickets)
                {
                    worksheet.Cells[row, 1].Value = ticket.TicketNo;
                    worksheet.Cells[row, 2].Value = ticket.Category;
                    worksheet.Cells[row, 3].Value = ticket.EmployeeID;
                    worksheet.Cells[row, 4].Value = ticket.EmployeeName;
                    worksheet.Cells[row, 5].Value = ticket.Priority;
                    worksheet.Cells[row, 6].Value = ticket.Subject;
                    worksheet.Cells[row, 7].Value = ticket.Description;
                    worksheet.Cells[row, 8].Value = ticket.Status;
                    worksheet.Cells[row, 9].Value = ticket.ResolvedByName;
                    worksheet.Cells[row, 10].Value = ticket.ResolvedDate?.ToString("dd-MMM-yyyy hh:mm tt");
                    worksheet.Cells[row, 11].Value = ticket.Comment;
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
             
                string fileName = $"IT-Tickets-{DateTime.Now:dd-MM-yyyy}.xlsx";

                var excelBytes = package.GetAsByteArray();

                Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileName}\"");
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        [HttpPost]
        public JsonResult DeleteMultipleTickets(List<int> ticketNos)
        {
            if (ticketNos == null || !ticketNos.Any())
                return Json(new { success = false, message = "No tickets selected." });

            var ticketsToDelete = _dbContext.IT_Ticket
                .Where(t => ticketNos.Contains(t.TicketNo))
                .ToList();

            if (!ticketsToDelete.Any())
                return Json(new { success = false, message = "No matching tickets found." });

            _dbContext.IT_Ticket.RemoveRange(ticketsToDelete);
            _dbContext.SaveChanges();

            return Json(new { success = true, message = $"{ticketsToDelete.Count} ticket(s) deleted successfully." });
        }


    }
}