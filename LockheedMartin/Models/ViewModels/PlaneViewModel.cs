using System.ComponentModel.DataAnnotations;
using LockheedMartin.Models;

namespace LockheedMartin.Models.ViewModels
{
    public class PlaneViewModel : Plane
    {
        [Display(Name = "Качване на снимка")]
        public List<IFormFile>? ImageFiles { get; set; }

        [Display(Name = "Изтриване на изображения")]
        public List<int>? ImagesToDelete { get; set; } // IDs of images to delete
    }
}
