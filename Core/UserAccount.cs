namespace Core
{
    public class UserAccount
    {
        // get	Gør det muligt at læse værdien
        // set	Gør det muligt at ændre værdien
        public int Id { get; set; }
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string? Role { get; set; }

        // Bestemmer om brugerkontoen er aktiv
        public bool IsActive { get; set; } = true;
    }
}