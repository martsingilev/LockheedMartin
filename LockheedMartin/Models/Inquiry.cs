using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using LockheedMartin.Enums;

namespace LockheedMartin.Models
{
    public class Inquiry
    {
        public int Id { get; set; }

        [Display(Name = "Тема")]
        [Required(ErrorMessage = "Тема на запитването е задължително поле.")]
        public string Subject { get; set; }

        [Display(Name = "Съдържение")]
        [Required(ErrorMessage = "Съдържание на запитването е задължително поле.")]
        public string Content { get; set; }

        [Display(Name = "Имейл")]
        [Required(ErrorMessage = "Имейл е задължително поле.")]
        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Имe на фирмата")]
        [Required(ErrorMessage = "Име на фирмата е задължително поле.")]
        public string FirmName { get; set; }

        [Display(Name = "ЕИК")]
        [Required(ErrorMessage = "ЕИК на фирмата е задължително поле.")]
        public string UIC { get; set; }

        [Display(Name = "МОЛ")]
        [Required(ErrorMessage = "МОЛ на фирмата е задължително поле.")]
        public string Custodian { get; set; }

        [Display(Name = "Държава")]
        [Required(ErrorMessage = "Държава е задължително поле.")]
        public string Country { get; set; }

        [Display(Name = "Град")]
        [Required(ErrorMessage = "Град е задължително поле.")]
        public string City { get; set; }

        [Display(Name = "Адрес")]
        [Required(ErrorMessage = "Адрес е задължително поле.")]
        public string Address { get; set; }

        [Display(Name = "Дата")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Статус")]
        public InquiryStatus Status { get; set; } = InquiryStatus.Pending;
        public ICollection<InquiryStatusHistory> StatusHistories { get; set; } = new List<InquiryStatusHistory>();

        // Foreign key to Plane
        [Display(Name = "Самолет")]
        [Required(ErrorMessage = "Самолета е задължително поле.")]
        public int PlaneId { get; set; }

        [Display(Name = "Самолет")]
        [ForeignKey("PlaneId")]
        public virtual Plane? Plane { get; set; }
    }
}
