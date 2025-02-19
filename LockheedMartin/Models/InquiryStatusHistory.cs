using LockheedMartin.Enums;
using System.ComponentModel.DataAnnotations;

namespace LockheedMartin.Models
{
    public class InquiryStatusHistory
    {
        public int Id { get; set; }

        [Display(Name = "Нов статус")]
        public InquiryStatus NewStatus { get; set; }

        //[Display(Name = "Променен от")]
        //public ApplicationUser ChangedBy { get; set; }

        [Display(Name = "Време на промяна")]
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign key to the Inquiry
        public int InquiryId { get; set; }
        public Inquiry Inquiry { get; set; }
    }
}
