namespace EnglishAppAPI.Models
{
    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class RegistrationModel
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Initials { get; set; }
        public string Role { get; set; } // Nhận Role từ App (Admin hoặc User)
    }
}