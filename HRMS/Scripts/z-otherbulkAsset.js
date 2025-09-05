function downloadotherAssetTemplate() {
    var link = document.createElement('a');
    link.href = '/assets/templates/SampleotherAssetsImport.xlsx';
    link.download = 'AssetImportTemplate.xlsx';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

function handleotherAssetFileUpload(input) {
    const file = input.files[0];
    if (file) {
        document.getElementById('otherasset-uploaded-file-info').style.display = 'block';
        document.getElementById('otherasset-uploaded-file-text').innerText = 'Selected file: ' + file.name;
    }
}

$('.btn-otherasset-import-submit').click(function () {
    const fileInput = document.getElementById('otherasset-file-upload-input');
    const file = fileInput.files[0];

    if (!file) {
        alert("Please select a file before submitting.");
        return;
    }

    const formData = new FormData();
    formData.append("file", file);

    $.ajax({
        url: '/PeripheralAsset/AssetImport',
        type: 'POST',
        data: formData,
        contentType: false,
        processData: false,
        success: function (response) {
            if (response.StatusCode == 200) {
                $('#otherassetImportSuccessModal').modal('show');
                $('.otherasset-success-message').text(response.Message);
                $('.otherasset-success-message').css('color', 'green');
            } else {
                $('#otherassetImportSuccessModal').modal('show');
                $('.otherasset-success-message').text(response.Message);
                $('.otherasset-success-message').css('color', 'red');
            }
        },
        error: function (xhr, status, error) {
            $('#otherassetImportSuccessModal').modal('show');
            $('.otherasset-success-message').text(response.Message);
            $('.otherasset-success-message').css('color', 'red');
        }
    });
});

$(document).on("click", ".btn-otherasset-refreshpage", function (event) {
    event.preventDefault();
    window.location.href = "/PeripheralAsset/index";
    return;
});