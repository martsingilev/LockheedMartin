$(document).ready(function () {
    // Create a hidden table for DataTables to work with
    var $hiddenTable = $('<table id="hidden-table" class="d-none"></table>');
    var $hiddenTableHead = $('<thead><tr><th>ID</th><th>Name</th><th>Type</th></tr></thead>');
    var $hiddenTableBody = $('<tbody></tbody>');

    // Add rows to the hidden table based on the catalog items
    $('.catalog-item').each(function () {
        var $item = $(this);
        var id = $item.data('plane-id');
        var name = $item.data('plane-name');
        var type = $item.data('plane-type');

        $hiddenTableBody.append(
            $('<tr></tr>').append(
                $('<td></td>').text(id),
                $('<td></td>').text(name),
                $('<td></td>').text(type)
            )
        );
    });

    // Append the hidden table to the body
    $hiddenTable.append($hiddenTableHead, $hiddenTableBody);
    $('body').append($hiddenTable);

    //Initialize DataTables on the hidden table
    var table = $('#hidden-table').DataTable({
        paging: true,
        searching: true,
        info: true,
        pageLength: 12,
        dom: 'rt<"bottom"ip>',
        language: {
            info: "Showing _START_ to _END_ of _TOTAL_ aircraft",
            infoEmpty: "No aircraft found",
            infoFiltered: "(filtered from _MAX_ total aircraft)",
            paginate: {
                first: "First",
                last: "Last",
                next: "Next",
                previous: "Previous"
            }
        }
    });

    $('#hidden-table_wrapper').remove();

    // Connect search box to DataTables
    $('#search-box').on('keyup', function () {
        table.search(this.value).draw();
    });

    // Connect type filter to DataTables
    $('#type-filter').on('change', function () {
        table.column(2).search(this.value).draw();
    });

    // Connect entries select to DataTables
    $('#entries-select').on('change', function () {
        table.page.len(parseInt($(this).val())).draw();
    });

    // Reset filters button
    $('#reset-filters').on('click', function () {
        $('#search-box').val('');
        $('#type-filter').val('');
        table.search('').columns().search('').draw();
    });

    // Function to update the visible cards based on DataTables state
    function updateVisibleCards() {
        var info = table.page.info();
        var visibleRows = table.rows({ page: 'current' }).indexes();
        var visibleIds = [];

        // Get IDs of visible rows
        visibleRows.each(function (index) {
            var rowData = table.row(index).data();
            visibleIds.push(rowData[0]);
        });

        // Hide all cards
        $('.catalog-item').addClass('d-none');

        // Show only the cards that match visible rows
        visibleIds.forEach(function (id) {
            $('.catalog-item[data-plane-id="' + id + '"]').removeClass('d-none');
        });

        // Update results count
        $('#results-count').text(info.recordsDisplay);

        // Show/hide empty state
        if (info.recordsDisplay === 0) {
            $('#empty-state').removeClass('d-none');
            $('#catalog-grid').addClass('d-none');
        } else {
            $('#empty-state').addClass('d-none');
            $('#catalog-grid').removeClass('d-none');
        }
    }

    // Create custom pagination
    function createCustomPagination() {
        var info = table.page.info();
        var pageCount = info.pages;
        var currentPage = info.page;

        // Clear pagination container
        var $pagination = $('#pagination-container .pagination').empty();

        // Previous button
        $pagination.append(
            $('<li></li>').addClass('page-item' + (currentPage === 0 ? ' disabled' : '')).append(
                $('<a></a>')
                    .addClass('page-link')
                    .attr('href', '#')
                    .text('Previous')
                    .on('click', function (e) {
                        e.preventDefault();
                        if (currentPage > 0) {
                            table.page('previous').draw('page');
                        }
                    })
            )
        );

        // Page numbers
        var startPage = Math.max(0, currentPage - 2);
        var endPage = Math.min(pageCount - 1, currentPage + 2);

        // First page
        if (startPage > 0) {
            $pagination.append(
                $('<li></li>').addClass('page-item').append(
                    $('<a></a>')
                        .addClass('page-link')
                        .attr('href', '#')
                        .text('1')
                        .on('click', function (e) {
                            e.preventDefault();
                            table.page(0).draw('page');
                        })
                )
            );

            // Ellipsis if needed
            if (startPage > 1) {
                $pagination.append(
                    $('<li></li>').addClass('page-item disabled').append(
                        $('<a></a>')
                            .addClass('page-link')
                            .attr('href', '#')
                            .text('...')
                    )
                );
            }
        }

        // Page numbers
        for (var i = startPage; i <= endPage; i++) {
            $pagination.append(
                $('<li></li>').addClass('page-item' + (i === currentPage ? ' active' : '')).append(
                    $('<a></a>')
                        .addClass('page-link')
                        .attr('href', '#')
                        .text(i + 1)
                        .on('click', (function (page) {
                            return function (e) {
                                e.preventDefault();
                                table.page(page).draw('page');
                            };
                        })(i))
                )
            );
        }

        // Ellipsis if needed
        if (endPage < pageCount - 2) {
            $pagination.append(
                $('<li></li>').addClass('page-item disabled').append(
                    $('<a></a>')
                        .addClass('page-link')
                        .attr('href', '#')
                        .text('...')
                )
            );
        }

        // Last page
        if (endPage < pageCount - 1) {
            $pagination.append(
                $('<li></li>').addClass('page-item').append(
                    $('<a></a>')
                        .addClass('page-link')
                        .attr('href', '#')
                        .text(pageCount)
                        .on('click', function (e) {
                            e.preventDefault();
                            table.page(pageCount - 1).draw('page');
                        })
                )
            );
        }

        // Next button
        $pagination.append(
            $('<li></li>').addClass('page-item' + (currentPage === pageCount - 1 ? ' disabled' : '')).append(
                $('<a></a>')
                    .addClass('page-link')
                    .attr('href', '#')
                    .text('Next')
                    .on('click', function (e) {
                        e.preventDefault();
                        if (currentPage < pageCount - 1) {
                            table.page('next').draw('page');
                        }
                    })
            )
        );
    }

    // Update cards and pagination on DataTables events
    table.on('draw', function () {
        updateVisibleCards();
        createCustomPagination();
    });

    // Initial update
    updateVisibleCards();
    createCustomPagination();
});