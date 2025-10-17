$(document).on("click", ".btn-close-refreshpage", function (e) {
    e.preventDefault();
    window.location.replace("/adminticketing/itticketing");
});

$(document).on('click', '.admin-it-ticket-back', function () {
    window.location.href = "/adminticketing/itticketing";
});

let selectedFiles = []; // keep uploaded files in memory

$(document).ready(function () {
    $("#admin-it-attach-file-upload").change(function (e) {
        let files = Array.from(e.target.files);
        let container = $("#admin-ticket-it-Form .admin-it-upload-right");

        if (selectedFiles.length + files.length > 4) {
            $("#admin-it-attach-error").text("You can upload maximum 4 images.");
            return;
        } else {
            $("#admin-it-attach-error").empty();
        }

        files.forEach((file, index) => {
            if (file.type.match("image.*")) {
                selectedFiles.push(file); // store in memory

                let reader = new FileReader();
                reader.onload = function (event) {
                    let imgBlock = `
                        <div class="admin-it-upload-preview" data-index="${selectedFiles.length - 1}">
                            <img src="${event.target.result}" class="uploaded-ticket-img" />
                            <span class="admin-it-uploaded-image-close">
                                <i class="fa fa-times-circle" aria-hidden="true"></i>
                            </span>
                        </div>
                        `;
                    container.append(imgBlock);
                };
                reader.readAsDataURL(file);
            }
        });

        // reset input so same file can be chosen again if needed
        $(this).val('');
    });

    // Remove uploaded image
    $(document).on("click", ".admin-it-uploaded-image-close", function () {
        let preview = $(this).closest(".admin-it-upload-preview");
        let index = preview.data("index");

        // remove from memory
        selectedFiles.splice(index, 1);

        preview.remove();
        $("#admin-it-attach-error").empty();
    });
});
$(".admin-it-ticket-assign").click(function () {
    var ticketNo = $("#ticketNoInput").data("ticketnum");
    var status = $("#admin-itticket-status").val();
    var assignedToSelect = $("#admin-itticket-closedby");
    var assignedToId = assignedToSelect.val();
    var assignedToName = assignedToSelect.find("option:selected").text();

    // Clear previous messages
    $("#assign-msg").remove();

    // Validation
    if (!status) {
        $(".admin-itticket-submit").append('<div id="assign-msg" style="color: red; margin-top:5px;">Please select status</div>');
        setTimeout(function () { $("#assign-msg").fadeOut(); }, 3000);
        return;
    }
    if (!assignedToId) {
        $(".admin-itticket-submit").append('<div id="assign-msg" style="color: red; margin-top:5px;">Please select employee</div>');
        setTimeout(function () { $("#assign-msg").fadeOut(); }, 3000);
        return;
    }

    $.ajax({
        url: "/adminticketing/AssignTicket",
        type: 'POST',
        data: {
            ticketNo: ticketNo,
            status: status,
            assignedToId: assignedToId,
            assignedToName: assignedToName
        },
        success: function (response) {
            var msgColor = response.success ? "green" : "red";
            var msgText = response.success
                ? "Successfully Assigned Ticket " + ticketNo
                : response.message;

            $(".admin-itticket-submit").append('<div id="assign-msg" style="color:' + msgColor + '; margin-top:5px;">' + msgText + '</div>');
           
            setTimeout(function () { $("#assign-msg").fadeOut(); }, 3000);
        },
        error: function () {
            $(".admin-itticket-submit").append('<div id="assign-msg" style="color: red; margin-top:5px;">Error assigning ticket</div>');
            setTimeout(function () { $("#assign-msg").fadeOut(); }, 3000);
        }
    });
});


