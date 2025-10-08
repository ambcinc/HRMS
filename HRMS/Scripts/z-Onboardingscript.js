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

        // Clear previous states
        $(".form-control, .form-select").removeClass("is-invalid is-valid");

        // --- Validation for required fields ---
        if ($("#emponboardadd-capitalasset").val() === "") {
            $("#emponboardadd-capitalasset").addClass("is-invalid");
            isValid = false;
        } else {
            $("#emponboardadd-capitalasset").addClass("is-valid");
        }

        if ($("#emponboardadd-submittedby").val() === "") {
            $("#emponboardadd-submittedby").addClass("is-invalid");
            isValid = false;
        } else {
            $("#emponboardadd-submittedby").addClass("is-valid");
        }

        if ($("#emponboardadd-submitteddate").val() === "") {
            $("#emponboardadd-submitteddate").addClass("is-invalid");
            isValid = false;
        } else {
            $("#emponboardadd-submitteddate").addClass("is-valid");
        }

        if (!isValid) return; // Stop if validation fails

        // --- Build data object ---
        var onboardingData = {

            EmployeeCode: $("#hdnEmployeeCode").val(),
            CapitalAsset: $("#emponboardadd-capitalasset").val(),
            OtherAsset: $("#emponboardadd-otherasset").val(),

            // Access & Permissions
            EmailAccountAccess: $("#email-account-access").is(":checked"),
            OutlookAccess: $("#ms-outlook-access").is(":checked"),
            TeamsAccess: $("#ms-teams-access").is(":checked"),
            OneDriveAccess: $("#ms-onedrive-access").is(":checked"),
            SharePointAccess: $("#ms-sharepoint-access").is(":checked"),
            CommunicationRemarks: $("#commnumication-paltform-add-comments").val(),

            IdentityDoorAccess: $("#identity-door-access").is(":checked"),
            Jira: $("#jira-access").is(":checked"),
            Asana: $("#asana-access").is(":checked"),
            Trello: $("#trello-access").is(":checked"),
            ProjectManageNA: $("#pmt-not-applicable").is(":checked"),
            ProjectManageRemarks: $("#cp-add-comments").val(),

            SysNetworkAccess: $("#system-network-access").is(":checked"),
            AWS: $("#aws-access").is(":checked"),
            Azure: $("#azure-access").is(":checked"),
            CloudFlare: $("#cloud-flare-access").is(":checked"),
            CloudNotApplicable: $("#ca-not-applicable").is(":checked"),
            CloudAccessRemarks: $("#ca-add-comments").val(),

            VPNAccess: $("#vpn-access").is(":checked"),
            MFA2FAAccess: $("#mfa-access").is(":checked"),

            EmailGroupNames: $("#emponboardadd-field-email-groups").val(),
            DesignToolNames: $("#emponboardadd-field-design-tools").val(),
            DevelopmentToolNames: $("#emponboardadd-field-development").val(),

            // Awareness Program
            TupPolicyDocument: $("#tupPolicyCheckChecked").is(":checked"),
            InformationSecurityAwareness: $("#ITSecurityCheckChecked").is(":checked"),

            // Submission Details
            OnboardingStatus: $(".emponboardadd-status").val(),
            SubmittedByID: $("#emponboardadd-submittedby").val(),
            SubmittedDate: $("#emponboardadd-submitteddate").val()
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
