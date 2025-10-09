$(document).on("click", ".btn-emp-exitfeedbackview-submit", function (e) {
    e.preventDefault();
    var isValid = true;

   
    $("input, textarea").removeClass("is-invalid");
    $(".invalid-feedback").hide();
    $(".rating-block").removeClass("is-invalid");

    var formData = {};

   
    if ($(".emp-ef-exitfeedbackview-b1 input[type=checkbox]:checked").length === 0) {
        $("#reasonError").show();  
        isValid = false;
    } else {
        $("#reasonError").hide();
    }

    formData.Reason_HigherStudies = $("#emp-exitfeedbackview-higherstudies").is(":checked") ? 1 : 0;
    formData.Reason_HealthFactors = $("#emp-exitfeedbackview-healthfactors").is(":checked") ? 1 : 0;
    formData.Reason_BetterOpportunity = $("#emp-exitfeedbackview-bettersalary").is(":checked") ? 1 : 0;
    formData.Reason_Relocation = $("#emp-exitfeedbackview-relocation").is(":checked") ? 1 : 0;
    formData.Reason_PersonalReasons = $("#emp-exitfeedbackview-personalreasons").is(":checked") ? 1 : 0;
    formData.Reason_JobDifferent = $("#emp-exitfeedbackview-jobdiff").is(":checked") ? 1 : 0;
    formData.Reason_OverseasOpportunity = $("#emp-exitfeedbackview-overseas").is(":checked") ? 1 : 0;
    formData.Reason_Others = $("#emp-exitfeedbackview-others").is(":checked") ? 1 : 0;
    formData.Reason_OthersText = $("#exitfeedbackview-b3-comment").val();

    
    for (let i = 1; i <= 6; i++) {
        let group = $("input[name='f" + i + "-rate']");
        let label = $("#ratingLabel" + i); 
        if (group.filter(":checked").length === 0) {
            label.addClass("text-danger"); 
            isValid = false;
        } else {
            label.removeClass("text-danger"); 
        }
    }


    formData.Rating_WorkEnvironment = $("input[name='f1-rate']:checked").val();
    formData.Rating_CompanyCulture = $("input[name='f2-rate']:checked").val();
    formData.Rating_RoleResponsibilities = $("input[name='f3-rate']:checked").val();
    formData.Rating_CareerGrowth = $("input[name='f4-rate']:checked").val();
    formData.Rating_WorkLifeBalance = $("input[name='f5-rate']:checked").val();
    formData.Rating_Recognition = $("input[name='f6-rate']:checked").val();
   
    function validateYesNo(name, commentSelector, objField, commentField, errorId) {
        var selected = $("input[name='" + name + "']:checked");
        var comment = $(commentSelector).val() || "";

        if (selected.length === 0) {
            $("#" + errorId).show();
            isValid = false;
            formData[objField] = null;
        } else {
            $("#" + errorId).hide();
            var value = selected.val();
            formData[objField] = value === "1" ? "Yes" : "No";  // ✅ store Yes or No
        }

        formData[commentField] = comment;
    }


    validateYesNo("jobeffective", "#exitfeedbackview-b3-comment", "ResourcesProvided", "ResourcesProvided_Comments", "yesNoError1");
    validateYesNo("exitfeedbackview-role", "#exitfeedbackview-b4-comment", "TeamSupport", "TeamSupport_Comments", "yesNoError2");
    validateYesNo("exitfeedbackview-skill", "#exitfeedbackview-b5-comment", "SkillsUtilized", "SkillsUtilized_Comments", "yesNoError3");
    validateYesNo("exitfeedbackview-benefits", "#exitfeedbackview-b6-comment", "CompensationSatisfaction", "CompensationSatisfaction_Comments", "yesNoError4");
    validateYesNo("exitfeedbackview-appreciated", "#exitfeedbackview-b7-comment", "WorkAcknowledged", "WorkAcknowledged_Comments", "yesNoError5");
    validateYesNo("exitfeedbackview-future", "#exitfeedbackview-b8-comment", "RejoinFuture", "RejoinFuture_Comments", "yesNoError6");
    validateYesNo("exitfeedbackview-recommend", "#exitfeedbackview-b9-comment", "RecommendCompany", "RecommendCompany_Comments", "yesNoError7");


   
    formData.EmployeeID = $("#empId").val();

    if (!isValid) {
        return;
    }

    $(".show-progress").show();

    $.ajax({
        url: '/Exit/SaveFeedback',
        type: 'POST',
        data: JSON.stringify(formData),
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            $(".show-progress").hide();
            if (response.success) {
                alert("Feedback saved successfully. Moving to Exit Agreement tab.");

                // --- Switch to Tab 3 ---
                $('#tab1, #tab2').removeClass('show active');
                $('#tab3').addClass('show active');

                $('#tab1-link, #tab2-link').removeClass('active').attr("aria-selected", "false");
                $('#tab3-link').addClass('active').attr("aria-selected", "true");
            } else {
                alert("Error: " + response.message);
            }
        },
        error: function (xhr, status, error) {
            $(".show-progress").hide();
            console.error("Save failed:", error);
            alert("Error saving feedback. Please try again.");
        }
    });
});


$(document).on("change", ".emp-ef-exitfeedbackview-b1 input[type=checkbox]", function () {
    if ($(".emp-ef-exitfeedbackview-b1 input[type=checkbox]:checked").length > 0) {
        $("#reasonError").hide();
    }
});


$(document).on("change", "input[type=radio]", function () {
    let group = $(this).attr("name");

   
    if (group.includes("-rate")) {
        let index = group.replace("f", "").replace("-rate", "");
        $("#ratingLabel" + index).removeClass("text-danger");
    }
       
    let yesNoBlock = $(this).closest(".emp-ef-exitfeedbackview-block-content");
    yesNoBlock.find(".invalid-feedback").hide(); 
    yesNoBlock.find("label").removeClass("text-danger");
});


