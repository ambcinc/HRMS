$(document).ready(function () {
    // Initialize DataTable if not already initialized
    if (!$.fn.DataTable.isDataTable('#adminleaveHistoryTable')) {
        var table = $('#adminleaveHistoryTable').DataTable({
            "responsive": true,
            "paging": true,
            "searching": true,
            "ordering": false,
            "info": true,
            "autoWidth": false,
            "lengthMenu": [[7, 14, 21, -1], [7, 14, 21, "All"]]
        });
    }

    // Handle the "Select All" checkbox functionality
    $(document).on('change', '#selectAllrows', function () {
        var checked = $(this).is(':checked');
        $('#adminleaveHistoryTable tbody input[type="checkbox"]').prop('checked', checked);
    });

    // Dropdown menu toggle
    $('#dropdownMenuContent input[type="checkbox"]').change(function () {
        var columnIdx = $(this).closest('a').index() + 1;
        var isChecked = $(this).prop('checked');
        table.column(columnIdx).visible(isChecked);
    });

    $('#dropdownMenuContent input[type="checkbox"]').prop('checked', true);

    $(document).on('click', '#dropdownMenu', function () {
        $('#dropdownMenuContent').toggle();
    });

    $(document).on('click', function (event) {
        if (!$(event.target).closest('.dropdown-columns').length && !$(event.target).is('#dropdownMenu')) {
            $('#dropdownMenuContent').hide();
        }
    });

    // Employee search filter
    $(document).on('keyup', '#employeeSearch', function () {
        var value = $(this).val().toLowerCase();
        $('#employeeList .form-check').filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
        });
    });

    // Select All functionality in employee list
    $(document).on('change', '#selectAll', function () {
        var checked = $(this).is(':checked');
        $('#employeeList .form-check-input').not('#selectAll').prop('checked', checked);
        updateSelectedEmployees(); // Update the selected employees text
        filterTable(table);
    });

    // Function to update selected employees in button text
    function updateSelectedEmployees() {
        let selectedEmployees = [];
        $('#employeeList .form-check-input:checked').not('#selectAll').each(function () {
            let employeeName = $(this).siblings('label').find('span').text();
            selectedEmployees.push(employeeName);
        });

        // Update button text with selected employees
        let buttonText = 'Select Employees';
        if (selectedEmployees.length > 0) {
            if (selectedEmployees.length === 1) {
                buttonText = selectedEmployees[0];
            } else {
                buttonText = selectedEmployees.length + ' employees selected';
            }
        }
        $('#employeeDropdown').html(buttonText + ' <i class="fas fa-chevron-down ml-1"></i>');
    }

    // Event handler for checkbox change
    $(document).on('change', '#employeeList .form-check-input', function () {
        updateSelectedEmployees();
        filterTable(table);
    });

    function filterTable(table) {
        var selectedEmployees = [];
        $('#employeeList .form-check-input:checked').not('#selectAll').each(function () {
            selectedEmployees.push($(this).attr('id'));
        });

        if (selectedEmployees.length > 0) {
            table.columns(1).search(selectedEmployees.join('|'), true, false).draw();
        } else {
            table.columns(1).search('').draw();
        }
    }

    $(document).ready(function () {
        // Remove the inline onclick from the button
        $('#exportLeaveHistory').on('click', function () {
            exportLeaveHistory();
        });
    });

    function exportLeaveHistory() {
        // Collect selected checkbox values (leaveno)
        var selectedLeaveNos = [];
        $('input[name="leaveCheckbox"]:checked').each(function () {
            selectedLeaveNos.push($(this).val());
        });

        // Check if any rows are selected
        if (selectedLeaveNos.length === 0) {
            alert("Please select at least one leave record to export.");
            return;
        }

        // Send the selected leave numbers to the server via POST request
        $.ajax({
            url: '/AdminLeave/ExportLeaveHistory',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ selectedLeaveNos: selectedLeaveNos }),
            xhrFields: {
                responseType: 'blob' // Handle the response as a blob
            },
            success: function (blob) {
                var link = document.createElement('a');
                link.href = window.URL.createObjectURL(blob);
                link.download = 'LeaveHistory_Selected.xlsx';
                link.click();
            },
            error: function (xhr, status, error) {
                alert("Error exporting leave history: " + error);
            }
        });
    }
});