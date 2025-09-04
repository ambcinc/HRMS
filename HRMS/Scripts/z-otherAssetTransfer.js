$(document).on('click', '.otherasset-info-view', function () {
    var sno = $(this).attr("data-assetid");
    window.location.href = '/PeripheralAsset/AssetView?sno=' + sno;
    return;
});


$(document).on('click', '.Asset-id-select', function () {
    var sno = $(this).attr("data-assetid");
    window.location.href = '/PeripheralAsset/AssetView?sno=' + sno;
    return;
});

$(document).on('click', '.otherasset-info-edit', function (event) {
    event.preventDefault();
    var sno = $(this).attr("data-assetid");
    window.location.href = '/PeripheralAsset/AddAsset?sno=' + sno;
});






function FormattedTransferDate(dateString) {
    var date = new Date(dateString);
    var year = date.getFullYear();
    var month = ('0' + (date.getMonth() + 1)).slice(-2);
    var day = ('0' + date.getDate()).slice(-2);
    var formattedDate = year + '-' + month + '-' + day;
    return formattedDate;
}


$(document).on('click', '.otherasset-info-transfer', function (event) {
    event.preventDefault();


    // Clear the previous values in the modal fields
    $('.isotherassettransferred').text("");
    $('#otherAssetTransfer-Location').val('').prop('selected', true);
    $('#otherAssetTransfer-Employee').val('').prop('selected', true);
    $('#otherAssetTransfer-AssignedBy').val('').prop('selected', true);
    $('#otherAssetTransfer-TransferDate').val('');

    var sno = $(this).attr("data-assetid");
    $('#otherassettransfer-popup').modal('show');
    $.ajax({
        url: '/PeripheralAsset/assettransfer',
        type: 'GET',
        data: { sno: sno },
        success: function (response) {
            data = $.parseJSON(response);

            $('.otherasset-transer-asseid').text(data.EditAssets.AssetID);
            if (data.AllocatedEmpInfo != null) {
                $('.otherasseettrasfer-assign-name').text(data.AllocatedEmpInfo.EmployeeName);
                $('.otherasseettrasfer-assign-designation').text(data.AllocatedEmpInfo.Designation);
                $('.otherasseet-transfer-image').attr("src", "/assets/empimages/" + data.AllocatedEmpInfo.EmployeeID + ".jpeg")
            }
            else {
                $('.otherasseettrasfer-assign-name').text("NA");
                $('.otherasseettrasfer-assign-designation').text("NA");
                $('.otherasseet-transfer-image').attr("src", "/assets/asset-icon-3.png")
            }
            $('.otherasseettrasfer-assign-location').text(data.EditAssets.Location);
            $('.otherasseettrasfer-assign-olddate').text(
                data.EditAssets.AssignedDate
                    ? FormattedTransferDate(data.EditAssets.AssignedDate)
                    : 'N/A'
            );
            $('.otherasseettrasfer-assign-oldassignby').text(data.EditAssets.AssignedBy);
            $('.otherasset-transer-assesno').text(data.EditAssets.SNo);
        },
        error: function (xhr, status, error) {
            alert("An error occurred: " + error);
        }
    });
});


$(document).on('click', '.otherassettransfer-purchaseinfo-Cancel', function (event) {
    event.preventDefault();
    if ($('.isotherassettransferred').text() == "yes") {
        window.location.href = "/PeripheralAsset/Index";
        return;
    }

    $('#otherassettransfer-popup').modal('hide');
});


$(document).on('click', '.otherassettransfer-Transfer', function (event) {
    $('.isotherassettransferred').text("");
    event.preventDefault();
    var recordsno = $('.otherasset-transer-assesno').text();

    $('.form-control').removeClass('is-invalid');
    var isValid = true;

    var locationName = $('#otherAssetTransfer-Location').val();
    if (!locationName) {
        $('#otherAssetTransfer-Location').addClass('is-invalid');
        isValid = false;
    } else {
        $('#otherAssetTransfer-Location').removeClass('is-invalid');
    }

    var employeeId = $('#otherAssetTransfer-Employee').val();
    var employeeName = $('#otherAssetTransfer-Employee option:selected').text();

    if (!employeeId) {
        $('#otherAssetTransfer-Employee').addClass('is-invalid');
        isValid = false;
    } else {
        $('#otherAssetTransfer-Employee').removeClass('is-invalid');
    }

    var assignedById = $('#otherAssetTransfer-AssignedBy').val();
    var assignedByName = $('#otherAssetTransfer-AssignedBy option:selected').text();
    if (!assignedById) {
        $('#otherAssetTransfer-AssignedBy').addClass('is-invalid');
        isValid = false;
    } else {
        $('#otherAssetTransfer-AssignedBy').removeClass('is-invalid');
    }

    var transferDate = $('#otherAssetTransfer-TransferDate').val();
    if (!transferDate) {
        $('#otherAssetTransfer-TransferDate').addClass('is-invalid');
        isValid = false;
    } else {
        $('#otherAssetTransfer-TransferDate').removeClass('is-invalid');
    }

    if (isValid) {
        var assetTransferPostModel = {
            allocatedempid: employeeId,
            allocatedempname: employeeName,
            assignedbyid: assignedById,
            assignedbyname: assignedByName,
            transferdate: transferDate,
            sno: recordsno,
            location: $('#otherAssetTransfer-Location').val()
        };

        // 🔵 Show spinner before sending request
        $('.popup-spinner-container').show();

        $.ajax({
            url: '/PeripheralAsset/AssetTransferSubmit',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(assetTransferPostModel),
            success: function (response) {
                // 🔵 Hide spinner when done
                $('.popup-spinner-container').hide();

                if (response.StatusCode == 200) {
                    $('.isotherassettransferred').text("yes");
                    $('#otherassettransfer-message').html(
                        `<div class="alert alert-success" style="color: green;">${response.Message || "Asset transfer successful!"}</div>`
                    );
                } else {
                    $('.isotherassettransferred').text("");
                    $('#otherassettransfer-message').html(
                        `<div class="alert alert-danger" style="color: red;">Asset transfer failed! ${response.Message || "Please try again."}</div>`
                    );
                }
            },
            error: function (xhr, status, error) {
                // 🔵 Hide spinner even if error
                $('.popup-spinner-container').hide();

                let errMsg = "";
                try {
                    let resp = JSON.parse(xhr.responseText);
                    errMsg = resp.Message || error;
                } catch (e) {
                    errMsg = error;
                }

                $('.isotherassettransferred').text("");
                $('#otherassettransfer-message').html(
                    `<div class="alert alert-danger" style="color: red;">An error occurred: ${errMsg}</div>`
                );
            }
        });
    } else {
        $('#otherassettransfer-message').html(
            `<div class="alert alert-danger" style="color: red;">Please fill all required fields.</div>`
        );
    }
});



$('#otherAssetTransfer-Location').on('change', function () {
    var selectedLocation = $(this).val();

    if (selectedLocation) {
        $.ajax({
            url: '/PeripheralAsset/getemployeesbylocation',
            type: 'GET',
            data: { Location: selectedLocation },
            success: function (employees) {
                var employeeDropdown = $('#otherAssetTransfer-Employee');
                employeeDropdown.empty(); // Clear existing options
                employeeDropdown.append('<option value="">Select Employee</option>');

                // Populate dropdown with filtered employees
                employees.forEach(function (employee) {
                    employeeDropdown.append(`<option value="${employee.EmployeeID}">${employee.EmployeeName}</option>`);
                });
            },
            error: function (xhr, status, error) {
                $('#otherassettransfer-message').html(`<div class="alert alert-danger" style="color: red;">An error occurred while loading employees: ${error}</div>`);
            }
        });
    } else {
        $('#otherAssetTransfer-Employee').empty().append('<option value="">Select Employee</option>');
    }
});




$(document).on('click', '.otherasset-info-delete', function () {
    var assetId = $(this).attr('data-assetid');
    var assetName = $(this).attr('data-assetname');
    $('#isotherAssetDeleted').text("");

    $('#otherassetNameToDelete').text(assetName);
    $('#deleteotherAssetModal').modal('show');

    $('#confirmDeleteotherAsset').off('click').on('click', function () {
        $.ajax({
            url: '/PeripheralAsset/deleteasset',
            type: 'POST',
            data: { sno: assetId },
            success: function (response) {
                if (response.StatusCode === 200) {
                    $('#deleteMessage').removeClass('alert-danger').addClass('alert-success');
                    $('#deleteMessage').html('Asset deleted successfully!').show();
                    $('#isotherAssetDeleted').text("yes");
                } else {
                    $('#deleteMessage').removeClass('alert-success').addClass('alert-danger');
                    $('#deleteMessage').html('Failed to delete asset! Please try again.').show();
                    $('#isotherAssetDeleted').text("");
                }
            },
            error: function (xhr, status, error) {
                $('#deleteMessage').removeClass('alert-success').addClass('alert-danger');
                $('#deleteMessage').html('An error occurred: ' + error).show();
                $('#isotherAssetDeleted').text("");
            }
        });
    });
});

$(document).on('click', '.otherasset-delete-refresh', function (event) {
    event.preventDefault();
    if ($('#isotherAssetDeleted').text() == "yes") {
        window.location.href = "/PeripheralAsset/index";
        return;
    }

    $('#deleteotherAssetModal').modal('hide');
});

