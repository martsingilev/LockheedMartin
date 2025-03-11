function changeMainImage(imagePath) {
    const mainImage = document.getElementById('mainImage');
    if (mainImage) {
        mainImage.src = imagePath;
    }
}