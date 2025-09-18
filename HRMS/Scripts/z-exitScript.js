$(document).on('click', '.btn-emp-exitfeedbackview-submit', function () {
    
    var exitFeedbackData = {};
   
    exitFeedbackData.ReasonsForLeaving = [];
    $('#tab1 .form-check-input[type="checkbox"]:checked').each(function () {
        exitFeedbackData.ReasonsForLeaving.push($(this).attr("id"));
    });

  
    for (let i = 1; i <= 6; i++) {
        var ratingVal = $(`input[name="f${i}-rate"]:checked`).val();
        exitFeedbackData[`RatingF${i}`] = ratingVal || null;
    }

   
    exitFeedbackData.JobEffective = $('input[name="jobeffective"]:checked').attr("id");
    exitFeedbackData.JobEffectiveComment = $('#exitfeedbackview-b3-comment').val();

    exitFeedbackData.TeamSupport = $('input[name="exitfeedbackview-role"]:checked').attr("id");
    exitFeedbackData.TeamSupportComment = $('#exitfeedbackview-b4-comment').val();

    exitFeedbackData.SkillsUtilized = $('input[name="exitfeedbackview-skill"]:checked').attr("id");
    exitFeedbackData.SkillsUtilizedComment = $('#exitfeedbackview-b5-comment').val();

    exitFeedbackData.CompBenefits = $('input[name="exitfeedbackview-benefits"]:checked').attr("id");
    exitFeedbackData.CompBenefitsComment = $('#exitfeedbackview-b6-comment').val();

    exitFeedbackData.Appreciated = $('input[name="exitfeedbackview-appreciated"]:checked').attr("id");
    exitFeedbackData.AppreciatedComment = $('#exitfeedbackview-b7-comment').val();

    exitFeedbackData.FutureReturn = $('input[name="exitfeedbackview-future"]:checked').attr("id");
    exitFeedbackData.FutureReturnComment = $('#exitfeedbackview-b8-comment').val();

    exitFeedbackData.Recommend = $('input[name="exitfeedbackview-recommend"]:checked').attr("id");
    exitFeedbackData.RecommendComment = $('#exitfeedbackview-b9-comment').val();

    console.log("Collected Exit Feedback:", exitFeedbackData);

    // Step 4: Save to server
    $.ajax({
        url: '/admindashboard/saveexitfeedback',
        type: 'POST',
        data: exitFeedbackData,
        success: function (response) {
            if (response.JsonResponse.StatusCode == 200) {
                // ✅ Move to next tab
                $("#tab1-link").removeClass("active");
                $("#tab1").removeClass("show active");

                $("#tab2-link").addClass("active");
                $("#tab2").addClass("show active");

                alert("Exit Feedback saved successfully. Moving to next tab...");
            } else {
                alert(response.JsonResponse.Message || "Error saving feedback");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error saving Exit Feedback:", error);
            alert("Something went wrong while saving exit feedback.");
        }
    });
});
