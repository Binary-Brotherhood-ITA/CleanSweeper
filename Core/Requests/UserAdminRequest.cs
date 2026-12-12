
// Samler bruger og brugerkonti, så vi kan sende det samlet i en HTTP-request via API til Controller
namespace Core
{
    public class UserAdminRequest
    {
        public User User { get; set; } = new User();
        public UserAccount Account { get; set; } = new UserAccount();
    }
}
