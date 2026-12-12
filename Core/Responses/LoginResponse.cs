namespace Core  
{
    public class LoginResponse
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string Role { get; set; }

        // Brugerkontoens status
        public bool IsActive { get; set; } = true;
    }
}