document.addEventListener('DOMContentLoaded', function () {
    const imageInput = document.querySelector('input[name="ImageFiles"]');
    const form = document.querySelector('form');
    const validationMessage = document.querySelector('span[data-valmsg-for="ImageFiles"]');

    form.addEventListener('submit', function (event) {
        let isValid = true;

        if (imageInput.files.length > 0) {
            for (const file of imageInput.files) {
                // Check file size (max 15 KB)
                if (file.size > 15 * 1024) {
                    isValid = false;
                }

                // Check file format (only JPG or JPEG)
                const allowedExtensions = ['image/jpeg'];
                if (!allowedExtensions.includes(file.type)) {
                    isValid = false;
                }
            }
        }

        if (!isValid) {
            // Display the error message
            validationMessage.textContent = "Файлът трябва да бъде под 15 KB и в JPG или JPEG формат.";
            validationMessage.classList.add('text-danger'); // Ensure the text is red
            event.preventDefault(); // Prevent form submission
        } else {
            // Clear the error message if validation passes
            validationMessage.textContent = "";
        }
    });
});