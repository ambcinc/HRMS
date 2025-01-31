
$('input[name="schedulemaintenance-location"]').on('change', function () {
    var selectedLocation = $(this).val(); // Get the value of the selected radio button

    // Show all options first
    $('#multiSelectDropdown option').show();

    // Hide options that do not match the selected location
    $('#multiSelectDropdown option').filter(function () {
        return $(this).data('emplocation') !== selectedLocation; // Use data-emplocation attribute for filtering
    }).hide();
});





$(function () {
    $('#datetimepicker1').datetimepicker({
        format: 'HH:mm'
    });
    $('#datetimepicker2').datetimepicker({
        format: 'HH:mm'
    });
});

function toggleMaintenanceActionOptions(iconElement) {
    const optionsMenu = $(iconElement).next('.maintenance-options');
    $('.maintenance-options').not(optionsMenu).hide();
    optionsMenu.toggle();
}
$(document).ready(function () {
    // Initialize the multiselect dropdown
    $('#multiSelectDropdown').multiselect({
        includeSelectAllOption: true,
        enableFiltering: true,
        buttonWidth: '100%',
        nonSelectedText: 'Select Employees',
        enableCaseInsensitiveFiltering: true,
        maxHeight: 200,
        numberDisplayed: 0,
        buttonText: function (options, select) {
            if (options.length === 0) {
                return 'Select Employees';
            } else {
                return 'Employees Selected';
            }
        },
        onChange: function (option, checked) {
            updateSelectedNames();  // Update names when an option is changed
        },
        onSelectAll: function () {
            updateSelectedNames();  // Update names when "Select All" is used
        },
        onDeselectAll: function () {
            updateSelectedNames();  // Update names when "Deselect All" is used
        }
    });

    // Function to fetch employees based on the selected location
    function fetchEmployees(location) {
        $.ajax({
            url: '/Maintanance/GetEmpBasedOnLocation',  // Replace with your actual action URL
            type: 'GET',
            data: { Location: location },
            success: function (response) {
                // Clear the existing options in the multiselect
                $('#multiSelectDropdown').empty();

                // Populate the multiselect dropdown with employees
                $.each(response, function (index, employee) {
                    $('#multiSelectDropdown').append(
                        $('<option>', {
                            value: employee.EmployeeID, // Replace with your actual Employee ID field
                            text: employee.EmployeeName // Replace with your actual Employee Name field
                        })
                    );
                });

                // Rebuild the multiselect to reflect new data
                $('#multiSelectDropdown').multiselect('rebuild');
            },
            error: function (error) {
                console.log('Error fetching employees:', error);
            }
        });
    }

    // Trigger the fetchEmployees function on radio button change
    $('input[name="schedulemaintenance-location"]').on('change', function () {
        var selectedLocation = $(this).val();  // Get the selected location value
        fetchEmployees(selectedLocation);      // Fetch and update employees based on location
    });

    // Initial fetch on page load for the default checked radio button
    var initialLocation = $('input[name="schedulemaintenance-location"]:checked').val();
    fetchEmployees(initialLocation);
});

// Function to update the selected names below the input field
function updateSelectedNames() {
    var selectedOptions = $('#multiSelectDropdown option:selected');  // Get all selected options
    var selectedText = [];

    selectedOptions.each(function () {
        selectedText.push($(this).text());  // Extract text of each selected option
    });

    // Display the selected names below the input field
    if (selectedText.length > 0) {
        $('#selectedNames').html('Selected Employees: ' + selectedText.join(', '));
    } else {
        $('#selectedNames').html('No employees selected');
    }
}

jQuery(function ($) {
    $.fn.select2.amd.require([
        'select2/selection/single',
        'select2/selection/placeholder',
        'select2/selection/allowClear',
        'select2/dropdown',
        'select2/dropdown/search',
        'select2/dropdown/attachBody',
        'select2/utils'
    ], function (SingleSelection, Placeholder, AllowClear, Dropdown, DropdownSearch, AttachBody, Utils) {

        var SelectionAdapter = Utils.Decorate(
            SingleSelection,
            Placeholder
        );

        SelectionAdapter = Utils.Decorate(
            SelectionAdapter,
            AllowClear
        );

        var DropdownAdapter = Utils.Decorate(
            Utils.Decorate(
                Dropdown,
                DropdownSearch
            ),
            AttachBody
        );

        var base_element = $('.select2-multiple2')
        $(base_element).select2({
            placeholder: 'Select multiple items',
            selectionAdapter: SelectionAdapter,
            dropdownAdapter: DropdownAdapter,
            allowClear: true,
            templateResult: function (data) {

                if (!data.id) { return data.text; }

                var $res = $('<div></div>');

                $res.text(data.text);
                $res.addClass('wrap');

                return $res;
            },
            templateSelection: function (data) {
                if (!data.id) { return data.text; }
                var selected = ($(base_element).val() || []).length;
                var total = $('option', $(base_element)).length;
                return "Selected " + selected + " of " + total;
            }
        })

    });

});
