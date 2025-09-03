using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models.ITsupport
{
    public class PeripheralAssetModel
    {
        public string AssetID { get; set; }
        public string AssetType1 { get; set; }
        public string AssetSerialNo1 { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public DateTime? WarrantyStartDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }
        public string VendorName { get; set; }
        public string PONumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string Location { get; set; }
        public string AllocatedEmployeeName { get; set; }
        public string AllocatedEmployeeID { get; set; }
        public string AssignedBy { get; set; }
        public string AssignedByEmpID { get; set; }
        public DateTime? AssignedDate { get; set; }
        public string AllocatedStatus { get; set; }
        public string Remarks { get; set; }

        public List<emp_info> ITEmployees { get; set; } = new List<emp_info>();
        public OtherAsset EditAssets { get; set; } = new OtherAsset();
        public List<emp_info> Employees { get; set; } = new List<emp_info>();

        public List<VendorList> allVendors { get; set; } = new List<VendorList>();

    }


}