using System.ComponentModel.DataAnnotations;

namespace LockheedMartin.Enums
{
    public enum InquiryStatus
    {
        [Display(Name = "Непрочетено")]
        Pending,

        [Display(Name = "Обработва се")]
        InProgress,

        [Display(Name = "Обработено")]
        Completed
    }
}
