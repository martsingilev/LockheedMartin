// Preview uploaded images
document.addEventListener('DOMContentLoaded', function () {
    const imageInput = document.getElementById('ImageFiles');

    if (imageInput) {
        imageInput.addEventListener('change', function () {
            // Check if there's a preview container, if not create one
            let previewContainer = document.getElementById('imagePreviewContainer');
            if (!previewContainer) {
                previewContainer = document.createElement('div');
                previewContainer.id = 'imagePreviewContainer';
                previewContainer.className = 'mt-3';
                this.parentElement.after(previewContainer);
            } else {
                // Clear existing previews
                previewContainer.innerHTML = '';
            }

            // Create previews for each file
            const files = this.files;
            if (files && files.length > 0) {
                for (let i = 0; i < files.length; i++) {
                    const file = files[i];
                    if (file.type.match('image.*')) {
                        const reader = new FileReader();
                        reader.onload = function (e) {
                            const previewItem = document.createElement('div');
                            previewItem.className = 'image-preview-item';
                            previewItem.innerHTML = `
                                        <img src="${e.target.result}" alt="Preview" class="img-thumbnail">
                                        <div class="image-info small text-muted mt-1">
                                            ${file.name} (${Math.round(file.size / 1024)} KB)
                                        </div>
                                    `;
                            previewContainer.appendChild(previewItem);
                        }
                        reader.readAsDataURL(file);
                    }
                }
            }
        });
    }
});

// File validation script
document.addEventListener('DOMContentLoaded', function () {
    // Get the file input element
    const imageInput = document.getElementById('ImageFiles');

    // Get the form element
    const form = document.querySelector('form.plane-form');

    // Create a validation message element if it doesn't exist
    let validationMessage = document.querySelector('[data-valmsg-for="ImageFiles"]');
    if (!validationMessage) {
        validationMessage = document.createElement('span');
        validationMessage.setAttribute('data-valmsg-for', 'ImageFiles');
        validationMessage.classList.add('text-danger');

        // Insert after the small help text that follows the input
        const helpText = imageInput.parentElement.nextElementSibling;
        helpText.parentNode.insertBefore(validationMessage, helpText.nextSibling);
    }

    // Add form submit event listener
    if (form) {
        form.addEventListener('submit', function (event) {
            // Default to valid
            let isValid = true;
            let errorMessage = "";

            // Check if files are selected
            if (imageInput && imageInput.files && imageInput.files.length > 0) {
                for (const file of imageInput.files) {
                    console.log(`Validating file: ${file.name}, Size: ${file.size} bytes, Type: ${file.type}`);

                    // Check file size (max 15 KB)
                    if (file.size > 15 * 1024) {
                        isValid = false;
                        errorMessage = `Файлът "${file.name}" е твърде голям (${Math.round(file.size / 1024)} KB). Максималният размер е 15 KB.`;
                        console.log(`File too large: ${file.size} bytes`);
                        break;
                    }

                    // Check file format (only JPG or JPEG)
                    const allowedExtensions = ['image/jpeg', 'image/jpg'];
                    if (!allowedExtensions.includes(file.type)) {
                        isValid = false;
                        errorMessage = `Файлът "${file.name}" е в неподдържан формат (${file.type}). Разрешени са само JPG/JPEG формати.`;
                        console.log(`Invalid file type: ${file.type}`);
                        break;
                    }
                }
            }

            if (!isValid) {
                // Display the error message
                validationMessage.textContent = errorMessage || "Файлът трябва да бъде под 15 KB и в JPG или JPEG формат.";

                // Prevent form submission
                event.preventDefault();

                // Scroll to the error message
                validationMessage.scrollIntoView({ behavior: 'smooth', block: 'center' });

                return false;
            } else {
                // Clear the error message if validation passes
                validationMessage.textContent = "";
                return true;
            }
        });
    } else {
        console.error('Form with class "plane-form" not found');
    }

    // Add change event listener to show validation messages immediately when files are selected
    if (imageInput) {
        imageInput.addEventListener('change', function () {
            let isValid = true;
            let errorMessage = "";

            if (this.files && this.files.length > 0) {
                for (const file of this.files) {
                    // Check file size (max 15 KB)
                    if (file.size > 15 * 1024) {
                        isValid = false;
                        errorMessage = `Файлът "${file.name}" е твърде голям (${Math.round(file.size / 1024)} KB). Максималният размер е 15 KB.`;
                        break;
                    }

                    // Check file format (only JPG or JPEG)
                    const allowedExtensions = ['image/jpeg', 'image/jpg'];
                    if (!allowedExtensions.includes(file.type)) {
                        isValid = false;
                        errorMessage = `Файлът "${file.name}" е в неподдържан формат (${file.type}). Разрешени са само JPG/JPEG формати.`;
                        break;
                    }
                }
            }

            if (!isValid) {
                validationMessage.textContent = errorMessage;
            } else {
                validationMessage.textContent = "";
            }
        });
    } else {
        console.error('Input with id "ImageFiles" not found');
    }
});