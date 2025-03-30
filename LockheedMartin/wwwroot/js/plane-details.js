// Function to change the main image
function changeMainImage(imagePath) {
    const mainImage = document.getElementById('mainImage');

    // Remove the fade-in class
    mainImage.classList.remove('fade-in');

    // Force a reflow to restart the animation
    void mainImage.offsetWidth;

    // Set the new image source
    mainImage.src = imagePath;

    // Add the fade-in class to trigger the animation
    mainImage.classList.add('fade-in');

    // Update active thumbnail
    const thumbnails = document.querySelectorAll('.thumbnail-container');
    thumbnails.forEach(thumbnail => {
        const thumbnailImg = thumbnail.querySelector('img');
        if (thumbnailImg.src === imagePath) {
            thumbnail.classList.add('active');
        } else {
            thumbnail.classList.remove('active');
        }
    });
}

// Set the first thumbnail as active on page load
document.addEventListener('DOMContentLoaded', function () {
    const firstThumbnail = document.querySelector('.thumbnail-container');
    if (firstThumbnail) {
        firstThumbnail.classList.add('active');
    }
});