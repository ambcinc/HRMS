$(document).ready(function () {
    if (!$.fn.DataTable.isDataTable('#admin_candidatelist_jobreferal')) {
        $('#admin_candidatelist_jobreferal').DataTable({
            "paging": false,
            "searching": false,
            "ordering": false,
            //"scrollCollapse": true,
            "info": true,
            "autoWidth": false,
            "lengthMenu": [[7, 14, 21, -1], [7, 14, 21, "All"]],
            "columnDefs": [
                { "orderable": false, "targets": 1 },
                { "orderable": false, "targets": 3 }
            ]
        });
    }
});

function togglejobreferalActionOptions(iconElement, event) {
    const optionsMenu = $(iconElement).siblings('.admin-jobreferal-dataoptions');
    $('.admin-jobreferal-dataoptions').not(optionsMenu).hide();
    optionsMenu.toggle();
    event.stopPropagation();
}

$(document).click(function (event) {
    // Check if the click was outside the icon and the dropdown
    if (!$(event.target).closest('.admin-jobreferal-data-options, .admin-jobreferal-dataoptions').length) {
        // Hide all open dropdowns
        $('.admin-jobreferal-dataoptions').hide();
    }
});


$(document).on('click', '.admin-jobreferal-edit', function (event) {
    var jobid = $(this).attr("data-jobid");
    window.location.href = "/admindashboard/adminpostjobs?jobid=" + jobid;
    return;
});


let selectedJobId = null;


$(document).on('click', '.admin-jobreferal-delete', function () {
    selectedJobId = $(this).data('jobid');
});

$(document).on('click', '.delete-jobreferaldelete', function () {
    if (selectedJobId) {
        $.ajax({
            url: '/admindashboard/deletejob',
            type: 'POST',
            data: { jobId: selectedJobId },
            success: function (response) {
                if (response.success) {
                    $('.delete-message')
                        .text("Job deleted successfully!")
                        .addClass('text-success')
                        .removeClass('text-danger');
                    /* $('#adminJobReferralDeleteModal').modal('hide');*/

                    $(`.admin-jobreferal-edit[data-jobid="${selectedJobId}"]`).closest('.admin-jobreferal-data-block').remove();
                } else {
                    $('#modalMessage')
                        .text("Error: " + response.message)
                        .addClass('text-danger')
                        .removeClass('text-success');
                }
            },
            error: function (xhr, status, error) {
                console.log("Error deleting job:", status, error);
                $('.delete-message')
                    .text("An error occurred: " + error)
                    .addClass('text-danger')
                    .removeClass('text-success');
            }
        });
    }
});


$(document).ready(function () {
    function filterJobs(status) {
        $(".admin-jobreferal-data-block").each(function () {
            const jobStatus = $(this).find(".admin-jobreferal-data-status").text().trim().toLowerCase();

            if (status === "all") {
                $(this).show();
            } else if (status === "open" && jobStatus === "open") {
                $(this).show();
            } else if (status === "closed" && jobStatus === "closed") {
                $(this).show();
            } else {
                $(this).hide();
            }
        });
    }

    $("#all-jobs").on("click", function () {
        filterJobs("all");
        $(this).addClass("active").siblings().removeClass("active");
    });

    $("#open-jobs").on("click", function () {
        filterJobs("open");
        $(this).addClass("active").siblings().removeClass("active");
    });

    $("#closed-jobs").on("click", function () {
        filterJobs("closed");
        $(this).addClass("active").siblings().removeClass("active");
    });
});