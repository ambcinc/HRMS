let selectedFiles = [];

$(document).ready(function () {
   
    $(".existing-image").each(function () {
        let index = $(this).data("index");
        let imgPath = $(this).find("img").attr("src");

        selectedFiles.push({ existing: true, index: index, path: imgPath });
        
        $(this).find(".emp-it-ticketing-view-uploaded-image-close").hide();
    });

    $("#emp-it-ticketing-view-attach-file-upload").change(function (e) {
        let files = Array.from(e.target.files);
        let container = $("#imagePreviewContainer");

        if (selectedFiles.length + files.length > 4) {
            $("#emp-it-ticketing-view-attach-error").text("You can upload maximum 4 images.");
            return;
        } else {
            $("#emp-it-ticketing-view-attach-error").empty();
        }

        files.forEach((file) => {
            if (file.type.match("image.*")) {
                selectedFiles.push(file);

                let reader = new FileReader();
                reader.onload = function (event) {
                    let imgBlock = `
                        <div class="emp-it-ticketing-view-upload-preview" data-index="${selectedFiles.length - 1}">
                            <img src="${event.target.result}" class="uploaded-ticket-img" />
                            <span class="emp-it-ticketing-view-uploaded-image-close">
                                <i class="fa fa-times-circle" aria-hidden="true"></i>
                            </span>
                        </div>`;
                    container.append(imgBlock);
                };
                reader.readAsDataURL(file);
            }
        });

        $(this).val('');
    });
    
    $(document).on("click", ".emp-it-ticketing-view-uploaded-image-close", function () {
        let preview = $(this).closest(".emp-it-ticketing-view-upload-preview");
        let index = preview.data("index");

        selectedFiles.splice(index, 1);
        preview.remove();
        $("#emp-it-ticketing-view-attach-error").empty();
    });
});



$(document).on('click', '.emp-it-ticket-submit', function (event) {
    event.preventDefault();

    $('.error-message').text('');
    $('.form-control').removeClass('is-invalid');
    $('#emp-it-ticket-success').remove();

    var status = $('#emp-itticket-status').val();
    var comments = $('#emp-itticket-comments').val();
    var files = selectedFiles || [];
    var isValid = true;

    if (!status) {
        $('#emp-itticket-status').addClass('is-invalid');
        $('#emp-itticket-status-error').text('Status is required.');
        isValid = false;
    }

    if (isValid) {
        var formData = new FormData();
        formData.append("TicketNo", $('#ticketNoInput').data('ticketnum'));
        formData.append("Status", status);
        formData.append("Comment", comments);

        for (var i = 0; i < files.length && i < 4; i++) {
            let key = i === 0 ? "TicketcloseImage" : "TicketcloseImage" + i;
            formData.append(key, files[i], files[i].name);
        }
             
        if (status === "Re-Open") {
            formData.append("ReopenedComments", comments);
        }
        else if (status === "Resolved") {
            formData.append("Comment", comments);
        }
        else if (status === "On Hold") {
            formData.append("OnHoldReason", comments);
        }
        else if (status === "Cancelled") {
            formData.append("CancelledReason", comments);
        }

        $.ajax({
            url: '/EmpTicketing/UpdateITTicketStatus',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            beforeSend: function () {
                $('.show-progress').show();
            },
            success: function (response) {
                $('.show-progress').hide();
                $('#emp-it-ticket-success-container').empty();

                if (response.success) {
                    $('#emp-it-ticket-success-container').html(
                        '<div id="emp-it-ticket-success" class="text-success mt-1">Ticket ' + status + ' successfully.</div>'
                    );

                    if (status === "Resolved") {
                        $('#emp-itticket-status').val('Resolved');
                        $('#emp-itticket-comments').val(response.comment || comments).show();
                    }

                    setTimeout(() => {
                        $('#emp-it-ticket-success').fadeOut('slow', function () {
                            $(this).remove();
                            window.location.href = "/EmpTicketing/ItTicketResolve";
                        });
                    }, 3000);
                } else {
                    $('#emp-it-ticket-success-container').html(
                        '<div id="emp-it-ticket-success" class="text-danger mt-1">Error: ' + response.message + '</div>'
                    );
                }
            },

            error: function (xhr, status, error) {
                $('.show-progress').hide();
                $('.emp-itticket-submit').append(
                    '<div id="emp-it-ticket-success" class="text-danger mt-2">An error occurred: ' + error + '</div>'
                );
                                
                setTimeout(() => {
                    $('#emp-it-ticket-success').fadeOut('slow', function () {
                        $(this).remove();
                        window.location.href = "/EmpTicketing/ItTicketResolve";
                    });
                }, 3000);
            }
        });
    }
});

$('#emp-itticket-status').on('change', function () {
    if ($(this).val() === "Resolved") {
        $('.div-emp-itticket-comments').show();
    } else {
        $('.div-emp-itticket-comments').hide();
        $('#emp-itticket-comments').val('');
    }
});

