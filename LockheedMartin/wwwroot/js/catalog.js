document.addEventListener('DOMContentLoaded', function () {
    const catalogGrid = document.getElementById('catalog-grid');
    const emptyState = document.getElementById('empty-state');
    const resultsCount = document.getElementById('results-count');
    const planeTypeFilter = document.getElementById('planeTypeFilter');
    const searchBox = document.getElementById('searchBox');
    const resetFiltersButton = document.getElementById('reset-filters');

    // Store all planes initially
    let allPlanes = Array.from(catalogGrid.querySelectorAll('.catalog-item'));

    // Function to update the display of aircraft
    function updateCatalog(filteredPlanes) {
        // Clear the current catalog
        catalogGrid.innerHTML = '';
        if (filteredPlanes.length === 0) {
            // Show empty state if no results
            emptyState.classList.remove('d-none');
            resultsCount.textContent = '0';
        } else {
            // Hide empty state and show filtered planes
            emptyState.classList.add('d-none');
            filteredPlanes.forEach(plane => catalogGrid.appendChild(plane));
            resultsCount.textContent = filteredPlanes.length;
        }
    }

    // Filter planes based on type and search query
    function filterPlanes() {
        const selectedType = planeTypeFilter.value.toLowerCase();
        const searchTerm = searchBox.value.toLowerCase();

        const filteredPlanes = allPlanes.filter(plane => {
            const planeName = plane.dataset.planeName.toLowerCase();
            const planeType = plane.dataset.planeType.toLowerCase();
            return (
                (selectedType === '' || planeType.includes(selectedType)) &&
                (searchTerm === '' || planeName.includes(searchTerm))
            );
        });

        updateCatalog(filteredPlanes);
    }

    // Event listeners for filtering and searching
    planeTypeFilter.addEventListener('change', filterPlanes);
    searchBox.addEventListener('input', filterPlanes);

    // Reset filters and search
    resetFiltersButton.addEventListener('click', () => {
        planeTypeFilter.value = '';
        searchBox.value = '';
        filterPlanes();
    });

    // Initialize the page with default view
    filterPlanes();
});