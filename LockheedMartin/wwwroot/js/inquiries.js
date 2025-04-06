$(document).ready(function () {
    // Initialize DataTable with proper configuration
    var dataTable = $('#inquiriesTable').DataTable({
        dom: '<"dt-top-container"<"dt-left"l><"dt-right"f>><"clear">t<"dt-bottom-container"<"dt-left"p><"dt-right"r>>',
        language: {
            search: "Търсене:",
            lengthMenu: "Покажи _MENU_ записа",
            info: "Показани от _START_ до _END_ от общо _TOTAL_ записа",
            infoEmpty: "Показани от 0 до 0 от общо 0 записа",
            infoFiltered: "(филтрирани от общо _MAX_ записа)",
            paginate: {
                first: "Първа",
                previous: "Предишна",
                next: "Следваща",
                last: "Последна"
            }
        },
        lengthMenu: [[20, 50, 100, -1], [20, 50, 100, "Всички"]],
        columnDefs: [
            { targets: [8], orderable: false, searchable: false }
        ],
        responsive: true,
        autoWidth: false,
        order: [[7, 'desc']]
    });

    // Function to toggle sidebar and adjust table
    function toggleSidebar(show) {
        var $sidebar = $('#filterSidebar');
        var $mainContent = $('#mainContent');
        var $filterBtn = $('#filterToggleBtn');

        if (show) {
            // Show sidebar
            $sidebar.removeClass('d-none');
            $mainContent.removeClass('col-12').addClass('col-lg-9 col-xl-10');
            $filterBtn.addClass('active');
        } else {
            // Hide sidebar
            $sidebar.addClass('d-none');
            $mainContent.removeClass('col-lg-9 col-xl-10').addClass('col-12');
            $filterBtn.removeClass('active');
        }

        // Force redraw of DataTable
        $(window).trigger('resize');
        dataTable.columns.adjust().draw(false);
    }

    // Toggle filter sidebar button
    $('#filterToggleBtn').on('click', function () {
        toggleSidebar($('#filterSidebar').hasClass('d-none'));
    });

    // Close sidebar button
    $('#closeSidebar').on('click', function () {
        toggleSidebar(false);
    });

    // Apply filters
    $('#applyFilters').on('click', function () {
        var statusValues = [];
        var countryValues = [];
        var planeNameValues = [];

        // Get selected statuses
        $('input[name="status"]:checked').each(function () {
            statusValues.push($(this).val());
        });

        // Get selected countries
        $('input[name="country"]:checked').each(function () {
            countryValues.push($(this).val());
        });

        // Get selected plane names
        $('input[name="planeName"]:checked').each(function () {
            planeNameValues.push($(this).val());
        });

        // Create regex patterns for filtering
        var statusPattern = statusValues.length ? statusValues.join('|') : '';
        var countryPattern = countryValues.length ? countryValues.join('|') : '';
        var planeNamePattern = planeNameValues.length ? planeNameValues.join('|') : '';

        // Apply filters to DataTable
        dataTable.column(5).search(statusPattern, true, false); // Status column
        dataTable.column(3).search(countryPattern, true, false); // Country column
        dataTable.column(6).search(planeNamePattern, true, false); // Plane name column
        dataTable.draw();

        // Hide sidebar after applying filters
        toggleSidebar(false);

        // Keep filter button active if filters are applied
        if (statusValues.length > 0 || countryValues.length > 0 || planeNameValues.length > 0) {
            $('#filterToggleBtn').addClass('active');
        }
    });

    // Clear filters
    $('#clearFilters').on('click', function () {
        // Uncheck all checkboxes
        $('input[type="checkbox"]').prop('checked', false);

        // Clear DataTable filters
        dataTable.search('').columns().search('').draw();

        // Remove active state from filter button
        $('#filterToggleBtn').removeClass('active');
    });

    // Handle window resize to ensure table adjusts properly
    $(window).on('resize', function () {
        dataTable.columns.adjust();
    });

    // Initial adjustment
    setTimeout(function () {
        dataTable.columns.adjust();
    }, 100);

    // Form validation enhancement
    $(document).ready(function () {
        // Add floating labels effect
        $('.form-control, .form-select').on('focus blur', function (e) {
            $(this).parents('.form-group').toggleClass('focused', (e.type === 'focus' || this.value.length > 0));
        }).trigger('blur');
    });
});