//document.addEventListener('DOMContentLoaded', function () {
//    const imageInput = document.querySelector('input[name="ImageFiles"]');
//    const form = document.querySelector('form');
//    const validationMessage = document.querySelector('span[data-valmsg-for="ImageFiles"]');

//    form.addEventListener('submit', function (event) {
//        let isValid = true;

//        if (imageInput.files.length > 0) {
//            for (const file of imageInput.files) {
//                // Check file size (max 15 KB)
//                if (file.size > 15 * 1024) {
//                    isValid = false;
//                }

//                // Check file format (only JPG or JPEG)
//                const allowedExtensions = ['image/jpeg'];
//                if (!allowedExtensions.includes(file.type)) {
//                    isValid = false;
//                }
//            }
//        }

//        if (!isValid) {
//            // Display the error message
//            validationMessage.textContent = "Файлът трябва да бъде под 15 KB и в JPG или JPEG формат.";
//            validationMessage.classList.add('text-danger'); // Ensure the text is red
//            event.preventDefault(); // Prevent form submission
//        } else {
//            // Clear the error message if validation passes
//            validationMessage.textContent = "";
//        }
//    });
//});
document.addEventListener('DOMContentLoaded', () => {
    // Smooth scrolling for anchor links
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const targetId = this.getAttribute('href').substring(1);
            const targetElement = document.getElementById(targetId);
            if (targetElement) {
                window.scrollTo({
                    top: targetElement.offsetTop - 50,
                    behavior: 'smooth'
                });
            }
        });
    });

    // Parallax effect for hero section
    const heroImage = document.querySelector('.hero-image');
    window.addEventListener('scroll', () => {
        const scrollPosition = window.scrollY;
        heroImage.style.transform = `translateY(${scrollPosition * 0.5}px)`;
    });
});