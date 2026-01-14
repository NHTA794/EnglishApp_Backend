using System.ComponentModel.DataAnnotations;

namespace EnglishAppAPI.Models
{
    public class Topic
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty; // Ví dụ: Unit 1: Hobbies
        public string? Description { get; set; }
    }
}