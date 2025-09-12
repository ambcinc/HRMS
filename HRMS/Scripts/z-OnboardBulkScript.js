function downloademponboardTemplate() {
    var link = document.createElement('a');
    link.href = '/assets/templates/Onboarding_SampleTemplate.xlsx';
    link.download = 'Onboarding_SampleTemplate.xlsx';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}


$(".btn-emponboard-import-submit").on("click", function () {
    var fileInput = document.getElementById("emponboard-file-upload-input");
    if (fileInput.files.length === 0) {
        $("#emponboardImportSuccessModal .emponboard-success-message")
            .css("color", "red")
            .text("Please select a file first.");
        $("#emponboardImportSuccessModal").modal("show");
        return;
    }

    var formData = new FormData();
    formData.append("file", fileInput.files[0]);

    $.ajax({
        url: '/Onboarding/ImportOnboarding',
        type: 'POST',
        data: formData,
        contentType: false,
        processData: false,
        success: function (res) {
            if (res.success || res.StatusCode === 200) {
                $("#emponboardImportSuccessModal .emponboard-success-message")
                    .css("color", "green")
                    .text(res.message || "Onboarding imported successfully!");
            } else {
                $("#emponboardImportSuccessModal .emponboard-success-message")
                    .css("color", "red")
                    .text(res.message || "Import failed. Please check your file.");
            }
            $("#emponboardImportSuccessModal").modal("show");
        },
        error: function (xhr, status, error) {
            $("#emponboardImportSuccessModal .emponboard-success-message")
                .css("color", "red")
                .text("Error uploading file. Please try again.");
            $("#emponboardImportSuccessModal").modal("show");
        }
    });
});

$(".btn-emponboard-refreshpage").on("click", function () {
    location.reload();
});