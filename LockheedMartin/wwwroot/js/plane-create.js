document.addEventListener('DOMContentLoaded', function () {
    const imageInput = document.getElementById('ImageFiles');
    const imageRequiredMessage = document.getElementById('imageRequiredMessage');
    const form = document.querySelector('form.plane-form');

    if (!imageInput || !form) {
        console.error('Required elements not found.');
        return;
    }

    // Create validation message element if it doesn't exist
    let validationMessage = document.querySelector('[data-valmsg-for="ImageFiles"]');
    if (!validationMessage) {
        validationMessage = document.createElement('span');
        validationMessage.setAttribute('data-valmsg-for', 'ImageFiles');
        validationMessage.classList.add('text-danger');
        imageInput.parentElement.nextElementSibling.after(validationMessage);
    }

    // Function to validate files
    const validateFiles = (files) => {
        let isValid = true;
        let errorMessage = '';

        if (!files || files.length === 0) {
            isValid = false;
            errorMessage = "Моля, добавете поне една снимка на самолета.";
        } else {
            for (const file of files) {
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

        validationMessage.textContent = errorMessage;
        return isValid;
    };

    // Function to preview images
    const previewImages = (files) => {
        const previewContainer = document.getElementById('imagePreviewContainer') || (() => {
            const container = document.createElement('div');
            container.id = 'imagePreviewContainer';
            container.className = 'mt-3';
            imageInput.parentElement.after(container);
            return container;
        })();

        previewContainer.innerHTML = ''; // Clear existing previews

        for (const file of files) {
            if (file.type.match('image.*')) {
                const reader = new FileReader();
                reader.onload = (e) => {
                    const previewItem = document.createElement('div');
                    previewItem.className = 'image-preview-item';
                    previewItem.innerHTML = `
                        <img src="${e.target.result}" alt="Preview" class="img-thumbnail">
                        <div class="image-info small text-muted mt-1">
                            ${file.name} (${Math.round(file.size / 1024)} KB)
                        </div>
                    `;
                    previewContainer.appendChild(previewItem);
                };
                reader.readAsDataURL(file);
            }
        }
    };

    // Event listener for file input changes
    imageInput.addEventListener('change', () => {
        const files = imageInput.files;

        // Show/hide required message
        imageRequiredMessage.style.display = files.length === 0 ? 'block' : 'none';

        // Validate files and show previews
        if (validateFiles(files)) {
            previewImages(files);
        }
    });

    // Form submit event listener
    form.addEventListener('submit', (event) => {
        const isValid = validateFiles(imageInput.files);

        if (!isValid) {
            event.preventDefault(); // Prevent form submission
            imageRequiredMessage.style.display = 'block';
            validationMessage.scrollIntoView({ behavior: 'smooth', block: 'center' });
        } else {
            imageRequiredMessage.style.display = 'none';
        }
    });
});