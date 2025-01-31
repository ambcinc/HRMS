$(document).ready(function () {

    function loadTimesheetRemainderTable() {
        $('#admintimesheetsendremainderTable').hide();
        // Ensure DataTable initialization after modal is shown
        setTimeout(function () {
            $('#admintimesheetsendremainderTable').show();
            var table = $('#admintimesheetsendremainderTable').DataTable({
                "paging": false,
                "scrollCollapse": true,
                "scrollY": '40vh',
                "searching": false,
                "ordering": false,
                "info": true,
                "autoWidth": false,
                "lengthMenu": [[7, 14, 21, -1], [7, 14, 21, "All"]],
                "destroy": true // Ensures no duplicate initialization
            });

            table.columns.adjust().draw();
        }, 1000); // Delay to ensure the modal is fully rendered
    }


    $(document).on('keyup', '#employeeSearch', function () {
        var value = $(this).val().toLowerCase();
        $('#employeeList .form-check').filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
        });
    });

    $(document).on('change', '#selectAll', function () {
        var checked = $(this).is(':checked');
        $('#employeeList .form-check-input').not('#selectAll').prop('checked', checked);
        updateSelectedEmployees();
    });

    //function SelectedEmployeeIDs() {
    //    let selectedEmployeeids = [];
    //    $('#employeeList .form-check-input:checked').not('#selectAll').each(function () {
    //        let employeeName = $(this).siblings('label').find('div').text();
    //        selectedEmployeeids.push(employeeName);
    //    });
    //    return selectedEmployeeids;
    //}

    function SelectedEmployeeIDs() {
        let selectedEmployeeIDs = [];
        // Iterate through all checked checkboxes inside dynamic-empnames, excluding "Select All"
        $('#employeeList .dynamic-empnames .form-check-input:checked').not('#selectAll').each(function () {
            // Extract the EmployeeID from the value of the checkbox
            let employeeID = $(this).val();
            selectedEmployeeIDs.push(employeeID);
        });
        return selectedEmployeeIDs;
    }

    function updateSelectedEmployees() {
        let selectedEmployees = [];
        $('#employeeList .form-check-input:checked').not('#selectAll').each(function () {
            let employeeName = $(this).siblings('label').find('span').text();
            selectedEmployees.push(employeeName);
        });

        let buttonText = 'Select Employees';
        if (selectedEmployees.length > 0) {
            if (selectedEmployees.length === 1) {
                buttonText = selectedEmployees[0];
            } else {
                buttonText = selectedEmployees.length + ' employees selected';
            }
        }
        $('#adminTimesheetDropdown').html(buttonText + ' <i class="fas fa-chevron-down ml-1"></i>');
    }

    $(document).on('change', '#employeeList .form-check-input', function () {
        updateSelectedEmployees();
    });

    function filterTable(table) {
        var selectedEmployees = [];
        $('#employeeList .form-check-input:checked').not('#selectAll').each(function () {
            selectedEmployees.push($(this).attr('id'));
        });
    }

    let currentTimeSheetIndex = 0;
    let timesheetselectedEmployeeIds = [];

    function GetFirstEmployeeTimesheet() {
        timesheetselectedEmployeeIds = [];
        timesheetselectedEmployeeIds = SelectedEmployeeIDs();
        currentTimeSheetIndex = 0;
        if (timesheetselectedEmployeeIds.length > 0) {
            let firstEmployeeId = timesheetselectedEmployeeIds[currentTimeSheetIndex];
            loadEmployeeTimesheet(firstEmployeeId);
        }
    }

    $(document).on('click', '.timesheet-View', function () {
        let isValid = validateEmployeeDropdown();
        if (isValid) {
            GetFirstEmployeeTimesheet();
        }
    });

    function validateEmployeeDropdown() {
        // Use the existing SelectedEmployeeIDs function to get the selected employee IDs
        let selectedEmployees = SelectedEmployeeIDs();
        let dropdownElement = $('#adminTimesheetDropdown');

        if (selectedEmployees.length === 0) {
            // Add red border if no employee is selected
            dropdownElement.removeClass('green-border').addClass('red-border');
            /* alert("Please select at least one employee.");*/
            return false;
        } else {
            // Add green border if employees are selected
            dropdownElement.removeClass('red-border').addClass('green-border');
            return true;
        }
    }

    $(document).on('change', '#employeeList .form-check-input', function () {
        let selectedEmployees = SelectedEmployeeIDs();
        let dropdownElement = $('#adminTimesheetDropdown');

        if (selectedEmployees.length === 0) {
            dropdownElement.removeClass('green-border').addClass('red-border');
        } else {
            dropdownElement.removeClass('red-border').addClass('green-border');
        }
    });

    function loadEmployeeTimesheet(employeeId) {
        let client = $('#admintimesheetCompany').val();
        let startDate = $('.admin-timesheet-block1').data("weekstartdate");
        let endDate = $('.admin-timesheet-block1').data("weekenddate");
        let isweek = $('#admin-timesheet-report').val() == "WeeklyReport" ? true : false;
        $.ajax({
            url: '/timesheet/getemployeetimesheet',
            type: 'GET',
            data: { client: client, employeeId: employeeId, startdate: startDate, endDate: endDate, isweek: isweek },
            beforeSend: function () {
                $('.show-progress').show();
            },
            success: function (response) {
                $('.admin-timesheet-graph-block').html(response.graphBlockHtml);
                $('.admin-timesheet-table-block').html(response.tableBlockHtml);
                $('.show-progress').hide();
            },
            error: function () {
                $('.show-progress').hide();
            }
        });
    }

    $(document).on('click', '.admin-timesheet-graph-leftarrow', function () {
        if (currentTimeSheetIndex > 0) {
            currentTimeSheetIndex--;
            loadEmployeeTimesheet(timesheetselectedEmployeeIds[currentTimeSheetIndex]);
        }
    });

    $(document).on('click', '.admin-timesheet-graph-rightarrow', function () {
        if (currentTimeSheetIndex < timesheetselectedEmployeeIds.length - 1) {
            currentTimeSheetIndex++;
            loadEmployeeTimesheet(timesheetselectedEmployeeIds[currentTimeSheetIndex]);
        }
    });

    function formatDateToLong(date) {
        var day = date.getDate();
        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        var month = monthNames[date.getMonth()];
        var year = date.getFullYear();
        return (day < 10 ? '0' + day : day) + ' ' + month + ' ' + year;
    }

    function getWeekNumber(date) {
        var startDate = new Date(date.getFullYear(), 0, 1);
        var diff = date - startDate;
        var oneDay = 1000 * 60 * 60 * 24;
        var dayOfYear = Math.floor(diff / oneDay);
        return Math.ceil((dayOfYear + 1) / 7);
    }

    function getStartEndDateOfWeek(date) {
        var start = new Date(date);
        var end = new Date(date);
        var day = start.getDay();
        var diff = start.getDate() - day + (day == 0 ? -6 : 1);
        start.setDate(diff);
        end.setDate(start.getDate() + 6);
        return {
            startDate: start,
            endDate: end
        };
    }

    function updateYearDropdown(year) {
        const yearDropdown = $("#admin-year-dropdown");
        if (!yearDropdown.find(`option[value="${year}"]`).length) {
            populateYearDropdown();
        }
        yearDropdown.val(year);
    }


    function updateViewWeek(date, isWeekly) {
        var startDate, endDate, weekNumber;
        if (isWeekly) {
            var weekData = getStartEndDateOfWeek(date);
            startDate = weekData.startDate;
            endDate = weekData.endDate;
            weekNumber = getWeekNumber(startDate);
            $('#admin-view-week-number').text('Week ' + weekNumber);
            $('.admin-timesheet-block1').attr("data-weeknumber", weekNumber);
        } else {

            startDate = new Date(date.getFullYear(), date.getMonth(), 1);
            endDate = new Date(date.getFullYear(), date.getMonth() + 1, 0);
            $('#admin-view-week-number').text(startDate.toLocaleString("en-US", { month: "long" }) + ' ' + startDate.getFullYear());
        }

        var formattedStartDate = formatDateToLong(startDate);
        var formattedEndDate = formatDateToLong(endDate);
        $('#admin-view-week-start').text(formattedStartDate);
        $('#admin-view-week-end').text(formattedEndDate);

        $('.admin-timesheet-block1').attr("data-weekstartdate", formattedStartDate);
        $('.admin-timesheet-block1').attr("data-weekenddate", formattedEndDate);

        if (!isWeekly) {
            updateYearDropdown(startDate.getFullYear());
        }

        GetFirstEmployeeTimesheet();
    }

    $(document).on('click', '#admin-view-prev-week', function (event) {
        event.preventDefault();
        var isWeekly = $("#admin-timesheet-report").val() === "WeeklyReport";
        var startDate = new Date($('#admin-view-week-start').text().split(' ').reverse().join(' '));
        if (isWeekly) {
            startDate.setDate(startDate.getDate() - 7);
        } else {
            startDate.setMonth(startDate.getMonth() - 1);
            startDate.setDate(1);
        }
        updateViewWeek(startDate, isWeekly);
    });


    $(document).on('click', '#admin-view-next-week', function (event) {
        event.preventDefault();
        var isWeekly = $("#admin-timesheet-report").val() === "WeeklyReport";
        var startDate = new Date($('#admin-view-week-start').text().split(' ').reverse().join(' '));
        if (isWeekly) {
            startDate.setDate(startDate.getDate() + 7);
        } else {
            startDate.setMonth(startDate.getMonth() + 1);
            startDate.setDate(1);
        }
        updateViewWeek(startDate, isWeekly);
    });

    function populateYearDropdown() {
        const currentYear = new Date().getFullYear();
        const yearDropdown = $("#admin-year-dropdown");

        yearDropdown.empty();
        yearDropdown.append(`<option value="${currentYear - 2}">${currentYear - 2}</option>`);
        yearDropdown.append(`<option value="${currentYear - 1}">${currentYear - 1}</option>`);
        yearDropdown.append(`<option value="${currentYear}" selected>${currentYear}</option>`);
        yearDropdown.append(`<option value="${currentYear + 1}">${currentYear + 1}</option>`);
    }

    function setMonthStartAndEndDates(year) {
        const startDate = new Date(year, new Date().getMonth(), 1);
        const endDate = new Date(year, new Date().getMonth() + 1, 0);
        $("#admin-view-week-start").text(formatDateToLong(startDate));
        $("#admin-view-week-end").text(formatDateToLong(endDate));
        $(".admin-timesheet-block1").attr("data-weekstartdate", formatDateToLong(startDate));
        $(".admin-timesheet-block1").attr("data-weekenddate", formatDateToLong(endDate));
    }

    $("#admin-timesheet-report").on("change", function () {
        const selectedReportType = $(this).val();

        if (selectedReportType === "MonthlyReport") {
            $('.btn-admin-timesheet-sendremainder').attr("disabled", true);
            $("#admin-view-week-number").hide();
            $("#admin-year-dropdown").show();
            const currentYear = new Date().getFullYear();
            populateYearDropdown();
            setMonthStartAndEndDates(currentYear);
            updateViewWeek(new Date(), false);
        } else {
            $("#admin-view-week-number").show();
            $("#admin-year-dropdown").hide();
            updateViewWeek(new Date(), true);
            $('.btn-admin-timesheet-sendremainder').attr("disabled", false);
        }
    });

    $("#admin-year-dropdown").on("change", function () {
        const selectedYear = $(this).val();
        setMonthStartAndEndDates(selectedYear);
    });

    $(document).on('click', '.admin-timesheet-header-block-right img', function () {
        let isValid = validateEmployeeDropdown();
        if (!isValid) {
            return;
        }
        const client = $("#admintimesheetCompany").val();
        const weekStartDate = $(".admin-timesheet-block1").attr("data-weekstartdate");
        const weekEndDate = $(".admin-timesheet-block1").attr("data-weekenddate");
        const selectedEmployees = SelectedEmployeeIDs();
        var isWeekReport = $('#admin-timesheet-report').val() == "WeeklyReport" ? true : false;

        $.ajax({
            url: '/timesheet/exportselectedemployeestozip',
            type: 'POST',
            data: {
                selectedEmployeeIDs: selectedEmployees,
                weekstart: weekStartDate,
                weekend: weekEndDate,
                client: client,
                weeklyreport: isWeekReport
            },
            xhrFields: {
                responseType: 'blob'
            },
            beforeSend: function () {
                $('.show-progress').show();
            },
            success: function (response, status, xhr) {

                const disposition = xhr.getResponseHeader('Content-Disposition');
                let filename = 'ExportedTimesheets.zip';
                if (disposition && disposition.indexOf('attachment') !== -1) {
                    const filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                    const matches = filenameRegex.exec(disposition);
                    if (matches != null && matches[1]) {
                        filename = matches[1].replace(/['"]/g, '');
                    }
                }
                const blob = new Blob([response], { type: 'application/zip' });
                const link = document.createElement('a');
                link.href = URL.createObjectURL(blob);
                link.download = filename;
                link.click();
                $('.show-progress').hide();
            },
            error: function (xhr, status, error) {
                $('.show-progress').hide();
                alert('Error exporting timesheet: ' + error);
            }
        });
    });

    $(document).on('click', '.btn-admin-timesheet-sendremainder', function () {
        var weekNumber = $('.admin-timesheet-block1').data("weeknumber");
        const clientField = $("#admintimesheetCompany");
        const client = clientField.val();

        // Check if client value is empty
        if (!client) {
            // Add a red border to indicate error
            clientField.css("border", "1px solid red");
            clientField.focus();
            $('#adminTimesheetSendRemainderModal').modal("hide");
            return; // Exit the function to prevent the AJAX call
        } else {
            clientField.css("border", "");

            $.ajax({
                url: '/timesheet/timesheetremainders',
                type: 'GET',
                data: { client: client, weekNumber: weekNumber },
                beforeSend: function () {
                    $('.show-progress').show();
                },
                success: function (response) {
                    $('.admin-timesheetsendremainder-body').html(response);
                    loadTimesheetRemainderTable();
                    $('#adminTimesheetSendRemainderModal').modal("show");
                    $('.show-progress').hide();
                },
                error: function () {
                    $('.show-progress').hide();
                }
            });
        }
    });

    $('#adminTimesheetSendRemainderSubmitButton').click(function () {
        var selectedEmployees = [];

        $('#timehseerreaminderemp:checked').each(function () {
            var $row = $(this).closest('tr');

            var employeeId = $row.find('.timesheet-empid').text().trim();
            var employeeName = $row.find('.timesheet-empname').text().trim();
            var empEmail = $(this).data('empemail');
            var weekstartdate = $('.admin-timesheet-block1').data("weekstartdate");
            var weekenddate = $('.admin-timesheet-block1').data("weekenddate");

            selectedEmployees.push({
                EmployeeID: employeeId,
                EmployeeName: employeeName,
                EmployeeEmail: empEmail,
                WeekStartDate: weekstartdate,
                WeekEndDate: weekenddate
            });
        });

        // Check if any employees are selected
        if (selectedEmployees.length > 0) {
            // Hide the button and show the spinner             
            $('.custom-spinner-overlay').show();

            $.ajax({
                url: '/timesheet/sendreminderemail',
                type: 'POST',
                data: { selectedEmployees: selectedEmployees }, // Send the selected employees as data
                success: function (response) {
                    // Hide spinner and show button again
                    $('.custom-spinner-overlay').hide();

                    var statusMessage = $('#reminderStatusMessage');
                    if (response.success) {
                        statusMessage.removeClass('alert-danger').addClass('alert-success')
                            .text('Reminder sent successfully to the selected employees!').show();
                    } else {
                        statusMessage.removeClass('alert-success').addClass('alert-danger')
                            .text('Failed to send reminder. Please try again.').show();
                    }
                },
                error: function (xhr, status, error) {
                    // Hide spinner and show button again
                    $('.custom-spinner-overlay').hide();

                    var statusMessage = $('#reminderStatusMessage');
                    statusMessage.removeClass('alert-success').addClass('alert-danger')
                        .text('An error occurred while sending the reminder.').show();
                }
            });
        }
    });


    $(document).on('change', '#admintimesheetCompany', function () {
        var selectedClientName = $('#admintimesheetCompany').val();
        $('#adminTimesheetDropdown').text('Select Employees ').append('<i class="fas fa-chevron-down ml-1"></i>');
        $('#employeeList #selectAll').prop('checked', false);

        $.ajax({
            url: '/employeedashboard/getemployeesbyclient',
            type: 'GET',
            data: { clientname: selectedClientName },
            beforeSend: function () {
                $('.show-progress').show();
            },
            success: function (response) {
                // Clear the contents of dynamic-empnames
                $('.dynamic-empnames').empty();

                // Append new employee checkboxes inside dynamic-empnames
                response.forEach(function (employee) {
                    $('.dynamic-empnames').append(`
                    <div class="form-check">
                        <input class="form-check-input" type="checkbox" value="${employee.EmployeeID}" id="employee_${employee.EmployeeID}">
                        <label class="adminleavehistory-form-check-label" for="employee_${employee.EmployeeID}">
                            <span>${employee.EmployeeName} - ${employee.EmployeeID}</span>
                        </label>
                    </div>
                `);
                });

                $('.show-progress').hide();
            },
            error: function () {
                $('.show-progress').hide();
            }
        });
    });
});