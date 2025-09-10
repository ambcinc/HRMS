$(document).ready(function () {
    $(".emponboardadd-submit").click(function () {
        var onboardingData = {
            EmployeeCode: $("#hdnEmployeeCode").val(),
            EmployeeName: $(".admin-emponboardadd-name").text().trim(),
            DOJ: $("#emponboardadd-doj").val(),
            EmploymentType: $(".admin-emponboardadd-types-info").eq(1).text().trim(),
            Location: $(".admin-emponboardadd-types-info").eq(2).text().trim(),
            Department: $(".admin-emponboardadd-types-info").eq(3).text().trim(),
            Designation: $(".admin-emponboardadd-designation").text().trim(),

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
            SubmittedDate: $("#emponboardadd-submitteddate").val()
        };

        $.ajax({
            url: '/Onboarding/SaveOnboarding',
            type: 'POST',
            data: JSON.stringify(onboardingData),
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                if (response.success) {
                    alert(response.message);
                } else {
                    alert("Failed: " + response.message);
                }
            },
            error: function (xhr, status, error) {
                alert("Error: " + error);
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
