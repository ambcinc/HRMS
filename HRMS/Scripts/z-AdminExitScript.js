$(document).ready(function () {
    var selectedSno = null;
    var selectedAsset = {};
   
    $(document).on('change', '.empexitreview-condition', function () {
        var selectedValue = $(this).val();
        var $asset = $(this).closest('.admin-empexitreview-content-info-fields-asset');

        if (selectedValue === "Damaged") {
            selectedSno = $asset.data('sno');

            selectedAsset = {
                AssetID: $asset.data('assetid'),
                AssetType: $asset.find('.model span').text().trim() === "Model"
                    ? $asset.find('.model').text().replace("Model", "").trim()
                    : $asset.find('.assetid span:contains("Asset Type")').text().replace("Asset Type", "").trim(),
                OriginalImageSrc: $asset.find('img.asset-profileimage').attr('src')
            };

          
            if (!selectedAsset.OriginalImageSrc) {               
                selectedAsset.OriginalImageSrc = isOtherAsset(selectedAsset.AssetType)
                    ? ImageHelper.GetDefaultOtherAssetImage(selectedAsset.AssetType)
                    : ImageHelper.GetDefaultAssetImage(selectedAsset.AssetType);
            }
                    
            var $popup = $('#empexitreview-damaged-popup');
            $popup.find('.empexitreview-original-info img').attr('src', selectedAsset.OriginalImageSrc);
          
            var existingCost = $asset.find('.empexitreview-fields-damaged-cost').val();
            var existingRemarks = $asset.find('.empexitreview-damaged-textarea').val();
            var existingImg = $asset.find('.img-area img').attr('src');

            $popup.find('.empexitreview-fields-damaged-cost').val(existingCost);
            $popup.find('.empexitreview-damaged-textarea').val(existingRemarks);
            $popup.find('.img-area img').attr('src', existingImg || '/Assets/dummy-image.png');

            $popup.modal('show');
        }
    });



    
    $(document).on('click', '.select-image', function (e) {
        e.preventDefault();
        $(this).siblings('.empexitreview-damage-file').click();
    });

  
    $(document).on('change', '.empexitreview-damage-file', function () {
        var reader = new FileReader();
        var $img = $(this).siblings('.img-area').find('img');
        reader.onload = function (e) {
            $img.attr('src', e.target.result);
        };
        reader.readAsDataURL(this.files[0]);
    });

    $(document).on('click', '.admin-empexitreview-damaged-send-btn', function () {
        var $popup = $('#empexitreview-damaged-popup');
        var cost = $popup.find('.empexitreview-fields-damaged-cost');
        var remarks = $popup.find('.empexitreview-damaged-textarea');
        var fileInput = $popup.find('.empexitreview-damage-file')[0];
        var $imgArea = $popup.find('.img-area');
        var $imgErrorMsg = $popup.find('.img-error-msg');
        var $loader = $popup.find('.popup-spinner-container');

        var isValid = true;
       
        cost.removeClass('is-invalid');
        remarks.removeClass('is-invalid');
        $imgArea.removeClass('is-invalid');
        $imgErrorMsg.hide();

        if (!cost.val()) {
            cost.addClass('is-invalid');
            isValid = false;
        }

        if (!remarks.val()) {
            remarks.addClass('is-invalid');
            isValid = false;
        }

        if (!fileInput || fileInput.files.length === 0) {
            $imgArea.addClass('is-invalid');
            $imgErrorMsg.show();
            isValid = false;
        }

        if (!isValid) {
            $popup.find('.is-invalid:first').focus();
            return;
        }
              
        $loader.show();

        var formData = new FormData();
        formData.append("EmployeeID", $('#hdnEmployeeCode').val());
        formData.append("AssetID", selectedAsset.AssetID);
        formData.append("AssetType", selectedAsset.AssetType);
        formData.append("Remarks", remarks.val());
        formData.append("Cost", cost.val());
        formData.append("DamageImageFile", fileInput.files[0]);

        $.ajax({
            url: '/Exit/SendDamageNotification',
            type: 'POST',
            data: formData,
            contentType: false,
            processData: false,
            success: function (response) {
                var $messageBox = $popup.find('.success-message .successtext');

                if (response.success) {
                    $messageBox
                        .text("Email notification sent successfully!")
                        .css({ color: "green", display: "block" });

                    if (selectedSno) {
                        var $assetDiv = $('.admin-empexitreview-content-info-fields-asset[data-sno="' + selectedSno + '"]');

                        $assetDiv.find(".empexitreview-condition").val("Damaged").trigger("change");
                        $assetDiv.find(".empexitreview-fields-damaged-cost").val(cost.val());
                        $assetDiv.find(".empexitreview-damaged-textarea").val(remarks.val());
                        $assetDiv.find(".img-area img").attr("src", imgSrc);
                        $assetDiv.find(".damaged-icon").show();

                        if (fileInput && fileInput.files.length > 0) {
                            var dt = new DataTransfer();
                            dt.items.add(fileInput.files[0]);
                            var $assetFileInput = $assetDiv.find('.empexitreview-damage-file');
                            if ($assetFileInput.length === 0) {
                                $assetFileInput = $('<input type="file" class="empexitreview-damage-file" hidden />').appendTo($assetDiv);
                            }
                            $assetFileInput[0].files = dt.files;
                        }
                    }

                    setTimeout(function () {
                        $popup.modal('hide');
                        $popup.find('.empexitreview-fields-damaged-cost').val('');
                        $popup.find('.empexitreview-damaged-textarea').val('');
                        $popup.find('.empexitreview-damage-file').val('');
                        $popup.find('.img-area img').attr('src', '~/Assets/dummy-image.png');
                        $messageBox.text('').hide();
                    }, 2000);

                } else {
                    $messageBox
                        .text("Error: " + response.message)
                        .css({ color: "red", display: "block" });
                }
            },
            error: function () {
                var $messageBox = $popup.find('.success-message .successtext');
                $messageBox
                    .text("Error sending damage notification.")
                    .css({ color: "red", display: "block" });
            },
            complete: function () {               
                $loader.hide();
            }
        });
    });


    // --- Copy popup values to asset div if modal closed without sending ---
    $(document).on('hidden.bs.modal', '#empexitreview-damaged-popup', function () {
        var $popup = $(this);
               
        $popup.find('.empexitreview-fields-damaged-cost').val('');
        $popup.find('.empexitreview-damaged-textarea').val('');
        $popup.find('.empexitreview-damage-file').val('');
        $popup.find('.img-area img').attr('src', '~/Assets/dummy-image.png');

        $popup.find('.is-invalid').removeClass('is-invalid');
        $popup.find('.img-error-msg').hide();
      
        $popup.find('.success-message .successtext').text('').hide();
   
        if (selectedSno) {
            var $assetDiv = $('.admin-empexitreview-content-info-fields-asset[data-sno="' + selectedSno + '"]');
            var cost = $popup.find('.empexitreview-fields-damaged-cost').val();
            var remarks = $popup.find('.empexitreview-damaged-textarea').val();
            var imgSrc = $popup.find('.img-area img').attr('src');
            var fileInput = $popup.find('.empexitreview-damage-file')[0];

            if (cost || remarks || (imgSrc && imgSrc.indexOf('dummy-image.png') === -1)) {
                $assetDiv.find('.empexitreview-fields-damaged-cost').val(cost);
                $assetDiv.find('.empexitreview-damaged-textarea').val(remarks);
                $assetDiv.find('.img-area img').attr('src', imgSrc);
                $assetDiv.find('.damaged-icon').show();

                if (fileInput && fileInput.files.length > 0) {
                    var dt = new DataTransfer();
                    dt.items.add(fileInput.files[0]);
                    var $assetFileInput = $assetDiv.find('.empexitreview-damage-file');
                    if ($assetFileInput.length === 0) {
                        $assetFileInput = $('<input type="file" class="empexitreview-damage-file" hidden />').appendTo($assetDiv);
                    }
                    $assetFileInput[0].files = dt.files;
                }
            }

            selectedSno = null;
        }
    });


    $(document).on('click', '.admin-empexitreview-damaged-cancel-btn', function () {
        $('#empexitreview-damaged-popup').modal('hide');
    });
       
    $(document).ready(function () {
               
        $(document).on("change keyup", "input, select, textarea", function () {
            if ($(this).val()) {
                $(this).removeClass("is-invalid").addClass("is-valid");
            } else {
                $(this).removeClass("is-valid");
            }
        });

        $(document).on("click", ".admin-empexitreview-confirm-submit-btn", function () {

            var isValid = true;

            $(".admin-empexitreview-content-info-fields-asset").each(function () {
                var $asset = $(this);

                var returnedStatus = $asset.find(".empexitreview-refund-status").val();
                if (!returnedStatus) {
                    $asset.find(".empexitreview-refund-status").addClass("is-invalid");
                    isValid = false;
                } else {
                    $asset.find(".empexitreview-refund-status").removeClass("is-invalid").addClass("is-valid");
                }

                var condition = $asset.find(".empexitreview-condition").val();
                if (!condition) {
                    $asset.find(".empexitreview-condition").addClass("is-invalid");
                    isValid = false;
                } else {
                    $asset.find(".empexitreview-condition").removeClass("is-invalid").addClass("is-valid");
                }

                var remarks = $asset.find(".empexitreview-remarks").val();
               
                if (condition === "Damaged") {
                    if (!remarks) {
                        $asset.find(".empexitreview-remarks").addClass("is-invalid");
                        isValid = false;
                    } else {
                        $asset.find(".empexitreview-remarks").removeClass("is-invalid").addClass("is-valid");
                    }
                } else {                   
                    $asset.find(".empexitreview-remarks").removeClass("is-invalid is-valid");
                }

            });
             
            var exitFields = [
                ".email-account-disabled", 
                ".door-access-removal", 
                ".system-access-terminated", 
                ".vpn-access-revoked", 
                ".mfa-revoked", 
                ".returned-all-communication",
                ".project-tool",
                ".cloud-access",
                ".email-groups",
                ".design-tools",               
                ".backup-files-data", 
                ".client-data-secured",
                ".personal-data-demoved", 
                ".data-wiping-devices",
                ".removal-access-management-system",
                ".transfer-credentials",                               
                ".empexitreview-submittedby", ".empexitreview-status"
            ];

            exitFields.forEach(function (selector) {
                $(selector).each(function () {
                    var $field = $(this);
                    var val = $field.val() ? $field.val().trim() : "";

                    if (val === "" || val === "Select Yes/No" || val === "Select Name" || val === "Select Status") {
                        $field.removeClass("is-valid").addClass("is-invalid");
                        isValid = false;
                    } else {
                        $field.removeClass("is-invalid").addClass("is-valid");
                    }
                });
            });

            function validateSelect(selector) {
                $(selector).each(function () {
                    var $select = $(this);
                    var val = $select.val() ? $select.val().trim() : "";
                    if (val === "" || val === "Select Name" || val === "Select Status") {
                        $select.removeClass("is-valid").addClass("is-invalid");
                        isValid = false;
                    } else {
                        $select.removeClass("is-invalid").addClass("is-valid");
                    }
                });
            }

           
            validateSelect(".empexitreview-submittedby");
            validateSelect(".empexitreview-status");                       

            var submittedDate = $("#empexitreview-submitteddate").val();
            if (!submittedDate) {
                $("#empexitreview-submitteddate").addClass("is-invalid");
                isValid = false;
            } else {
                $("#empexitreview-submitteddate").removeClass("is-invalid").addClass("is-valid");
            }

            if (!$("#admin-emponboardview-confirm-checkbox").is(":checked")) {
                $("#admin-emponboardview-confirm-checkbox").addClass("is-invalid");
                isValid = false;
            } else {
                $("#admin-emponboardview-confirm-checkbox").removeClass("is-invalid").addClass("is-valid");
            }

            if (!isValid) {
                $(".show-progress").hide();              
                return;
            }

            $(".show-progress").show();

            var employeeId = $("#hdnEmployeeCode").val();
            var formData = new FormData();
            formData.append("EmployeeID", employeeId);
                        
            var assets = [];

            $(".admin-empexitreview-content-info-fields-asset").each(function (index) {
                var $asset = $(this);
                var assetType = $asset.find('.model span').text().trim() === "Model"
                    ? $asset.find('.model').contents().filter(function () { return this.nodeType === 3; }).text().trim()
                    : "";

                var assetID = "";
                $asset.find(".assetid").each(function () {
                    if ($(this).find("span").text().trim() === "Asset ID") {
                        assetID = $(this).contents().filter(function () { return this.nodeType === 3; }).text().trim();
                    }
                });

                var serialNo = "";
                $asset.find(".assetid").each(function () {
                    if ($(this).find("span").text().trim() === "Serial No") {
                        serialNo = $(this).contents().filter(function () { return this.nodeType === 3; }).text().trim();
                    }
                });

                var condition = $asset.find(".empexitreview-condition").val();
                var damageCost = "";
                var damageComments = "";

                if (condition === "Damaged") {
                    var fileInput = $asset.find(".empexitreview-damage-file")[0];
                    if (fileInput && fileInput.files.length > 0) {
                        formData.append(`Assets[${index}].DamageFile`, fileInput.files[0]);
                    }

                    damageCost = $asset.find(".empexitreview-fields-damaged-cost").val() || "";
                    damageComments = $asset.find(".empexitreview-damaged-textarea").val() || "";
                }

                assets.push({
                    EmployeeID: employeeId,
                    AssetID: assetID,
                    AssetType: assetType,
                    AssetSerialNo: serialNo,
                    ReturnedStatus: $asset.find(".empexitreview-refund-status").val(),
                    Condition: condition,
                    Remarks: $asset.find(".empexitreview-remarks").val(),
                    DamageCost: damageCost,
                    DamageComments: damageComments
                });
            });

            var submittedBySelect = $(".empexitreview-submittedby");
            var exitDetails = {
                EmployeeID: employeeId,
                EmailAccountDisabled: $(".email-account-disabled").val(),
                EmailAccountRemarks: $(".empexitreview-fields-textarea-EmialAccount").val(),
                IdentityAccessRemoved: $(".door-access-removal").val(),
                IdentityAccessRemarks: $(".empexitreview-fields-textarea-IdentityDoor").val(),
                SystemNetworkAccessTerminated: $(".system-access-terminated").val(),
                SystemNetworkRemarks: $(".empexitreview-fields-textarea-SystemAccess").val(),
                VPNAccessRevoked: $(".vpn-access-revoked").val(),
                VPNRemarks: $(".empexitreview-fields-textarea-VPN").val(),
                MFARemoved: $(".mfa-revoked").val(),
                MFARemarks: $(".empexitreview-fields-textarea-MFA").val(),
                CommunicationPlatform: $(".returned-all-communication").val(),
                CommunicationRemarks: $(".empexitreview-fields-textarea-Communication").val(),
                ProjectManagementTool: $(".project-tool").val(),
                ProjectToolRemarks: $(".empexitreview-fields-textarea-ProjectTool").val(),
                CloudAccessRevoked: $(".cloud-access").val(),
                CloudRemarks: $(".empexitreview-fields-textarea-Cloud").val(),
                EmaiGroupsAccess: $(".email-groups").val(),
                EmaiGroupsRemarks: $(".empexitreview-fields-textarea-EmailGroups").val(),
                DevelopmentToolAccess: $(".design-tools").val(),
                DevelopmentToolRemarks: $(".empexitreview-fields-textarea-DesignTools").val(),
                AccesPermissionsOverallComments: $(".empexitreview-others-access").val(),
                BackupData: $(".backup-files-data").val(),
                BackupDataRemarks: $(".empexitreview-fields-textarea-BackupFiles").val(),
                ClientDataSecured: $(".client-data-secured").val(),
                ClientDataSecuredRemarks: $(".empexitreview-fields-textarea-ClientData").val(),
                PersonalData: $(".personal-data-demoved").val(),
                PersonalDataRemarks: $("#empexitreview-fields-textarea-PersonalData").val(),
                DataWiping: $(".data-wiping-devices").val(),
                DataWipingRemarks: $(".empexitreview-fields-textarea-DataWiping").val(),
                AccessManagementRemoval: $(".removal-access-management-system").val(),
                AccessManagementRemarks: $("#empexitreview-fields-textarea-RemovalAccess").val(),
                TransferCredentials: $(".transfer-credentials").val(),
                TransferCredentialRemarks: $(".empexitreview-fields-textarea-TransferCredentials").val(),
                DataBackupTransferOverallComments: $(".empexitreview-others-awareness").val(),
                ItAdminAcknowledge: $("#admin-emponboardview-confirm-checkbox").is(":checked"),
                OverallAssetsComments: $('.empexitreview-others').val(),
                SubmittedById: submittedBySelect.val(),
                SubmittedByName: submittedBySelect.find("option:selected").text(),
                ReviewStatus: $(".empexitreview-status").val(),
                SubmissionDate: $("#empexitreview-submitteddate").val()
            };

            formData.append("AssetsJson", JSON.stringify(assets));
            formData.append("ExitDetailsJson", JSON.stringify(exitDetails));

            $.ajax({
                url: '/Exit/SaveExitReview',
                type: 'POST',
                data: formData,
                contentType: false,
                processData: false,
                success: function (res) {
                    $(".show-progress").hide();
                    if (res.success) {
                        showExitReviewPopup("success", "Exit review submitted successfully!");
                        setTimeout(function () { window.location.href = "/Exit/index"; }, 1500);
                    } else {
                        showExitReviewPopup("warning", "Error: " + res.message);
                    }
                },
                error: function () {
                    $(".show-progress").hide();
                    showExitReviewPopup("warning", "Something went wrong.");
                }
            });

        });


        function showExitReviewPopup(type, message) {
            var $modal = $("#exit-review-popup");
            if (type === "success") {
                $modal.find("img").attr("src", "/assets/correct.png");
            } else {
                $modal.find("img").attr("src", "/assets/warning.png");
            }
            $modal.find("h6").text(message);
            $modal.modal("show");
        }     

    });

    $(document).on("change", "#admin-emponboardview-confirm-checkbox", function () {
        if ($(this).is(":checked")) {
            $(this).removeClass("is-invalid").addClass("is-valid");
        } else {
            $(this).removeClass("is-valid");
        }
    });
  
});
