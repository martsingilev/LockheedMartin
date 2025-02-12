using System.ComponentModel.DataAnnotations;

namespace LockheedMartin.Models
{
    public class PlaneType
    {
        public int Id { get; set; }

        [Display(Name = "Тип")]
        [Required(ErrorMessage = "Тип е задължително поле.")]
        public string Name { get; set; }

        [Display(Name = "Описание")]
        [Required(ErrorMessage = "Описание на типа е задължително поле.")]
        public string Description { get; set; }

        // Navigation property for Planes
        public virtual ICollection<Plane> Planes { get; set; } = new HashSet<Plane>();
    }
}
