$(document).ready(function () {


    // Remove red border once user fixes input/selection
    $(document).on("input change", ".form-control, .form-select, .form-check-input", function () {
        if ($(this).is(":checkbox")) {
            // for checkboxes: remove red if checked
            if ($(this).is(":checked")) {
                $(this).removeClass("is-invalid");
            }
        } else {
            // for text, date, select
            if ($(this).val().trim() !== "") {
                $(this).removeClass("is-invalid");
            }
        }
    });

    $(".emponboardadd-submit").click(function () {

        var isValid = true;

        $(".form-control, .form-select, input[type=checkbox]").removeClass("is-invalid");

        if ($("#emponboardadd-capitalasset").val().trim() === "") {
            $("#emponboardadd-capitalasset").addClass("is-invalid");
            isValid = false;
        }

        // Outlook, Teams, OneDrive, SharePoint - at least one must be checked
        var msCheckboxes = $("#ms-outlook-access, #ms-teams-access, #ms-onedrive-access, #ms-sharepoint-access");

        msCheckboxes.each(function () {
            if (!$(this).is(":checked")) {
                $(this).addClass("is-invalid");   // mark this particular checkbox only
                isValid = false;
            } else {
                $(this).removeClass("is-invalid");
            }
        });


        if (!$("#email-group-add").is(":checked")) {
            $("#email-group-add").addClass("is-invalid");
            isValid = false;
        }

        if ($("#emponboardadd-submittedby").val() === "") {
            $("#emponboardadd-submittedby").addClass("is-invalid");
            isValid = false;
        }

        if ($("#emponboardadd-submitteddate").val().trim() === "") {
            $("#emponboardadd-submitteddate").addClass("is-invalid");
            isValid = false;
        }

        if (!isValid) {
            return;
        }

        var onboardingData = {
            EmployeeCode: $("#hdnEmployeeCode").val(),

            CapitalAsset: $("#emponboardadd-capitalasset").val(),
            OtherAsset: $("#emponboardadd-otherasset").val(),

            OutlookAccess: $("#ms-outlook-access").is(":checked"),
            TeamsAccess: $("#ms-teams-access").is(":checked"),
            OneDriveAccess: $("#ms-onedrive-access").is(":checked"),
            SharePointAccess: $("#ms-sharepoint-access").is(":checked"),

            EmailGroupAdd: $("#email-group-add").is(":checked"),
            EmailGroupComments: $("#email-group-add-comments").val(),

            ClientEmailVPNAccess: $("#client-email-vpn-access").is(":checked"),
            ClientEmailComments: $("#client-email-vpn-access-comments").val(),

            IDCardDoorAccess: $("#emponboardadd-idcard").val(),
            TUPComputerPolicy: $("#emponboardadd-tup").val(),

            PhysicalAssetSecurity: $("#physical-assest-security").is(":checked"),
            PhysicalAssetSecurityComments: $("#physical-assest-security-comments").val(),

            EmailCommunicationSecurity: $("#email-communication-security").is(":checked"),
            EmailCommunicationSecurityComments: $("#email-communication-security-comments").val(),

            InstalledApplications: $("#installed-applications").is(":checked"),
            InstalledApplicationsComments: $("#installed-applications-comments").val(),

            Status: $("#emponboardadd-status").val(),
            SubmittedBy: $("#emponboardadd-submittedby").val(),
            SubmittedDate: $("#emponboardadd-submitteddate").val(),

            SubmittedByName: $("#emponboardadd-submittedby option:selected").text()
        };

        $.ajax({
            url: '/Onboarding/SaveOnboarding',
            type: 'POST',
            data: JSON.stringify(onboardingData),
            contentType: 'application/json; charset=utf-8',
            beforeSend: function () {
                // Show loader before request
                $('.show-progress').show();
            },
            success: function (response) {
                $('.show-progress').hide(); // hide loader

                if (response.success) {
                    // Show success popup
                    $("#emponboardadd-success-popup .modal-body").html(`
            <img src="/assets/correct.png" alt="Approved" style="width:120px;color:green;padding:20px">
            <h6>${response.message || "Onboarding Submitted Successfully"}</h6>
        `);
                    $("#emponboardadd-success-popup").modal("show");

                    // Auto-close and redirect after 3 sec
                    setTimeout(function () {
                        $("#emponboardadd-success-popup").modal("hide");
                        window.location.href = "/Onboarding/Index";
                    }, 3000);

                } else {
                    // Show warning/error popup
                    $("#emponboardadd-success-popup .modal-body").html(`
            <img src="/assets/warning.png" alt="Warning" style="width:120px;padding:20px">
            <h6>Failed: ${response.message}</h6>
        `);
                    $("#emponboardadd-success-popup").modal("show");
                }
            },
            error: function (xhr, status, error) {
                $('.show-progress').hide(); // hide loader

                // Show error popup
                $("#emponboardadd-success-popup .modal-body").html(`
            <img src="/assets/error.png" alt="Error" style="width:120px;padding:20px">
            <h6>Error: ${error}</h6>
        `);
                $("#emponboardadd-success-popup").modal("show");
            }
        });

    });


    $(document).on("change", "#emponboardlistAction", function () {
        var action = $(this).val();
        if (action === "export") {
            var selected = $(".emponboardlist-check:checked").map(function () {
                return $(this).data("empcode");
            }).get();

            if (selected.length === 0) {
                alert("Please select at least one employee.");
                return;
            }

            $.ajax({
                url: 'Onboarding/ExportEmployees',
                type: "POST",
                data: JSON.stringify({ employeeCodes: selected }),
                contentType: "application/json; charset=utf-8",
                xhrFields: {
                    responseType: 'blob'
                },
                success: function (data, status, xhr) {
                    var blob = new Blob([data], { type: xhr.getResponseHeader("Content-Type") });
                    var link = document.createElement('a');
                    link.href = window.URL.createObjectURL(blob);
                    link.download = "EmployeesOnBoardDetails.xlsx";
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                }
            });
        }

        $(this).val("");
    });
});
