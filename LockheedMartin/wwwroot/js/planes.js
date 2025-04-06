$(document).ready(function () {

    // Initialize DataTable with proper configuration
    var dataTable = $('#planesTable').DataTable({
        dom: '<"dt-top-container"<"dt-left"l><"dt-right"f>><"clear">t<"dt-bottom-container"<"dt-left"p><"dt-right"r>>',
        language: {
            search: "Търсене:",
            lengthMenu: "Покажи _MENU_ записа", // Placeholder for length menu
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
        lengthMenu: [[10, 20, 50, -1], [10, 20, 50, "Всички"]], // Updated length menu options
        columnDefs: [
            { targets: [4, 5], orderable: false, searchable: false } // Non-searchable columns
        ],
        responsive: true,
        autoWidth: false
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
        var planeTypeValues = [];
        var availabilityValues = [];

        // Get selected plane types
        $('input[name="planeType"]:checked').each(function () {
            planeTypeValues.push($(this).val());
        });

        // Get selected availability options
        $('input[name="isAvailable"]:checked').each(function () {
            availabilityValues.push($(this).val());
        });

        // Create regex patterns for filtering
        var planeTypePattern = planeTypeValues.length ? planeTypeValues.join('|') : '';
        var availabilityPattern = availabilityValues.length ? availabilityValues.join('|') : '';

        // Apply filters to DataTable
        dataTable.column(3).search(planeTypePattern, true, false);
        dataTable.column(2).search(availabilityPattern, true, false);
        dataTable.draw();

        // Hide sidebar after applying filters
        toggleSidebar(false);

        // Keep filter button active if filters are applied
        if (planeTypeValues.length > 0 || availabilityValues.length > 0) {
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
});