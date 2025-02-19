using System.ComponentModel.DataAnnotations;

namespace LockheedMartin.ViewModels.User
{
    public class UserLoginViewModel
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
