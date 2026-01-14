using Microsoft.AspNetCore.Identity;

namespace EnglishAppAPI.Models
{
    public class User : IdentityUser
    {
        public string? Initials { get; set; } // Tên viết tắt hoặc tên hiển thị
    }
}