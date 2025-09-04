using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models.ITsupport
{
    public class PeripheralAssetModel
    {     
        public List<emp_info> ITEmployees { get; set; } = new List<emp_info>();
        public OtherAsset EditAssets { get; set; } = new OtherAsset();
        public List<emp_info> Employees { get; set; } = new List<emp_info>();

        public List<VendorList> allVendors { get; set; } = new List<VendorList>();

        public VendorList VendorInfo { get; set; } = new VendorList();

        public emp_info AllocatedEmpInfo { get; set; } = new emp_info();

        public List<otherAssetTransfer> AssetTransfers { get; set; } = new List<otherAssetTransfer>();

        public List<emp_info> AssetTransferEmployees { get; set; } = new List<emp_info>();

       

    }
    public class OtherAssetListModel
    {
        public List<OtherAsset> Assets { get; set; } = new List<OtherAsset>();
        public int TotalAssets { get; set; } = 0;

        public int AssetsInUse { get; set; } = 0;

        public int AssetsInScrap { get; set; } = 0;

        public int HydAssets { get; set; } = 0;

        public int MaduraiAssets { get; set; } = 0;

        public PeripheralAssetModel OtherAssetModel = new PeripheralAssetModel();

        public List<emp_info> Employees { get; set; } = new List<emp_info>();

        public emp_info SelectedEmp { get; set; } = new emp_info();

    }
    

}