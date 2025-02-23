$(document).ready(function () {
    // Initialize DataTable
    var table = $('#inquiriesTable').DataTable({
        paging: true,       // Enable pagination
        searching: true,    // Enable search bar
        ordering: true,     // Enable column sorting
        info: true,         // Show table info
        pageLength: 20,
        lengthMenu: [20, 50, 100], // Entries per page options
        language: {
            search: "Search:", // Customize search placeholder
            lengthMenu: "Show _MENU_ entries"
        },
        columnDefs: [
            { targets: 0, visible: true, searchable: true }, // Subject
            { targets: 1, visible: true, searchable: true }, // Email
            { targets: 2, visible: true, searchable: true }, // Firm Name
            { targets: 3, visible: true, searchable: true }, // Country
            { targets: 4, visible: true, searchable: true }, // City
            { targets: 5, visible: true, searchable: true }, // Status
            { targets: 6, visible: true, searchable: true }, // Plane Name
            { targets: 7, visible: true, searchable: false, orderable: false } // Actions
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

        // Collect selected statuses
        filters.status = [];
        $('input[name="status"]:checked').each(function () {
            filters.status.push($(this).val());
        });

        // Collect selected countries
        filters.country = [];
        $('input[name="country"]:checked').each(function () {
            filters.country.push($(this).val());
        });

        // Collect selected plane names
        filters.planeName = [];
        $('input[name="planeName"]:checked').each(function () {
            filters.planeName.push($(this).val());
        });

        // Apply filters to the table
        table.columns(5).search(filters.status.join('|'), true, false).draw(); // Status column
        table.columns(3).search(filters.country.join('|'), true, false).draw(); // Country column
        table.columns(6).search(filters.planeName.join('|'), true, false).draw(); // Plane Name column
    });

    // Clear Filters
    $('#clearFilters').on('click', function () {
        $('input[type="checkbox"]').prop('checked', false); // Uncheck all checkboxes
        table.search('').columns().search('').draw(); // Reset DataTables filters
    });
});