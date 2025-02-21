namespace LockheedMartin.Models.ViewModels.User
{
    public class UserViewModel : ApplicationUser
    {
        public string UserName { get; set; }
        public string? Role { get; set; }
        public string? Password { get; set; }
    }
}
