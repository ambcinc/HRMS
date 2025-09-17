$(document).ready(function () {   
    $(".otherassetsaveandnext").on("click", function (e) {
        e.preventDefault();
        let isValid = true;

        const assetID = $('#otherAssetID');
        if (assetID.val().trim() === "") { assetID.addClass('is-invalid'); isValid = false; }
        else { assetID.removeClass('is-invalid'); }

        const manufacture = $('#otherAssetManufacture');
        if (manufacture.val().trim() === "") { manufacture.addClass('is-invalid'); isValid = false; }
        else { manufacture.removeClass('is-invalid'); }

        const model = $('#otherAssetModel');
        if (model.val().trim() === "") { model.addClass('is-invalid'); isValid = false; }
        else { model.removeClass('is-invalid'); }

        const serialNumber = $('#otherAssetSerialNumber'); 
        if (serialNumber.val().trim() === "") { serialNumber.addClass('is-invalid'); isValid = false; }
        else { serialNumber.removeClass('is-invalid'); }

        const warrentyStartDate = $('#otherAssetWarrentyStartDate');
        if (!warrentyStartDate.val()) {
            warrentyStartDate.addClass('is-invalid'); isValid = false;
        } else { warrentyStartDate.removeClass('is-invalid'); }

        const warrentyEndDate = $('#otherAssetWarrentyEndDate');
        if (!warrentyEndDate.val()) {
            warrentyEndDate.addClass('is-invalid'); isValid = false;
        } else { warrentyEndDate.removeClass('is-invalid'); }

        const assetType = $('#otherAssetType');
        if (!assetType.val()) { assetType.addClass('is-invalid'); isValid = false; }
        else { assetType.removeClass('is-invalid'); }

        if (isValid) {
            $('#tab2-link').click();
        } else {
            $('html, body').animate({ scrollTop: $('.is-invalid:first').offset().top - 50 }, 500);
        }
    });

    $('.otherassetadd-purchaseinfo-Update').click(function (e) {
        e.preventDefault();
        $('#tab3-link').click();
    });

   
    $(".otherassetadd-Update-final").on("click", function (e) {
        e.preventDefault();
        let isValid = true;

        const AllocateStatus = $('#otherAssetAllocate-AllocateStatus');
        if (!AllocateStatus.val()) {
            AllocateStatus.addClass('is-invalid'); isValid = false;
        } else { AllocateStatus.removeClass('is-invalid'); }

        if (!isValid) { return; }


        let formData = new FormData();

        // -------- Asset Info Tab --------
        formData.append("AssetID", $("#otherAssetID").val());
        formData.append("AssetType1", $("#otherAssetType").val());
        formData.append("AssetSerialNo1", $("#otherAssetSerialNumber").val());
        formData.append("Manufacturer", $("#otherAssetManufacture").val());
        formData.append("Model", $("#otherAssetModel").val());
        formData.append("WarrantyStartDate", $("#otherAssetWarrentyStartDate").val());
        formData.append("WarrantyEndDate", $("#otherAssetWarrentyEndDate").val());

        
        let mainImg = $("#otherassetadd-file-upload-input")[0]?.files[0];
        if (mainImg) {
            formData.append("AssetMainImage", mainImg);
        }

        let secondImg = $("#otherAssetImage")[0]?.files[0]; 
        if (secondImg) {
            formData.append("AssetType1Image", secondImg);
        }
                
        formData.append("VendorName", $("#otherAssetPurchase-Vendorname").val());
        formData.append("PONumber", $("#otherAssetPurchase-PONumber").val());
        formData.append("PurchaseDate", $("#otherAssetPurchase-PurchaseDate").val());
        formData.append("InvoiceDate", $("#otherAssetPurchase-InvoiceDate").val());       
        formData.append("Location", $("#otherAssetAllocate-Location").val());

        let employeeDropdown = $("#otherAssetAllocate-Employee");
        let allocatedEmployeeID = employeeDropdown.val();               
        let allocatedEmployeeName = employeeDropdown.find("option:selected").text(); 

        formData.append("AllocatedEmployeeID", allocatedEmployeeID);
        formData.append("AllocatedEmployeeName", allocatedEmployeeName);
        
        let assignedByDropdown = $("#otherAssetAllocate-AssignedBy");
        let assignedByEmpID = assignedByDropdown.val(); 
        let assignedByName = assignedByDropdown.find("option:selected").text();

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

        $.ajax({
            url: "/PeripheralAsset/SaveAsset",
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
