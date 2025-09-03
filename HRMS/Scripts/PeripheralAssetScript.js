$(document).ready(function () {
    // Step 1: Save and Next (Tab navigation)
    $(".otherassetsaveandnext").on("click", function () {
        let currentTab = $(this).closest(".tab-pane");
        let nextTab = currentTab.next(".tab-pane");

        if (nextTab.length) {
            $("#otherassetaddTab .active").removeClass("active");
            $("#otherassetadd-TabContent .tab-pane.active").removeClass("show active");

            let nextTabId = nextTab.attr("id");
            $('a[href="#' + nextTabId + '"]').addClass("active");
            $("#" + nextTabId).addClass("show active");
        }
    });

    // Step 2: Final Submit
    $(".otherassetadd-Update-final").on("click", function (e) {
        e.preventDefault();

        let formData = new FormData();

        // -------- Asset Info Tab --------
        formData.append("AssetID", $("#otherAssetID").val());
        formData.append("AssetType1", $("#otherAssetType").val());
        formData.append("AssetSerialNo1", $("#otherAssetSerialNumber").val());
        formData.append("Manufacturer", $("#otherAssetManufacture").val());
        formData.append("Model", $("#otherAssetModel").val());
        formData.append("WarrantyStartDate", $("#otherAssetWarrentyStartDate").val());
        formData.append("WarrantyEndDate", $("#otherAssetWarrentyEndDate").val());

        // -------- Image Uploads --------
        let mainImg = $("#otherAssetImage")[0]?.files[0]; // Main Image
        if (mainImg) {
            formData.append("AssetType1Image", mainImg);
        }

        let secondImg = $("#otherassetadd-file-upload-input")[0]?.files[0]; // Second Image
        if (secondImg) {
            formData.append("AssetMainImage", secondImg);
        }

        // -------- Purchase Info Tab --------
        formData.append("VendorName", $("#otherAssetPurchase-Vendorname").val());
        formData.append("PONumber", $("#otherAssetPurchase-PONumber").val());
        formData.append("PurchaseDate", $("#otherAssetPurchase-PurchaseDate").val());
        formData.append("InvoiceDate", $("#otherAssetPurchase-InvoiceDate").val());

        // -------- Allocate Info Tab --------
        formData.append("Location", $("#otherAssetAllocate-Location").val());

        let employeeDropdown = $("#otherAssetAllocate-Employee");
        let allocatedEmployeeID = employeeDropdown.val();               
        let allocatedEmployeeName = employeeDropdown.find("option:selected").text(); 

        formData.append("AllocatedEmployeeID", allocatedEmployeeID);
        formData.append("AllocatedEmployeeName", allocatedEmployeeName);
        
        let assignedByDropdown = $("#otherAssetAllocate-AssignedBy");
        let assignedByEmpID = assignedByDropdown.val(); // EmployeeID
        let assignedByName = assignedByDropdown.find("option:selected").text(); // EmployeeName

        formData.append("AssignedByEmpID", assignedByEmpID);
        formData.append("AssignedBy", assignedByName);

        formData.append("AssignedDate", $("#otherAssetAllocate-AssignedDate").val());
        formData.append("AllocatedStatus", $("#otherAssetAllocate-AllocateStatus").val());
        formData.append("Remarks", $("#otherAssetAllocate-Remarks").val());

        if ($("#otherAssetAllocate-AcknowledgeEmail").is(":checked")) {
            formData.append("sendack", "true");
        } else {
            formData.append("sendack", "false");
        }

        // -------- AJAX Call --------
        $.ajax({
            url: "/PeripheralAsset/AddAsset",
            type: "POST",
            data: formData,
            processData: false,
            contentType: false,
            beforeSend: function () {
                $(".show-progress").show();
            },
            success: function (response) {
                $(".show-progress").hide();

                if (response.success) {
                    $("#otherassetmodalMessage").html(
                        '<span style="color: green; font-weight: 600;">Asset saved successfully!</span>'
                    );
                } else {
                    $("#otherassetmodalMessage").html(
                        '<span style="color: red; font-weight: 600;">Error: ' + response.message + '</span>'
                    );
                }

                $("#otherAssetmessageModal").modal("show");
            },
            error: function (xhr, status, error) {
                $(".show-progress").hide();
                $("#otherassetmodalMessage").html(
                    '<span style="color: red; font-weight: 600;">An error occurred: ' + error + '</span>'
                );
                $("#otherAssetmessageModal").modal("show");
            }
        });

        // ✅ Refresh or close button action
        $(document).on("click", ".btn-otherasset-refreshpage", function () {
            location.reload();
        });
    });

});



function fetchEmployeesByLocation(selectedLocation) {
    if (selectedLocation) {
        $.ajax({
            url: '/PeripheralAsset/GetEmployeesByLocationAsset',
            type: 'GET',
            data: { Location: selectedLocation },
            success: function (data) {
                const employeeDropdown = $('#otherAssetAllocate-Employee'); 
                employeeDropdown.empty(); 
                
                employeeDropdown.append('<option value="" disabled selected hidden>Select Employee</option>');
                
                data.forEach(function (emp) {
                    employeeDropdown.append(new Option(emp.EmployeeName, emp.EmployeeID));
                });
            },
            error: function (error) {
                console.error("Error fetching employees:", error);
            }
        });
    }
}
