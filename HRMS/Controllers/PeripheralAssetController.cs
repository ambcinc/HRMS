using HRMS.Helpers;
using HRMS.Models;
using HRMS.Models.Employee;
using HRMS.Models.ITsupport;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRMS.Controllers
{
    using static HRMS.Helpers.PartialViewHelper;
    public class PeripheralAssetController : Controller
    {
        private readonly HRMS_EntityFramework _dbContext;

        public PeripheralAssetController()
        {
            _dbContext = new HRMS_EntityFramework();  // ✅ Your main DbContext
        }

        public ActionResult Index()
        {
            var model = new OtherAssetListModel();
            
            model.Assets = _dbContext.OtherAssets
                .OrderByDescending(x => x.CreatedDate)
                .ToList();
           
            model.TotalAssets = model.Assets.Count();
            model.AssetsInUse = model.Assets.Count(x => x.AllocatedStatus.Trim() == "Assigned");
            model.AssetsInScrap = model.Assets.Count(x => x.AllocatedStatus.Trim() == "Scrap");
            model.HydAssets = model.Assets.Count(x => x.AllocatedStatus.Trim() == "Assigned" && x.Location.Trim() == "Hyderabad");
            model.MaduraiAssets = model.Assets.Count(x => x.AllocatedStatus.Trim() == "Assigned" && x.Location.Trim() == "Madurai");
                       
            model.OtherAssetModel.Employees = _dbContext.emp_info
                .Where(x => x.EmployeeStatus == "Active")
                .ToList();

            model.OtherAssetModel.allVendors = _dbContext.VendorLists
                .Where(x => x.Status == "Approved")
                .ToList();

            model.OtherAssetModel.ITEmployees = _dbContext.emp_info
                .Where(x => x.EmployeeStatus == "Active" && x.Department.Contains("IT Support"))
                .ToList();

            return View("~/Views/Itsupport/PeripheralAssetList.cshtml", model);
        }


        [HttpGet]

        public ActionResult AddAsset(int sno = 0)
        {

            var model = new PeripheralAssetModel();

            model.Employees = _dbContext.emp_info.Where(x => x.EmployeeStatus == "Active").ToList();
            model.ITEmployees = _dbContext.emp_info.Where(x => x.EmployeeStatus == "Active" && x.Department.Contains("IT Support")).ToList();
            model.allVendors = _dbContext.VendorLists.Where(x => x.Status == "Approved").ToList();
            if (sno != 0)
            {
                model.EditAssets = _dbContext.OtherAssets.Where(x => x.SNo == sno).FirstOrDefault();
            }

            return View("~/Views/Itsupport/PeripheralAssetAdd.cshtml", model);   
            
            
        }

        [HttpPost]
        public ActionResult SaveAsset()
        {
            try
            {
                var asset = new OtherAsset
                {
                    AssetID = Request.Form["AssetID"],
                    AllocatedEmployeeName = Request.Form["AllocatedEmployeeName"],
                    AllocatedEmployeeID = Request.Form["AllocatedEmployeeID"],
                    Location = Request.Form["Location"],
                    AllocatedStatus = Request.Form["AllocatedStatus"],
                    AssignedBy = Request.Form["AssignedBy"],
                    AssignedByEmpID = Request.Form["AssignedByEmpID"],
                    Remarks = Request.Form["Remarks"],
                    AssetType1 = Request.Form["AssetType1"],
                    AssetSerialNo1 = Request.Form["AssetSerialNo1"],
                    Manufacturer = Request.Form["Manufacturer"],
                    Model = Request.Form["Model"],
                    VendorName = Request.Form["VendorName"],
                    PONumber = Request.Form["PONumber"],
                    CreatedBy = User.Identity.Name,
                    CreatedDate = DateTime.Now
                };

                // Parse dates safely
                DateTime tempDate;
                if (DateTime.TryParse(Request.Form["WarrantyStartDate"], out tempDate))
                    asset.WarrantyStartDate = tempDate;
                if (DateTime.TryParse(Request.Form["WarrantyEndDate"], out tempDate))
                    asset.WarrantyEndDate = tempDate;
                if (DateTime.TryParse(Request.Form["PurchaseDate"], out tempDate))
                    asset.PurchaseDate = tempDate;
                if (DateTime.TryParse(Request.Form["InvoiceDate"], out tempDate))
                    asset.InvoiceDate = tempDate;
                if (DateTime.TryParse(Request.Form["AssignedDate"], out tempDate))
                    asset.AssignedDate = tempDate;

                // File uploads with helper
                var mainImage = Request.Files["AssetMainImage"];
                if (mainImage != null && mainImage.ContentLength > 0)
                    asset.AssetMainImage = SaveFile(mainImage, asset.AssetID);

                var type1Image = Request.Files["AssetType1Image"];
                if (type1Image != null && type1Image.ContentLength > 0)
                    asset.AssetType1Image = SaveFile(type1Image, asset.AssetID);

                // Save to DB
                _dbContext.OtherAssets.Add(asset);
                _dbContext.SaveChanges();

                return Json(new { success = true, message = "Asset saved successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        private string SaveFile(HttpPostedFileBase file, string assetID)
        {
            if (file != null && file.ContentLength > 0)
            {
                // Base folder from config
                var ticketingFolderPath = ConfigurationManager.AppSettings["TicketingFolderPath"];
                string assetsFolderPath = Path.Combine(ticketingFolderPath, "Assets");

                if (!Directory.Exists(assetsFolderPath))
                    Directory.CreateDirectory(assetsFolderPath);

                // Create subfolder for this asset
                var assetFolderID = assetID.Contains("#") ? assetID.Split('#')[1] : assetID;
                string assetFolderPath = Path.Combine(assetsFolderPath, assetFolderID);

                if (!Directory.Exists(assetFolderPath))
                    Directory.CreateDirectory(assetFolderPath);

                // Full physical path
                string filePath = Path.Combine(assetFolderPath, Path.GetFileName(file.FileName));
                file.SaveAs(filePath);

                // ✅ Only return filename, store folder info separately if needed
                return file.FileName;
            }
            return null;
        }

        [HttpGet]
        public JsonResult GetEmployeesByLocation(string Location)
        {
            var emmployees = _dbContext.emp_info.Where(x => x.EmployeeStatus == "Active" && x.Location == Location).ToList();
            return Json(emmployees, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetEmployeesByLocationAsset(string Location)
        {
            var employees = _dbContext.emp_info
                             .Where(x => x.EmployeeStatus == "Active" && x.Location == Location)
                             .Select(x => new { x.EmployeeID, x.EmployeeName })
                             .ToList();

            return Json(employees, JsonRequestBehavior.AllowGet);
        }        

        public ActionResult AssetView(int sno = 0)
        {
            var model = new PeripheralAssetModel();

            if (sno != 0)
            {
                model.EditAssets = _dbContext.OtherAssets.Where(x => x.SNo == sno).FirstOrDefault();

                if (model.EditAssets != null)
                {
                    model.AssetTransfers = _dbContext.otherAssetTransfers.Where(x => x.AssetID == model.EditAssets.AssetID).ToList();

                    int venderNumber = !string.IsNullOrWhiteSpace(model.EditAssets.VendorName) && model.EditAssets.VendorName != "null" ? System.Convert.ToInt32(model.EditAssets.VendorName) : 0;
                    model.VendorInfo = _dbContext.VendorLists.Where(x => x.VedorID == venderNumber).FirstOrDefault();

                    foreach (var assetTransfer in model.AssetTransfers)
                    {
                        var assetTransferEmp = _dbContext.emp_info.Where(x => x.EmployeeID == assetTransfer.AllocatedEmpID).FirstOrDefault();
                        model.AssetTransferEmployees.Add(assetTransferEmp);
                    }
                    model.AllocatedEmpInfo = _dbContext.emp_info.Where(x => x.EmployeeID == model.EditAssets.AllocatedEmployeeID).FirstOrDefault();
                }
            }

            return View("~/Views/Itsupport/PeripheralAssetView.cshtml", model);
        }

        public ActionResult AssetTransfer(int sno = 0)
        {
            var model = new PeripheralAssetModel();

            var employees = _dbContext.emp_info.Where(x => x.EmployeeStatus == "Active");
            model.Employees = employees.ToList();
            model.ITEmployees = _dbContext.emp_info.Where(x => x.Department.Contains("IT Support")).ToList();
            if (sno != 0)
            {
                model.EditAssets = _dbContext.OtherAssets.Where(x => x.SNo == sno).FirstOrDefault();
                if (model.EditAssets != null)
                {
                    model.AllocatedEmpInfo = model.Employees.Where(x => x.EmployeeID == model.EditAssets.AllocatedEmployeeID).FirstOrDefault();
                }


            }

            return Json(JsonConvert.SerializeObject(model), JsonRequestBehavior.AllowGet);
        }


        public JsonResult AssetTransferSubmit(AssetTransferPostModel assetTransferPostModel)
        {
            var jsonResponse = new JsonResponse();
            try
            {
                var cuserContext = SiteContext.GetCurrentUserContext();
                var model = new PeripheralAssetModel();

                if (assetTransferPostModel.sno != 0)
                {
                    var transerAssetRecord = _dbContext.OtherAssets.Where(x => x.SNo == assetTransferPostModel.sno).FirstOrDefault(); ;
                    model.EditAssets = transerAssetRecord;
                    if (model.EditAssets != null)
                    {
                        model.AllocatedEmpInfo = model.Employees.Where(x => x.EmployeeID == model.EditAssets.AllocatedEmployeeID).FirstOrDefault();

                        var assetTransferModel = new otherAssetTransfer();
                        assetTransferModel.AssetID = model.EditAssets.AssetID;
                        assetTransferModel.AllocatedEmpID = assetTransferPostModel.allocatedempid;
                        assetTransferModel.AllocatedEmpName = assetTransferPostModel.allocatedempname;
                        assetTransferModel.AssignedByEmpID = assetTransferPostModel.assignedbyid;
                        assetTransferModel.AssignedByName = assetTransferPostModel.assignedbyname;
                        assetTransferModel.Location = assetTransferPostModel.location;
                        assetTransferModel.AssignedDate = string.IsNullOrWhiteSpace(assetTransferPostModel.transferdate) ? (DateTime?)null : System.Convert.ToDateTime(assetTransferPostModel.transferdate);
                        assetTransferModel.CreatedBy = cuserContext.EmpInfo.EmployeeName;
                        assetTransferModel.CreatedDate = DateTime.Now;
                        _dbContext.otherAssetTransfers.Add(assetTransferModel);
                        _dbContext.SaveChanges();

                        jsonResponse.StatusCode = 200;
                        jsonResponse.Message = "Asset transferred successfully!";

                        transerAssetRecord.AllocatedEmployeeID = assetTransferPostModel.allocatedempid;
                        transerAssetRecord.AllocatedEmployeeName = assetTransferPostModel.allocatedempname;
                        transerAssetRecord.AssignedBy = assetTransferPostModel.assignedbyname;
                        transerAssetRecord.AssignedByEmpID = assetTransferPostModel.assignedbyid;
                        transerAssetRecord.AssignedDate = string.IsNullOrWhiteSpace(assetTransferPostModel.transferdate) ? (DateTime?)null : System.Convert.ToDateTime(assetTransferPostModel.transferdate);
                        transerAssetRecord.AllocatedStatus = "Assigned";
                        transerAssetRecord.Location = assetTransferPostModel.location;
                        transerAssetRecord.UpdatedBy = cuserContext.EmpInfo.EmployeeName;
                        transerAssetRecord.UpdatedDate = DateTime.Now;



                        var newNotification = new Notification
                        {
                            NotificationDate = DateTime.Now,
                            NotificationFromName = transerAssetRecord.AssignedBy,
                            NotificationFromID = transerAssetRecord.AssignedByEmpID,
                            NotificationToName = transerAssetRecord.AllocatedEmployeeName,
                            NotificationToID = assetTransferPostModel.allocatedempid,
                            NotificationType = "Asset",
                            ReferenceNumber = assetTransferModel.AssetID,
                            Status = transerAssetRecord.AllocatedStatus,
                            Comments = "",
                            CreatedDate = DateTime.Now
                        };

                        _dbContext.Notifications.Add(newNotification);
                        _dbContext.SaveChanges();
                        // Prepare the email
                        var emailSubject = $"Asset allocation Confirmation: [" + transerAssetRecord.AssetID + "]";
                        var emailBody = RenderPartialToString(this, "OtherAssetCreationEmail", model.EditAssets, ViewData, TempData);

                        var allocatedEmp = !string.IsNullOrWhiteSpace(transerAssetRecord.AllocatedEmployeeID) ?
                             _dbContext.emp_info.Where(x => x.EmployeeID == transerAssetRecord.AllocatedEmployeeID).FirstOrDefault()
                             : null;

                        var toemail = "";

                        if (allocatedEmp != null)
                        {
                            toemail = allocatedEmp.OfficalEmailid + "," + ConfigurationManager.AppSettings["AssetEmailTo"];
                        }
                        else
                        {
                            toemail = ConfigurationManager.AppSettings["AssetEmailTo"];
                        }

                        var emailRequest = new EmailRequest()
                        {
                            Body = emailBody,
                            ToEmail = toemail,
                            CCEmail = ConfigurationManager.AppSettings["AssetEmailCC"],
                            Subject = emailSubject
                        };

                        var sendNotification = EMailHelper.SendEmail(emailRequest);

                    }
                }

                return Json(jsonResponse, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                jsonResponse.StatusCode = 500;
                jsonResponse.Message = ex.Message;
                return Json(jsonResponse, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult DeleteAsset(int sno = 0)
        {
            var jsonResponse = new JsonResponse();
            try
            {
                if (sno != 0)
                {
                    var deleteAsset = _dbContext.OtherAssets.Where(x => x.SNo == sno).FirstOrDefault();
                    if (deleteAsset != null)
                    {
                        _dbContext.OtherAssets.Remove(deleteAsset);
                    }
                    _dbContext.SaveChanges();
                    jsonResponse.StatusCode = 200;
                    jsonResponse.Message = "Asset Deleted successfully!";

                }
                return Json(jsonResponse, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                jsonResponse.StatusCode = 500;
                jsonResponse.Message = ex.Message;
                return Json(jsonResponse, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult ExportSelectedAssets(List<int> selectedAssetIds)
        {
            // Fetch the selected assets from the database
            var assets = _dbContext.OtherAssets
                    .Where(a => selectedAssetIds.Contains(a.SNo))
                    .ToList();

            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                var worksheet = excelPackage.Workbook.Worksheets.Add("Assets");

                // Add header row
                worksheet.Cells[1, 1].Value = "Asset ID";
                worksheet.Cells[1, 2].Value = "Allocated Employee Name";
                worksheet.Cells[1, 3].Value = "Allocated Employee ID";
                worksheet.Cells[1, 4].Value = "Location";
                worksheet.Cells[1, 5].Value = "Allocated Status";
                worksheet.Cells[1, 6].Value = "Assigned By";
                worksheet.Cells[1, 7].Value = "Assigned By Employee ID";
                worksheet.Cells[1, 8].Value = "Assigned Date";
                worksheet.Cells[1, 9].Value = "Remarks";
                worksheet.Cells[1, 10].Value = "Asset Type 1";
                worksheet.Cells[1, 11].Value = "Asset Serial No 1";
                worksheet.Cells[1, 12].Value = "Manufacturer";
                worksheet.Cells[1, 13].Value = "Model";
                worksheet.Cells[1, 14].Value = "Warranty Start Date";
                worksheet.Cells[1, 15].Value = "Warranty End Date";
                worksheet.Cells[1, 16].Value = "Asset Main Image";
                worksheet.Cells[1, 17].Value = "Asset Type1 Image";
                worksheet.Cells[1, 18].Value = "Vendor Name";
                worksheet.Cells[1, 19].Value = "PO Number";
                worksheet.Cells[1, 20].Value = "Purchase Date";
                worksheet.Cells[1, 21].Value = "Invoice Date";
                worksheet.Cells[1, 22].Value = "Updated By";
                worksheet.Cells[1, 23].Value = "Updated Date";
                worksheet.Cells[1, 24].Value = "Created By";
                worksheet.Cells[1, 25].Value = "Created Date";

                // Styling the header row
                using (var range = worksheet.Cells[1, 1, 1, 25])
                {
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.SkyBlue);
                    range.Style.Font.Color.SetColor(Color.White);
                    range.Style.Font.Bold = true;
                }

                // Add data rows
                for (int i = 0; i < assets.Count; i++)
                {
                    var row = i + 2;
                    worksheet.Cells[row, 1].Value = assets[i].AssetID;
                    worksheet.Cells[row, 2].Value = assets[i].AllocatedEmployeeName;
                    worksheet.Cells[row, 3].Value = assets[i].AllocatedEmployeeID;
                    worksheet.Cells[row, 4].Value = assets[i].Location;
                    worksheet.Cells[row, 5].Value = assets[i].AllocatedStatus;
                    worksheet.Cells[row, 6].Value = assets[i].AssignedBy;
                    worksheet.Cells[row, 7].Value = assets[i].AssignedByEmpID;
                    worksheet.Cells[row, 8].Value = assets[i].AssignedDate?.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 9].Value = assets[i].Remarks;
                    worksheet.Cells[row, 10].Value = assets[i].AssetType1;
                    worksheet.Cells[row, 11].Value = assets[i].AssetSerialNo1;
                    worksheet.Cells[row, 12].Value = assets[i].Manufacturer;
                    worksheet.Cells[row, 13].Value = assets[i].Model;
                    worksheet.Cells[row, 14].Value = assets[i].WarrantyStartDate?.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 15].Value = assets[i].WarrantyEndDate?.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 16].Value = assets[i].AssetMainImage;
                    worksheet.Cells[row, 17].Value = assets[i].AssetType1Image;
                    worksheet.Cells[row, 18].Value = assets[i].VendorName;
                    worksheet.Cells[row, 19].Value = assets[i].PONumber;
                    worksheet.Cells[row, 20].Value = assets[i].PurchaseDate?.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 21].Value = assets[i].InvoiceDate?.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 22].Value = assets[i].UpdatedBy;
                    worksheet.Cells[row, 23].Value = assets[i].UpdatedDate?.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 24].Value = assets[i].CreatedBy;
                    worksheet.Cells[row, 25].Value = assets[i].CreatedDate?.ToString("yyyy-MM-dd");
                }

                // Return the generated Excel file
                var stream = new MemoryStream();
                excelPackage.SaveAs(stream);
                stream.Position = 0;

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SelectedAssets.xlsx");
            }
        }


        [HttpPost]
        public JsonResult DeleteSelectedAssets(List<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                return Json(new { success = false, message = "No asset IDs provided." });
            }

            try
            {
                using (var db = new HRMS_EntityFramework()) // ✅ your DbContext
                {
                    // Assuming AssetID is a string column in your Assets table
                    var assetsToDelete = db.OtherAssets.Where(a => ids.Contains(a.SNo)).ToList();

                    if (assetsToDelete.Any())
                    {
                        db.OtherAssets.RemoveRange(assetsToDelete);
                        db.SaveChanges();

                        return Json(new { success = true, message = "Selected assets deleted successfully." });
                    }

                    return Json(new { success = false, message = "No matching assets found." });
                }
            }
            catch (Exception ex)
            {
                // Log ex if needed
                return Json(new { success = false, message = "Error deleting assets: " + ex.Message });
            }
        }
        public ActionResult BulkImport()
        {                      
            return View("~/Views/Itsupport/OtherAssetBulkImport.cshtml");
        }

        [HttpPost]
        public JsonResult AssetImport(HttpPostedFileBase file)
        {
                var cuserContext = SiteContext.GetCurrentUserContext();
                var model = new JsonResponse();

                try
                {
                    // Check if a file is uploaded
                    if (file != null && file.ContentLength > 0)
                    {
                        List<OtherAsset> assetList = new List<OtherAsset>();

                        using (ExcelPackage package = new ExcelPackage(file.InputStream))
                        {
                            ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                            DataTable dt = new DataTable();

                            // Get column headers from the first row
                            int colCount = worksheet.Dimension.End.Column;
                            for (int col = 1; col <= colCount; col++)
                            {
                                dt.Columns.Add(worksheet.Cells[1, col].Value.ToString());
                            }

                            // Loop through each row starting from the second row
                            int rowCount = worksheet.Dimension.End.Row;
                            for (int row = 2; row <= rowCount; row++)
                            {
                                bool isEmptyRow = true;
                                for (int col = 1; col <= colCount; col++)
                                {
                                    if (worksheet.Cells[row, col].Value != null)
                                    {
                                        isEmptyRow = false;
                                        break;
                                    }
                                }

                                if (isEmptyRow)
                                {
                                    continue;
                                }

                                DataRow dataRow = dt.NewRow();
                                for (int col = 1; col <= colCount; col++)
                                {
                                    dataRow[col - 1] = worksheet.Cells[row, col].Value;
                                }

                                dt.Rows.Add(dataRow);

                                // Map DataRow to Asset object
                                OtherAsset asset = new OtherAsset
                                {
                                    AssetID = dataRow["AssetID"].ToString(),
                                    AllocatedEmployeeName = dataRow["AllocatedEmployeeName"].ToString(),
                                    AllocatedEmployeeID = dataRow["AllocatedEmployeeID"].ToString(),
                                    Location = dataRow["Location"].ToString(),
                                    AllocatedStatus = dataRow["AllocatedStatus"].ToString(),
                                    AssignedBy = dataRow["AssignedBy"].ToString(),
                                    AssignedByEmpID = dataRow["AssignedByEmpID"].ToString(),
                                    AssignedDate = string.IsNullOrWhiteSpace(dataRow["AssignedDate"].ToString()) ? (DateTime?)null : Convert.ToDateTime(dataRow["AssignedDate"]),
                                    Remarks = dataRow["Remarks"].ToString(),
                                    AssetType1 = dataRow["AssetType1"].ToString(),
                                    AssetSerialNo1 = dataRow["AssetSerialNo1"].ToString(),                                   
                                    Manufacturer = dataRow["Manufacturer"].ToString(),
                                    Model = dataRow["Model"].ToString(),                                   
                                    WarrantyStartDate = string.IsNullOrWhiteSpace(dataRow["WarrantyStartDate"].ToString()) ? (DateTime?)null : Convert.ToDateTime(dataRow["WarrantyStartDate"]),
                                    WarrantyEndDate = string.IsNullOrWhiteSpace(dataRow["WarrantyEndDate"].ToString()) ? (DateTime?)null : Convert.ToDateTime(dataRow["WarrantyEndDate"]),
                                    VendorName = dataRow["VendorName"].ToString(),
                                    PONumber = dataRow["PONumber"].ToString(),
                                    PurchaseDate = string.IsNullOrWhiteSpace(dataRow["PurchaseDate"].ToString()) ? (DateTime?)null : Convert.ToDateTime(dataRow["PurchaseDate"]),
                                    InvoiceDate = string.IsNullOrWhiteSpace(dataRow["InvoiceDate"].ToString()) ? (DateTime?)null : Convert.ToDateTime(dataRow["InvoiceDate"]),
                                    CreatedBy = cuserContext.EmpInfo.EmployeeName,
                                    CreatedDate = DateTime.Now
                                };

                                assetList.Add(asset);
                            }
                        }

                        if (assetList.Count > 0)
                        {
                            using (var context = new HRMS_EntityFramework())
                            {
                                context.OtherAssets.AddRange(assetList);
                                context.SaveChanges();

                                model.Message = "Assets imported successfully";
                                model.StatusCode = 200;
                            }
                        }
                    }



                    return Json(model, JsonRequestBehavior.AllowGet);
                }

                catch (Exception ex)
                {
                    model = ErrorHelper.CaptureError(ex);
                    return Json(model, JsonRequestBehavior.AllowGet);
                }
            
        }

    }

}