$(document).ready(function () {
    $('#raiseticketempname, #raisetickettickettype, #raiseticketpriority').select2();

    $("#itsupport-raiseticket-attach-file-upload").change(function (e) {
        $('#raiseTicketForm .itsupport-raiseticketing-upload-right').empty();
        for (var i = 0; i < e.originalEvent.srcElement.files.length; i++) {
            var file = e.originalEvent.srcElement.files[i];
            var img = document.createElement("img");
            var reader = new FileReader();
            reader.onloadend = function () {
                img.src = reader.result;
            }
            reader.readAsDataURL(file);
            $("#raiseTicketForm .itsupport-raiseticketing-upload-right").append(img);
            $("#raiseTicketForm .itsupport-raiseticketing-upload-right").append("<span class='itsupport-raiseticket-uploaded-image-close'><i class='fa fa-times-circle' aria-hidden='true'></i></span>");
        }
    });

    $(document).on("click", ".itsupport-raiseticket-uploaded-image-close", function () {
        $('#raiseTicketForm .itsupport-raiseticket-file-name').empty();
        $('#raiseTicketForm .itsupport-raiseticketing-upload-right').empty();
    });

});

$("#it-category-wrapper, #hr-category-wrapper").hide();

$("#raisetickettickettype").on("change", function () {
    var selectedType = $(this).val();

    if (selectedType === "IT") {
        $("#it-category-wrapper").show();
        $("#hr-category-wrapper").hide();
        $("#hr-raiseticketcategory").val("");
    }
    else if (selectedType === "HR") {
        $("#hr-category-wrapper").show();
        $("#it-category-wrapper").hide();
        $("#it-raiseticketcategory").val("");
    }
    else {
        $("#it-category-wrapper, #hr-category-wrapper").hide();
        $("#it-raiseticketcategory, #hr-raiseticketcategory").val("");
    }
});


$(document).ready(function () {

    $(document).on("click", ".admin-raiseticket", function (e) {
        e.preventDefault();

        let isValid = true;
      
        function validateField(selector) {
            let $field = $(selector);
            if ($field.val() === null || $field.val() === "" || $field.val() === undefined) {
                $field.addClass("is-invalid").removeClass("is-valid");
                if ($field.hasClass("select2-hidden-accessible")) {
                    $field.next(".select2").find(".select2-selection").addClass("is-invalid").removeClass("is-valid");
                }
                isValid = false;
            } else {
                $field.addClass("is-valid").removeClass("is-invalid");
                if ($field.hasClass("select2-hidden-accessible")) {
                    $field.next(".select2").find(".select2-selection").addClass("is-valid").removeClass("is-invalid");
                }
            }
        }

       
        validateField("#raiseticketempname");
        validateField("#raisetickettickettype");
        validateField("#raiseticketsubject");
        validateField("#raiseticketdescription");
        validateField("#raiseticketpriority");

        let selectedType = $("#raisetickettickettype").val();
        if (selectedType === "IT") {
            validateField("#it-raiseticketcategory");
        } else if (selectedType === "HR") {
            validateField("#hr-raiseticketcategory");
        }

        if (!isValid) return; 
             
        var formData = new FormData();
        formData.append("ticket.EmployeeID", $("#raiseticketempname").val());
        formData.append("ticket.EmployeeName", $("#raiseticketempname option:selected").data("empname"));
        formData.append("ticket.OfficialEmailID", $("#raiseticketempname option:selected").data("empemailid"));
        formData.append("ticket.TicketType", selectedType);
        formData.append("ticket.Subject", $("#raiseticketsubject").val());
        formData.append("ticket.Description", $("#raiseticketdescription").val());
        formData.append("ticket.Priority", $("#raiseticketpriority").val());

        if (selectedType === "IT") {
            formData.append("ticket.Category", $("#it-raiseticketcategory").val());
        } else if (selectedType === "HR") {
            formData.append("ticket.Category", $("#hr-raiseticketcategory").val());
        }

        var fileInput = $("#itsupport-raiseticket-attach-file-upload")[0];
        if (fileInput.files.length > 0) {
            formData.append("AttatchimageFile", fileInput.files[0]);
        }

        $(".show-progress").show();

        $.ajax({
            url: '/AdminTicketing/SaveTicket',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (res) {
                var message = res.success
                    ? "Ticket raised successfully. Ticket No: " + res.ticketNo
                    : "Error: " + res.message;
                showPopup(message, res.success);
            },
            error: function () {
                showPopup("Something went wrong!", false);
            },
            complete: function () {
                $(".show-progress").hide();
            }
        });
    });


    $(document).on("change input", ".form-control, select", function () {
        let $field = $(this);
        if ($field.val() && $field.val() !== "") {
            $field.addClass("is-valid").removeClass("is-invalid");
            if ($field.hasClass("select2-hidden-accessible")) {
                $field.next(".select2").find(".select2-selection").addClass("is-valid").removeClass("is-invalid");
            }
        } else {
            $field.addClass("is-invalid").removeClass("is-valid");
            if ($field.hasClass("select2-hidden-accessible")) {
                $field.next(".select2").find(".select2-selection").addClass("is-invalid").removeClass("is-valid");
            }
        }
    });


    function showPopup(message, isSuccess) {
        var $modal = $("#TicketingmessageModal");
        var $message = $("#modalMessage");

        $message.html(message).css({
            "color": isSuccess ? "#28A745" : "#DC3545"
        });

        $modal.modal("show");

        setTimeout(function () {
            $modal.modal("hide");
            if (isSuccess) {
                window.location.href = "/AdminTicketing/ITTicketing";
            }
        }, 3000);
    }

    $(document).on("click", ".btn-adminraiseclose", function () {
        $("#TicketingmessageModal").modal("hide");
    });


});

$(document).on("click", ".btn-itsupport-raiseticket-cancel", function () {
    window.location.href = "/AdminTicketing/ITTicketing";
});
