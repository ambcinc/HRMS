$(document).on("click", ".btn-emp-exitfeedbackview-submit", function (e) {
    e.preventDefault();
    var isValid = true;

    // reset all borders
    $("input, textarea").removeClass("is-invalid");

    var formData = {};

    // ✅ Reasons (at least one checkbox)
    if ($(".emp-exitfeedbackview-reasons input[type=checkbox]:checked").length === 0) {
        $(".emp-exitfeedbackview-reasons").addClass("is-invalid");
        isValid = false;
    } else {
        $(".emp-exitfeedbackview-reasons").removeClass("is-invalid");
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

    // ✅ Ratings (radio groups)
    for (let i = 1; i <= 6; i++) {
        let group = $("input[name='f" + i + "-rate']");
        if (group.filter(":checked").length === 0) {
            group.closest(".emp-exitfeedbackview-rating-block").addClass("is-invalid");
            isValid = false;
        } else {
            group.closest(".emp-exitfeedbackview-rating-block").removeClass("is-invalid");
        }
    }
    formData.Rating_WorkEnvironment = $("input[name='f1-rate']:checked").val();
    formData.Rating_CompanyCulture = $("input[name='f2-rate']:checked").val();
    formData.Rating_RoleResponsibilities = $("input[name='f3-rate']:checked").val();
    formData.Rating_CareerGrowth = $("input[name='f4-rate']:checked").val();
    formData.Rating_WorkLifeBalance = $("input[name='f5-rate']:checked").val();
    formData.Rating_Recognition = $("input[name='f6-rate']:checked").val();

    // ✅ Yes/No groups
    function validateYesNo(name, commentSelector) {
        var selected = $("input[name='" + name + "']:checked");
        var wrapper = $("input[name='" + name + "']").closest(".exitfeedbackview-yes-no");
        if (selected.length === 0) {
            wrapper.addClass("is-invalid");
            isValid = false;
            return { val: null, comment: $(commentSelector).val() };
        } else {
            wrapper.removeClass("is-invalid");
            return { val: selected.attr("id").includes("yes") ? 1 : 0, comment: $(commentSelector).val() };
        }
    }

    var jobEff = validateYesNo("jobeffective", "#exitfeedbackview-b3-comment");
    formData.JobEffective = jobEff.val;
    formData.JobEffectiveComment = jobEff.comment;

    var teamSup = validateYesNo("exitfeedbackview-role", "#exitfeedbackview-b4-comment");
    formData.TeamSupport = teamSup.val;
    formData.TeamSupportComment = teamSup.comment;

    var skillsU = validateYesNo("exitfeedbackview-skill", "#exitfeedbackview-b5-comment");
    formData.SkillsUtilized = skillsU.val;
    formData.SkillsUtilizedComment = skillsU.comment;

    var compB = validateYesNo("exitfeedbackview-benefits", "#exitfeedbackview-b6-comment");
    formData.CompBenefits = compB.val;
    formData.CompBenefitsComment = compB.comment;

    var ack = validateYesNo("exitfeedbackview-appreciated", "#exitfeedbackview-b7-comment");
    formData.Acknowledged = ack.val;
    formData.AcknowledgedComment = ack.comment;

    var fReturn = validateYesNo("exitfeedbackview-future", "#exitfeedbackview-b8-comment");
    formData.FutureReturn = fReturn.val;
    formData.FutureReturnComment = fReturn.comment;

    var recC = validateYesNo("exitfeedbackview-recommend", "#exitfeedbackview-b9-comment");
    formData.RecommendCompany = recC.val;
    formData.RecommendCompanyComment = recC.comment;

    formData.EmployeeID = $("#empId").val();

    // Stop submission if invalid
    if (!isValid) {
        return;
    }

    // ✅ Ajax submit
    $.ajax({
        url: '/Exit/SaveFeedback',
        type: 'POST',
        data: JSON.stringify(formData),
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.success) {
                // Move to next tab
                $('#tab1').removeClass('show active');
                $('#tab2').addClass('show active');

                $('#tab1-link').removeClass('active').attr("aria-selected", "false");
                $('#tab2-link').addClass('active').attr("aria-selected", "true");
            } else {
                alert("Error: " + response.message);
            }
        },
        error: function (xhr, status, error) {
            console.error("Save failed:", error);
        }
    });
});
