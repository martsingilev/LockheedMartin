$(document).ready(function () {
    const tiles = $('.catalog-tile'); // All tiles
    const pageSize = 12; // Number of tiles per page
    let currentPage = 1; // Current page
    let filteredTiles = tiles; // Initially, all tiles are visible

    // Function to update the grid
    function updateGrid() {
        const totalTiles = filteredTiles.length;
        const totalPages = Math.ceil(totalTiles / pageSize);

        // Hide all tiles
        tiles.hide();

        // Show only the tiles for the current page
        const start = (currentPage - 1) * pageSize;
        const end = start + pageSize;
        filteredTiles.slice(start, end).show();

        // Update pagination info
        $('#page-info').text(`Страница ${currentPage} от ${totalPages}`);
        $('#prev-page').prop('disabled', currentPage === 1);
        $('#next-page').prop('disabled', currentPage === totalPages);
    }

    // Initial display
    updateGrid();

    // Filter by plane type
    $('#planeTypeFilter').on('change', function () {
        const selectedType = $(this).val().toLowerCase();
        filteredTiles = selectedType
            ? tiles.filter((i, tile) => $(tile).data('plane-type')?.toLowerCase() === selectedType)
            : tiles;

        currentPage = 1; // Reset to the first page
        updateGrid();
    });

    // Search functionality
    $('#searchBox').on('input', function () {
        const query = $(this).val().toLowerCase();
        filteredTiles = query
            ? tiles.filter((i, tile) => $(tile).data('plane-name')?.toLowerCase().includes(query))
            : tiles;

        currentPage = 1; // Reset to the first page
        updateGrid();
    });

    // Pagination controls
    $('#prev-page').on('click', function () {
        if (currentPage > 1) {
            currentPage--;
            updateGrid();
        }
    });

    $('#next-page').on('click', function () {
        const totalTiles = filteredTiles.length;
        const totalPages = Math.ceil(totalTiles / pageSize);

        if (currentPage < totalPages) {
            currentPage++;
            updateGrid();
        }
    });
});