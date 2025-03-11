using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LockheedMartin.Models
{
    public class Plane
    {
        public int Id { get; set; }

        [Display(Name = "Име")]
        [Required(ErrorMessage = "Име на самолета е задължително поле.")]
        public string Name { get; set; }

        [Display(Name = "Спецификация")]
        [Required(ErrorMessage = "Спецификация на самолета е задължително поле.")]
        public string Specification { get; set; }

        [Display(Name = "Наличност")]
        [Required(ErrorMessage = "Статус на наличност е задължителен.")]
        public bool IsAvailable { get; set; }

        // Navigation property for multiple images
        public ICollection<PlaneImage> Images { get; set; } = new List<PlaneImage>();

        // Foreign key to PlaneType
        [Display(Name = "Тип")]
        [Required(ErrorMessage = "Типът на самолета е задължително поле.")]
        public int PlaneTypeId { get; set; }

        [Display(Name = "Тип")]
        [ForeignKey("PlaneTypeId")]
        public virtual PlaneType? PlaneType { get; set; }
    }

    public class PlaneImage
    {
        public int Id { get; set; }
        public string ImagePath { get; set; } // Path to the image in wwwroot
        public int PlaneId { get; set; } // Foreign key to Plane

        [ForeignKey("PlaneId")]
        public virtual Plane Plane { get; set; }
    }
}
