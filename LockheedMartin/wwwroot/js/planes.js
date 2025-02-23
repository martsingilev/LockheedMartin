$(document).ready(function () {
    // Initialize DataTable and store the instance in a variable
    var table = $('#planesTable').DataTable({
        // Optional: Customize DataTables behavior
        paging: true,       // Enable pagination
        searching: true,    // Enable search bar
        ordering: true,     // Enable column sorting
        info: true,         // Show table info (e.g., "Showing 1 to 10 of 50 entries")
        pageLength: 10,
        lengthMenu: [10, 20, 50], // Entries per page options
        language: {
            search: "Search:", // Customize search placeholder
            lengthMenu: "Show _MENU_ entries"
        },
        columnDefs: [
            { targets: 0, visible: true, searchable: true }, // Name column (visible and searchable)
            { targets: 1, visible: true, searchable: true }, // Specification column
            { targets: 2, visible: true, searchable: true }, // Availability column
            { targets: 3, visible: true, searchable: true }, // Plane Type column
            { targets: 4, visible: true, searchable: false, orderable: false }, // Image column (not searchable)
            { targets: 5, visible: true, searchable: false, orderable: false } // Actions column (not searchable or sortable)
        ]
    });

    // Toggle Sidebar
    $('#filterToggle').on('click', function () {
        $('#filterSidebar').toggleClass('open');
        $('#overlay').toggle();
    });

    // Close Sidebar when clicking outside
    $('#overlay').on('click', function () {
        $('#filterSidebar').removeClass('open');
        $('#overlay').hide();
    });

    // Apply Filters
    $('#applyFilters').on('click', function () {
        let filters = {};

        // Collect selected plane types
        filters.planeType = [];
        $('input[name="planeType"]:checked').each(function () {
            filters.planeType.push($(this).val());
        });

        // Collect selected availability
        filters.isAvailable = [];
        $('input[name="isAvailable"]:checked').each(function () {
            filters.isAvailable.push($(this).val());
        });

        // Apply filters to the table
        table.columns(3).search(filters.planeType.join('|'), true, false).draw(); // Plane Type column
        table.columns(2).search(filters.isAvailable.join('|'), true, false).draw(); // Availability column
    });

    // Clear Filters
    $('#clearFilters').on('click', function () {
        $('input[type="checkbox"]').prop('checked', false); // Uncheck all checkboxes
        table.search('').columns().search('').draw(); // Reset DataTables filters
    });
});