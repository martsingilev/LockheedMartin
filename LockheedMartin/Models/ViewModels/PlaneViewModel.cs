using System.ComponentModel.DataAnnotations;
using LockheedMartin.Models;

namespace LockheedMartin.Models.ViewModels
{
    public class PlaneViewModel : Plane
    {
        [Display(Name = "Качване на снимка")]
        [AllowedImage(".jpg,.jpeg", 15)]
        public IFormFile? ImageFile { get; set; }
    }
}
