document.addEventListener('DOMContentLoaded', function () {
    // Initialize DataTable
    let table = $('#inquiriesTable').DataTable({
        language: {
            url: '//cdn.datatables.net/plug-ins/1.13.4/i18n/bg.json'
        },
        responsive: true,
        dom: '<"dt-top-container"<"dt-length"l><"dt-search"f>><"dt-table"rt><"dt-bottom-container"<"dt-pagination"p>>',
        lengthMenu: [[20, 50, 100, -1], [20, 50, 100, "Всички"]],
        // Sort by date column (index 7) in descending order by default
        order: [[7, 'desc']],
        // Apply row classes after each draw
        drawCallback: function () {
            // Reapply the row classes after DataTables operations
            $('#inquiriesTable tbody tr').each(function () {
                let $row = $(this);
                if ($row.hasClass('table-danger')) {
                    $row.find('td').addClass('table-danger');
                } else if ($row.hasClass('table-warning')) {
                    $row.find('td').addClass('table-warning');
                } else if ($row.hasClass('table-success')) {
                    $row.find('td').addClass('table-success');
                }
            });
        }
    });

    // Filter sidebar toggle
    $('#filterToggleBtn').on('click', function () {
        $('#filterSidebar').toggleClass('d-none');
        $('#mainContent').toggleClass('col-12 col-lg-9 col-xl-10');
        $(this).toggleClass('active');
    });

    // Close sidebar
    $('#closeSidebar').on('click', function () {
        $('#filterSidebar').addClass('d-none');
        $('#mainContent').removeClass('col-lg-9 col-xl-10').addClass('col-12');
        $('#filterToggleBtn').removeClass('active');
    });

    // Apply filters
    $('#applyFilters').on('click', function () {
        // Get selected statuses
        let selectedStatuses = [];
        $('input[name="status"]:checked').each(function () {
            selectedStatuses.push($(this).val());
        });

        // Get selected countries
        let selectedCountries = [];
        $('input[name="country"]:checked').each(function () {
            selectedCountries.push($(this).val());
        });

        // Get selected plane names
        let selectedPlaneNames = [];
        $('input[name="planeName"]:checked').each(function () {
            selectedPlaneNames.push($(this).val());
        });

        // Clear all filters first
        table.columns().search('').draw();

        // Apply status filter
        if (selectedStatuses.length > 0) {
            table.column(5).search(selectedStatuses.join('|'), true, false).draw();
        }

        // Apply country filter
        if (selectedCountries.length > 0) {
            table.column(3).search(selectedCountries.join('|'), true, false).draw();
        }

        // Apply plane name filter
        if (selectedPlaneNames.length > 0) {
            table.column(6).search(selectedPlaneNames.join('|'), true, false).draw();
        }

        // On mobile, close the sidebar after applying filters
        if (window.innerWidth < 992) {
            $('#closeSidebar').click();
        }
    });

    // Clear filters
    $('#clearFilters').on('click', function () {
        // Uncheck all checkboxes
        $('input[type="checkbox"]').prop('checked', false);

        // Clear all column filters
        table.columns().search('').draw();
    });
});