$(document).on("click", ".admin-empexitreview-confirm-submit-btn", function () {
    if (!$("#admin-emponboardview-confirm-checkbox").is(":checked")) {
        alert("Please confirm before submitting.");
        return;
    }

    var employeeId = $("#hdnEmployeeCode").val();

    // --- Collect Asset Data ---
    var assets = [];

    $(".admin-empexitreview-content-info-fields-asset").each(function () {
        var $asset = $(this);

        var assetType = $asset.find(".model span").text().trim() === "Model"
            ? $asset.find(".model").text().replace("Model", "").trim()
            : $asset.find(".assetid span").text().trim() === "Asset Type"
                ? $asset.find(".assetid").text().replace("Asset Type", "").trim()
                : "";

        var condition = $asset.find(".empexitreview-condition").val();
        var damageImageBase64 = "";
        var damageCost = "";
        var damageComments = "";
       
        if (condition === "Damaged") {
            var imgElement = $asset.find(".img-area img"); // uploaded image
            if (imgElement.length && imgElement.attr("src").startsWith("data:image")) {
                damageImageBase64 = imgElement.attr("src"); // full base64 string
            }

            damageCost = $asset.find(".empexitreview-fields-damaged-cost").val() || "";
            damageComments = $asset.find(".empexitreview-damaged-textarea").val() || "";
        }

        assets.push({
            EmployeeID: employeeId,
            AssetID: $asset.find(".assetid span:contains('Asset ID')").length ?
                $asset.find(".assetid").text().replace("Asset ID", "").trim() : "",
            AssetType: assetType,
            AssetSerialNo: $asset.find(".assetid span:contains('Serial No')").length ?
                $asset.find(".assetid").text().replace("Serial No", "").trim() : "",
            ReturnedStatus: $asset.find(".empexitreview-refund-status").val(),
            Condition: condition,
            Remarks: $asset.find(".empexitreview-remarks").val(),
            DamageImageBase64: damageImageBase64,   // ✅ base64 image
            DamageCost: damageCost,                 // ✅ cost from popup
            DamageComments: damageComments          // ✅ comments from popup
        });
    });


    // --- Collect Exit Details Individually ---
    var exitDetails = {
        EmployeeID: employeeId,
        EmployeeName: $("#employeeName").val() || "", // optional
        Designation: $("#designation").val() || "",
        Department: $("#department").val() || "",
        EmpStatus: "", // if available

        DOJ: $("#doj").val() || null,
        DOE: $("#dor").val() || null,
        Location: $("#location").val() || "",

        // Access & Permissions
        EmailAccountDisabled: $(".email-account-disabled").val(),
        EmailAccountRemarks: $(".empexitreview-fields-textarea-left-f1").val(),

        IdentityAccessRemoved: $(".door-access-removal").val(),
        IdentityAccessRemarks: $(".empexitreview-fields-textarea-left-f2").val(),

        SystemNetworkAccessTerminated: $(".system-access-terminated").val(),
        SystemNetworkRemarks: $(".empexitreview-fields-textarea-left-f3").val(),

        VPNAccessRevoked: $(".vpn-access-revoked").val(),
        VPNRemarks: $(".empexitreview-fields-textarea-left-f4").val(),

        MFARemoved: $(".mfa-revoked").val(),
        MFARemarks: $(".empexitreview-fields-textarea-left-f5").val(),

        CommunicationPlatform: $(".returned-all-communication").val(),
        CommunicationRemarks: $(".empexitreview-fields-textarea-right-f1").val(),

        ProjectManagementTool: $(".project-tool").val(),
        ProjectToolRemarks: $(".empexitreview-fields-textarea-right-f2").val(),

        CloudAccessRevoked: $(".cloud-access").val(),
        CloudRemarks: $(".empexitreview-fields-textarea-right-f3").val(),

        EmaiGroupsAccess: $(".email-groups").val(),
        EmaiGroupsRemarks: $(".empexitreview-fields-textarea-right-f4").val(),

        DevelopmentToolAccess: $(".design-tools").val(),
        DevelopmentToolRemarks: $(".empexitreview-fields-textarea-right-f5").val(),

        AccesPermissionsOverallComments: $(".empexitreview-field-others").eq(0).val(),

        // Awareness Program
        BackupData: $(".backup-files-data").val(),
        BackupDataRemarks: $("#empexitreview-fields-textarea-left-f1").val(),

        ClientDataSecured: $(".client-data-secured").val(),
        ClientDataSecuredRemarks: $(".empexitreview-fields-textarea-right-f1").val(),

        PersonalData: $(".personal-data-demoved").val(),
        PersonalDataRemarks: $("#empexitreview-fields-textarea-left-f2").val(),

        DataWiping: $(".data-wiping-devices").val(),
        DataWipingRemarks: $(".empexitreview-fields-textarea-right-f2").val(),

        AccessManagementRemoval: $(".removal-access-management-system").val(),
        AccessManagementRemarks: $("#empexitreview-fields-textarea-left-f3").val(),

        TransferCredentials: $(".transfer-credentials").val(),
        TransferCredentialRemarks: $(".empexitreview-fields-textarea-right-f3").val(),

        DataBackupTransferOverallComments: $(".empexitreview-field-others").eq(1).val(),

        // Submission Details
        SubmittedByName: $(".empexitreview-submittedby").val(),
        SubmittedById: "", // if available
        ReviewStatus: $(".empexitreview-status").val(),
        SubmissionDate: $("#empexitreview-submitteddate").val()
    };

    var payload = { assets: assets, exitDetails: exitDetails };

    $.ajax({
        url: '/Exit/SaveExitReview',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(payload),
        success: function (res) {
            if (res.success) {
                alert("Saved successfully!");
                location.reload();
            } else {
                alert("Error: " + res.message);
            }
        },
        error: function (err) {
            alert("Something went wrong.");
        }
    });
});


$(document).ready(function () {
    var selectedSno = null;
    var selectedAsset = {}; // Currently selected asset
    var damagedAssets = {}; // To optionally keep a local cache

 
    $(document).on('change', '.empexitreview-condition', function () {
        var selectedValue = $(this).val();
        var parentDiv = $(this).closest('.admin-empexitreview-content-info-fields-asset');

        if (selectedValue === "Damaged") {
            selectedSno = parentDiv.data('sno');

            selectedAsset = {
                AssetID: parentDiv.data('assetid'),
                AssetType: parentDiv.find('.model span').text().trim() === "Model"
                    ? parentDiv.find('.model').text().replace("Model", "").trim()
                    : "",
            };

            // Pre-fill popup with existing values if available
            var existingCost = parentDiv.find('.empexitreview-fields-damaged-cost').val();
            var existingRemarks = parentDiv.find('.empexitreview-damaged-textarea').val();
            var existingImg = parentDiv.find('.img-area img').attr('src');

            $('.empexitreview-fields-damaged-cost').val(existingCost);
            $('.empexitreview-damaged-textarea').val(existingRemarks);
            $('.img-area img').attr('src', existingImg || '~/Assets/dummy-image.png');

            $('#empexitreview-damaged-popup').modal('show');
        }
    });

   
    $(document).on('click', '.select-image', function (e) {
        e.preventDefault();
        $(this).siblings('.empexitreview-damage-file').click();
    });
      
    $(document).on('change', '.empexitreview-damage-file', function () {
        var reader = new FileReader();
        var img = $(this).siblings('.img-area').find('img');
        reader.onload = function (e) {
            img.attr('src', e.target.result);
        };
        reader.readAsDataURL(this.files[0]);
    });

  
    $(document).on('click', '.admin-empexitreview-damaged-send-btn', function () {
        var cost = $('.empexitreview-fields-damaged-cost').val();
        var remarks = $('.empexitreview-damaged-textarea').val();
        var fileInput = $('.empexitreview-damage-file')[0];
        var imgSrc = $('.img-area img').attr('src');

        if (!cost || !remarks) {
            alert("Please enter cost and comments before sending.");
            return;
        }

        if (!fileInput || fileInput.files.length === 0) {
            alert("Please select a damage image before sending.");
            return;
        }
              
        var formData = new FormData();
        formData.append("EmployeeID", $('#hdnEmployeeCode').val());
        formData.append("AssetID", selectedAsset.AssetID);
        formData.append("AssetType", selectedAsset.AssetType);
        formData.append("Remarks", remarks);
        formData.append("Cost", cost);
        formData.append("DamageImageFile", fileInput.files[0]);

        $.ajax({
            url: '/Exit/SendDamageNotification',
            type: 'POST',
            data: formData,
            contentType: false,
            processData: false,
            success: function (response) {
                if (response.success) {
                    alert("Email notification sent successfully!");

                    // -------------------------------
                    // Save values back to main div
                    // -------------------------------
                    if (selectedSno) {
                        var $assetDiv = $('.admin-empexitreview-content-info-fields-asset[data-sno="' + selectedSno + '"]');

                        $assetDiv.find('.empexitreview-fields-damaged-cost').val(cost);
                        $assetDiv.find('.empexitreview-damaged-textarea').val(remarks);
                        $assetDiv.find('.img-area img').attr('src', imgSrc);

                        // Optional: show damaged icon if hidden
                        $assetDiv.find('.damaged-icon').show();
                    }

                    // Hide popup & reset fields
                    $('#empexitreview-damaged-popup').modal('hide');
                    $('.empexitreview-fields-damaged-cost').val('');
                    $('.empexitreview-damaged-textarea').val('');
                    $('.empexitreview-damage-file').val('');
                    $('.img-area img').attr('src', '~/Assets/dummy-image.png');
                } else {
                    alert("Error: " + response.message);
                }
            },
            error: function () {
                alert("Error sending damage notification.");
            }
        });
    });
  
    $(document).on('hidden.bs.modal', '#empexitreview-damaged-popup', function () {
        if (selectedSno) {
            var $assetDiv = $('.admin-empexitreview-content-info-fields-asset[data-sno="' + selectedSno + '"]');

            var cost = $('.empexitreview-fields-damaged-cost').val();
            var remarks = $('.empexitreview-damaged-textarea').val();
            var imgSrc = $('.img-area img').attr('src');

            if (cost || remarks || (imgSrc && imgSrc.indexOf('dummy-image.png') === -1)) {
                $assetDiv.find('.empexitreview-fields-damaged-cost').val(cost);
                $assetDiv.find('.empexitreview-damaged-textarea').val(remarks);
                $assetDiv.find('.img-area img').attr('src', imgSrc);

                // Optional: show damaged icon
                $assetDiv.find('.damaged-icon').show();
            }

            selectedSno = null;
        }
    });
   
    $(document).on('click', '.admin-empexitreview-damaged-cancel-btn', function () {
        $('#empexitreview-damaged-popup').modal('hide');
    });
});





