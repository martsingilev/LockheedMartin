using System.ComponentModel.DataAnnotations;

namespace LockheedMartin.Models.ViewModels.User
{
    public class UserLoginViewModel
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
