using System.ComponentModel.DataAnnotations;

namespace LockheedMartin.Models.ViewModels
{
    public class AllowedImageAttribute : ValidationAttribute
    {
        private readonly string[] _allowedExtensions;
        private readonly int _maxFileSizeInBytes;

        public AllowedImageAttribute(string extensions, int maxFileSizeInKb)
        {
            _allowedExtensions = extensions.Split(',');
            _maxFileSizeInBytes = maxFileSizeInKb * 1024; // Convert KB to bytes
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                // Check file size
                if (file.Length > _maxFileSizeInBytes)
                {
                    return new ValidationResult($"Размерът на снимката не трябва да е по-голям от: {_maxFileSizeInBytes / 1024} KB.");
                }

                // Check file extension
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!_allowedExtensions.Contains(fileExtension))
                {
                    return new ValidationResult($"Само файлове със следните разширения са позволени: {string.Join(", ", _allowedExtensions)}");
                }
            }

            return ValidationResult.Success;
        }
    }
}
