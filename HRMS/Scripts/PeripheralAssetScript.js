$(document).ready(function () {   
    $(".otherassetsaveandnext").on("click", function (e) {
        e.preventDefault();
        let isValid = true;

        function validateField(field) {
            if ($.trim(field.val()) === "") {
                field.removeClass("is-valid").addClass("is-invalid");
                return false;
            } else {
                field.removeClass("is-invalid").addClass("is-valid");
                return true;
            }
        }

        isValid &= validateField($('#otherAssetID'));
        isValid &= validateField($('#otherAssetManufacture'));
        isValid &= validateField($('#otherAssetModel'));
        isValid &= validateField($('#otherAssetSerialNumber'));
        isValid &= validateField($('#otherAssetWarrentyStartDate'));
        isValid &= validateField($('#otherAssetWarrentyEndDate'));

        const assetType = $('#otherAssetType');
        if (!assetType.val()) {
            assetType.removeClass("is-valid").addClass("is-invalid");
            isValid = false;
        } else {
            assetType.removeClass("is-invalid").addClass("is-valid");
        }

        if (isValid) {
            $('#tab2-link').click();
        } else {
            let firstInvalid = $('.is-invalid:first');
            if (firstInvalid.length) {
                $('html, body').animate({
                    scrollTop: firstInvalid.offset().top - 50
                }, 500);
            }
        }
    });


    $(document).on("input change", "#otherAssetID, #otherAssetManufacture, #otherAssetModel, #otherAssetSerialNumber, #otherAssetWarrentyStartDate, #otherAssetWarrentyEndDate, #otherAssetType", function () {
        if ($.trim($(this).val()) === "") {
            $(this).removeClass("is-valid").addClass("is-invalid");
        } else {
            $(this).removeClass("is-invalid").addClass("is-valid");
        }
    });

    $('.otherassetadd-purchaseinfo-Update').click(function (e) {
        e.preventDefault();
        $('#tab3-link').click();
    });

    $(document).on("change input", "#otherAssetAllocate-AllocateStatus", function () {
        if ($(this).val()) {
            $(this).removeClass("is-invalid").addClass("is-valid");
        } else {
            $(this).removeClass("is-valid").addClass("is-invalid");
        }
    });

   
    $(".otherassetadd-Update-final").on("click", function (e) {
        e.preventDefault();
        let isValid = true;

        const AllocateStatus = $('#otherAssetAllocate-AllocateStatus');
        if (!AllocateStatus.val()) {
            AllocateStatus.removeClass('is-valid').addClass('is-invalid');
            isValid = false;
        } else {
            AllocateStatus.removeClass('is-invalid').addClass('is-valid');
        }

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
