$(document).ready(function () {
    $('#AssetAllocate-Employee').select2();
    $("#AssetImage").change(function (e) {
        $('.edit-AssetType1Image').hide();
        for (var i = 0; i < e.originalEvent.srcElement.files.length; i++) {
            var file = e.originalEvent.srcElement.files[i];
            var img = document.createElement("img");
            var reader = new FileReader();
            reader.onloadend = function () {
                img.src = reader.result;
            }
            reader.readAsDataURL(file);
            $("#AssetImage").after(img);
            $(".admin-asset-add .AssetType-block .upload-btn-wrapper img").after("<span class='uploaded-image-close'><i class='fa fa-times-circle' aria-hidden='true'></i></span>");
        }
    });

    $("#AssetImage-1").change(function (e) {
        $('.edit-AssetType2Image').hide();
        for (var i = 0; i < e.originalEvent.srcElement.files.length; i++) {
            var file = e.originalEvent.srcElement.files[i];
            var img = document.createElement("img");
            var reader = new FileReader();
            reader.onloadend = function () {
                img.src = reader.result;
            }
            reader.readAsDataURL(file);
            $("#AssetImage-1").after(img);
            $(".admin-asset-add .AssetType-block-1 .upload-btn-wrapper img").after("<span class='uploaded-image-close-1'><i class='fa fa-times-circle' aria-hidden='true'></i></span>");
        }
    });

    $("#AssetImage-2").change(function (e) {
        $('.edit-AssetType3Image').hide();
        for (var i = 0; i < e.originalEvent.srcElement.files.length; i++) {
            var file = e.originalEvent.srcElement.files[i];
            var img = document.createElement("img");
            var reader = new FileReader();
            reader.onloadend = function () {
                img.src = reader.result;
            }
            reader.readAsDataURL(file);
            $("#AssetImage-2").after(img);
            $(".admin-asset-add .AssetType-block-2 .upload-btn-wrapper img").after("<span class='uploaded-image-close-2'><i class='fa fa-times-circle' aria-hidden='true'></i></span>");
        }
    });

    $("#AssetImage-3").change(function (e) {
        $('.edit-AssetType4Image').hide();
        for (var i = 0; i < e.originalEvent.srcElement.files.length; i++) {
            var file = e.originalEvent.srcElement.files[i];
            var img = document.createElement("img");
            var reader = new FileReader();
            reader.onloadend = function () {
                img.src = reader.result;
            }
            reader.readAsDataURL(file);
            $("#AssetImage-3").after(img);
            $(".admin-asset-add .AssetType-block-3 .upload-btn-wrapper img").after("<span class='uploaded-image-close-3'><i class='fa fa-times-circle' aria-hidden='true'></i></span>");
        }
    });

    $("#AssetImage-4").change(function (e) {
        $('.edit-AssetType5Image').hide();
        for (var i = 0; i < e.originalEvent.srcElement.files.length; i++) {
            var file = e.originalEvent.srcElement.files[i];
            var img = document.createElement("img");
            var reader = new FileReader();
            reader.onloadend = function () {
                img.src = reader.result;
            }
            reader.readAsDataURL(file);
            $("#AssetImage-4").after(img);
            $(".admin-asset-add .AssetType-block-4 .upload-btn-wrapper img").after("<span class='uploaded-image-close-4'><i class='fa fa-times-circle' aria-hidden='true'></i></span>");
        }
    });

    $("#AssetImage-5").change(function (e) {
        $('.edit-AssetType6Image').hide();
        for (var i = 0; i < e.originalEvent.srcElement.files.length; i++) {
            var file = e.originalEvent.srcElement.files[i];
            var img = document.createElement("img");
            var reader = new FileReader();
            reader.onloadend = function () {
                img.src = reader.result;
            }
            reader.readAsDataURL(file);
            $("#AssetImage-5").after(img);
            $(".admin-asset-add .AssetType-block-5 .upload-btn-wrapper img").after("<span class='uploaded-image-close-5'><i class='fa fa-times-circle' aria-hidden='true'></i></span>");
        }
    });

    $("#AssetImage-6").change(function (e) {
        $('.edit-AssetType7Image').hide();
        for (var i = 0; i < e.originalEvent.srcElement.files.length; i++) {
            var file = e.originalEvent.srcElement.files[i];
            var img = document.createElement("img");
            var reader = new FileReader();
            reader.onloadend = function () {
                img.src = reader.result;
            }
            reader.readAsDataURL(file);
            $("#AssetImage-6").after(img);
            $(".admin-asset-add .AssetType-block-6 .upload-btn-wrapper img").after("<span class='uploaded-image-close-6'><i class='fa fa-times-circle' aria-hidden='true'></i></span>");
        }
    });

    $(document).on("click", ".uploaded-image-close", function () {
        $(".admin-asset-add .upload-btn-wrapper img").remove();
        $(".admin-asset-add .upload-btn-wrapper .uploaded-image-close").remove();
    });

    $(document).on("click", ".uploaded-image-close-1", function () {
        $(".admin-asset-add .AssetType-block-1 .upload-btn-wrapper img").remove();
        $(".admin-asset-add .AssetType-block-1 .upload-btn-wrapper .uploaded-image-close-1").remove();
    });

    $(document).on("click", ".uploaded-image-close-2", function () {
        $(".admin-asset-add .AssetType-block-2 .upload-btn-wrapper img").remove();
        $(".admin-asset-add .AssetType-block-2 .upload-btn-wrapper .uploaded-image-close-2").remove();
    });

    $(document).on("click", ".uploaded-image-close-3", function () {
        $(".admin-asset-add .AssetType-block-3 .upload-btn-wrapper img").remove();
        $(".admin-asset-add .AssetType-block-3 .upload-btn-wrapper .uploaded-image-close-3").remove();
    });

    $(document).on("click", ".uploaded-image-close-4", function () {
        $(".admin-asset-add .AssetType-block-4 .upload-btn-wrapper img").remove();
        $(".admin-asset-add .AssetType-block-4 .upload-btn-wrapper .uploaded-image-close-4").remove();
    });

    $(document).on("click", ".uploaded-image-close-5", function () {
        $(".admin-asset-add .AssetType-block-5 .upload-btn-wrapper img").remove();
        $(".admin-asset-add .AssetType-block-5 .upload-btn-wrapper .uploaded-image-close-5").remove();
    });

    $(document).on("click", ".uploaded-image-close-6", function () {
        $(".admin-asset-add .AssetType-block-6 .upload-btn-wrapper img").remove();
        $(".admin-asset-add .AssetType-block-6 .upload-btn-wrapper .uploaded-image-close-6").remove();
    });


    let clickCount = 0;

    $('.assetadd-type-main i').click(function () {

        // Increment click count
        clickCount++;

        // Show the appropriate div based on click count
        if (clickCount === 1) {
            $('.AssetType-block-4').show();
        } else if (clickCount === 2) {
            $('.AssetType-block-5').show();
        } else if (clickCount === 3) {
            $('.AssetType-block-6').show();
            // Reset click count to cycle through the divs
            //clickCount = 0;
        }
    });

});

function handleAssetFileUpload(input) {
    $('.edit-AssetmainImage').hide();
    var fileName = input.files[0].name;
    $('#assetadd-uploaded-file-info').show();
    $('#assetadd-uploaded-file-text').text(fileName);
}



$(document).ready(function () {
    $('.saveandnext').click(function (e) {
        e.preventDefault();
        let isValid = true;

        // Asset ID validation
        const assetID = $('#AssetID');
        if (assetID.val().trim() === "") {
            assetID.addClass('is-invalid');
            isValid = false;
        } else {
            assetID.removeClass('is-invalid');
        }

        // Manufacture validation
        const manufacture = $('#AssetManufacture');
        if (manufacture.val().trim() === "") {
            manufacture.addClass('is-invalid');
            isValid = false;
        } else {
            manufacture.removeClass('is-invalid');
        }

        // Model validation
        const model = $('#AssetModel');
        if (model.val().trim() === "") {
            model.addClass('is-invalid');
            isValid = false;
        } else {
            model.removeClass('is-invalid');
        }

        // Warranty Start Date validation
        const warrentyStartDate = $('#AssetWarrentyStartDate');
        if (warrentyStartDate.val() === "") {
            warrentyStartDate.addClass('is-invalid');
            isValid = false;
        } else {
            warrentyStartDate.removeClass('is-invalid');
        }

        // Warranty End Date validation
        const warrentyEndDate = $('#AssetWarrentyEndDate');
        if (warrentyEndDate.val() === "") {
            warrentyEndDate.addClass('is-invalid');
            isValid = false;
        } else {
            warrentyEndDate.removeClass('is-invalid');
        }

        // Warranty End Date validation
        const assetType = $('#AssetType');
        if (assetType.val() === "" || assetType.val() == null) {
            assetType.addClass('is-invalid');
            isValid = false;
        } else {
            assetType.removeClass('is-invalid');
        }
        const assetImage = $('#AssetImage');
        if (assetImage.val() === "") {
            if ($('.edit-AssetType1Image').attr("href") == "") {
                assetImage.addClass('is-invalid');
                isValid = false;
            }

        } else {
            assetImage.removeClass('is-invalid');
        }

        // If form is valid, submit it
        if (isValid) {
            $('#tab2-link').click();
        } else {
            // Handle error, show a message or focus the first invalid element
            $('html, body').animate({ scrollTop: $('.is-invalid:first').offset().top - 50 }, 500);
        }
    });
    $('.assetadd-purchaseinfo-Update').click(function (e) {
        e.preventDefault();
        $('#tab3-link').click();
    });

    $('.assetadd-Update-final').click(function (e) {
        e.preventDefault();
        isValid = true;

        const AllocateStatus = $('#AssetAllocate-AllocateStatus');
        if (AllocateStatus.val() == null || AllocateStatus.val() === "") {
            AllocateStatus.addClass('is-invalid');
            isValid = false;
        } else {
            AllocateStatus.removeClass('is-invalid');
        }

        if (!isValid) {
            return;
        }


        // Create a new FormData object
        var formData = new FormData();

        formData.append('AssetSNo', $('.assetserailnumber').text());

        var assetID = $('#AssetID').val();
        formData.append('AssetID', assetID);

        var assetType = $('#AssetType').val();
        formData.append('AssetType', assetType);
        var fileInput1 = $('#AssetImage')[0].files[0];
        formData.append('AssetImage', fileInput1);
        formData.append('AssetSno1', $('#AssetSerialNumber').val());

        var assetType1 = $('#AssetType-1').val();
        formData.append('AssetType-1', assetType1);
        var fileInput2 = $('#AssetImage-1')[0].files[0];
        formData.append('AssetImage-1', fileInput2);
        formData.append('AssetSno2', $('#AssetSerialNumber-1').val());


        var assetType2 = $('#AssetType-2').val();
        formData.append('AssetType-2', assetType2);
        var fileInput3 = $('#AssetImage-2')[0].files[0];
        formData.append('AssetImage-2', fileInput3);
        formData.append('AssetSno3', $('#AssetSerialNumber-2').val());


        var assetType3 = $('#AssetType-3').val();
        formData.append('AssetType-3', assetType3);
        var fileInput4 = $('#AssetImage-3')[0].files[0];
        formData.append('AssetImage-3', fileInput4);
        formData.append('AssetSno4', $('#AssetSerialNumber-3').val());


        var assetType4 = $('#AssetType-4').val();
        formData.append('AssetType-4', assetType4);
        var fileInput5 = $('#AssetImage-4')[0].files[0];
        formData.append('AssetImage-4', fileInput5);
        formData.append('AssetSno5', $('#AssetSerialNumber-4').val());

        var assetType5 = $('#AssetType-5').val();
        formData.append('AssetType-5', assetType5);
        var fileInput6 = $('#AssetImage-5')[0].files[0];
        formData.append('AssetImage-5', fileInput6);
        formData.append('AssetSno6', $('#AssetSerialNumber-5').val());

        var assetType6 = $('#AssetType-6').val();
        formData.append('AssetType-6', assetType6);
        var fileInput7 = $('#AssetImage-6')[0].files[0];
        formData.append('AssetImage-6', fileInput7);
        formData.append('AssetSno7', $('#AssetSerialNumber-6').val());

        var mainImage = $('#assetadd-file-upload-input')[0].files[0];
        formData.append('MainImage', mainImage);

        var manufacture = $('#AssetManufacture').val();
        formData.append('AssetManufacture', manufacture);

        var model = $('#AssetModel').val();
        formData.append('AssetModel', model);

        var barcode = $('#AssetBarcode').val();
        formData.append('AssetBarcode', barcode);

        var ram = $('#AssetRAM').val();
        formData.append('AssetRAM', ram);

        var warrantyStartDate = $('#AssetWarrentyStartDate').val();
        formData.append('AssetWarrentyStartDate', warrantyStartDate);

        var warrantyEndDate = $('#AssetWarrentyEndDate').val();
        formData.append('AssetWarrentyEndDate', warrantyEndDate);


        var vendorName = $('#AssetPurchase-Vendorname').val();
        formData.append('AssetPurchase-Vendorname', vendorName);

        var poNumber = $('#AssetPurchase-PONumber').val();
        formData.append('AssetPurchase-PONumber', poNumber);

        var purchaseDate = $('#AssetPurchase-PurchaseDate').val();
        formData.append('AssetPurchase-PurchaseDate', purchaseDate);

        var invoiceDate = $('#AssetPurchase-InvoiceDate').val();
        formData.append('AssetPurchase-InvoiceDate', invoiceDate);

        var location = $('#AssetAllocate-Location').val();
        formData.append('AssetAllocate-Location', location);

        var employee = $('#AssetAllocate-Employee').val();
        formData.append('AssetAllocate-Employee', employee);
        formData.append('AssetAllocate-EmployeeName', $("#AssetAllocate-Employee option:selected").text());


        var acknowledgeEmail = $('#AssetAllocate-AcknowledgeEmail').is(':checked') ? 'Yes' : 'No';
        formData.append('AssetAllocate-AcknowledgeEmail', acknowledgeEmail);

        var assignedBy = $('#AssetAllocate-AssignedBy').val();
        formData.append('AssetAllocate-AssignedBy', assignedBy);
        formData.append('AssetAllocate-AssignedByName', $("#AssetAllocate-AssignedBy option:selected").text());

        var assignedDate = $('#AssetAllocate-AssignedDate').val();
        formData.append('AssetAllocate-AssignedDate', assignedDate);

        var allocateStatus = $('#AssetAllocate-AllocateStatus').val();
        formData.append('AssetAllocate-AllocateStatus', allocateStatus);

        var remarks = $('#AssetAllocate-Remarks').val();
        formData.append('AssetAllocate-Remarks', remarks);

        if ($("#AssetAllocate-AcknowledgeEmail").is(":checked")) {
            formData.append("sendack", "true");
        } else {
            formData.append("sendack", "false");
        }



        // Send formData via AJAX
        $.ajax({
            url: '/asset/addassetallocation',  // Replace with your actual upload URL
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            beforeSend: function () {
                $('.show-progress').show(); // Show loader before the request starts
            },
            success: function (response) {
                if (response.StatusCode == 200) {
                    $('#AssetmessageModal').modal('show');
                    $('#assetmodalMessage').text(response.Message);
                    $('#assetmodalMessage').css('color', 'green');
                    console.log('Form submitted successfully:', response);
                }
                else {
                    $('#AssetmessageModal').modal('show');
                    $('#assetmodalMessage').text(response.Message);
                    $('#assetmodalMessage').css('color', 'red');
                    $('.show-progress').hide();
                }

            },
            error: function (xhr, status, error) {
                $('#AssetmessageModal').modal('show');
                $('#assetmodalMessage').text(response.Message);
                $('#assetmodalMessage').css('color', 'red');
                $('.show-progress').hide();
            }
        });
    });

});

function fetchEmployeesByLocation(selectedLocation) {
    if (selectedLocation) {
        $.ajax({
            url: '/Asset/GetEmployeesByLocationAsset',  // Adjust to match your controller route if necessary
            type: 'GET',
            data: { Location: selectedLocation },
            success: function (data) {
                const employeeDropdown = $('#AssetAllocate-Employee');
                employeeDropdown.empty(); // Clear existing options

                // Add the default "Select Employee" option
                employeeDropdown.append('<option value="" disabled selected hidden>Select Employee</option>');

                // Add the employees received from the server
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



