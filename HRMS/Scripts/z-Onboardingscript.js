$(document).ready(function () {
      
    $(document).on("input change", ".form-control, .form-select, .form-check-input", function () {
        if ($(this).is(":checkbox")) {
           
            if ($(this).is(":checked")) {
                $(this).removeClass("is-invalid");
            }
        } else {
           
            if ($(this).val().trim() !== "") {
                $(this).removeClass("is-invalid");
            }
        }
    });

    $(".emponboardadd-submit").click(function () {

       var isValid = true;
        
        if ($("#ms-outlook-access:checked, #ms-teams-access:checked, #ms-onedrive-access:checked, #ms-sharepoint-access:checked").length === 0) {
            $("#comm-platform-feedback").removeClass("d-none"); // show message
            isValid = false;
        } else {
            $("#comm-platform-feedback").addClass("d-none"); // hide message
        }

        // Project Management Tools
        if ($("#jira-access:checked, #asana-access:checked, #trello-access:checked, #pmt-not-applicable:checked").length === 0) {
            $("#pm-tools-feedback").removeClass("d-none");
            isValid = false;
        } else {
            $("#pm-tools-feedback").addClass("d-none"); // hide message
        }

        // Cloud / System Access
        if ($("#system-network-access:checked, #aws-access:checked, #azure-access:checked, #cloud-flare-access:checked, #ca-not-applicable:checked").length === 0) {
            $("#sys-cloud-feedback").removeClass("d-none");
            isValid = false;
        } else {
            $("#sys-cloud-feedback").addClass("d-none"); // hide message
        }

       
        $(".form-control, .form-select").removeClass("is-invalid is-valid");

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
             
        if (!isValid) return; 
        var onboardingData = {

            EmployeeCode: $("#hdnEmployeeCode").val(),
            CapitalAsset: $("#emponboardadd-capitalasset").val(),
            OtherAsset: $("#emponboardadd-otherasset").val(),

           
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

           
            TupPolicyDocument: $("#tupPolicyCheckChecked").is(":checked"),
            InformationSecurityAwareness: $("#ITSecurityCheckChecked").is(":checked"),

           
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
                $('.show-progress').show();
            },
            success: function (response) {
                $('.show-progress').hide(); 

                if (response.success) {
                 
                    $("#emponboardadd-success-popup .modal-body").html(`
            <img src="/assets/correct.png" alt="Approved" style="width:120px;color:green;padding:20px">
            <h6>${response.message || "Onboarding Submitted Successfully"}</h6>
        `);
                    $("#emponboardadd-success-popup").modal("show");
                                      
                    setTimeout(function () {
                        $("#emponboardadd-success-popup").modal("hide");
                        window.location.href = "/Onboarding/Index";
                    }, 3000);

                } else {
                
                    $("#emponboardadd-success-popup .modal-body").html(`
            <img src="/assets/warning.png" alt="Warning" style="width:120px;padding:20px">
            <h6>Failed: ${response.message}</h6>
        `);
                    $("#emponboardadd-success-popup").modal("show");
                }
            },
            error: function (xhr, status, error) {
                $('.show-progress').hide();

                $("#emponboardadd-success-popup .modal-body").html(`
            <img src="/assets/error.png" alt="Error" style="width:120px;padding:20px">
            <h6>Error: ${error}</h6>
        `);
                $("#emponboardadd-success-popup").modal("show");
            }
        });

    });


    

});
