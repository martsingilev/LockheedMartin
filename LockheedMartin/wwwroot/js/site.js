const forms = document.querySelectorAll('form');
forms.forEach(form => {
    form.addEventListener('submit', function (event) {
        const fileInput = form.querySelector('input[type="file"]');
        const file = fileInput?.files[0];

        if (file) {
            const allowedExtensions = ['.jpg', '.jpeg'];
            const maxSizeInBytes = 15 * 1024; // 15KB

            const fileExtension = file.name.split('.').pop().toLowerCase();
            if (!allowedExtensions.includes('.' + fileExtension)) {
                alert('Only .jpg or .jpeg files are allowed.');
                console.log("penis");
                event.preventDefault();
                return;
            }

            if (file.size > maxSizeInBytes) {
                alert(`File size must not exceed ${maxSizeInBytes / 1024} KB.`);
                event.preventDefault();
                return;
            }
        }
    });
});
