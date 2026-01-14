using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishAppAPI.Models
{
    public class Vocabulary
    {
        [Key] // <--- Quan trọng: Đây là xác định khóa chính
        public int Id { get; set; } // <--- Phải có thuộc tính này

        [Required]
        public string Word { get; set; } = string.Empty;

        public string Meaning { get; set; } = string.Empty;

        public string? Pronunciation { get; set; }

        public string? Example { get; set; }

        public string? ImageUrl { get; set; }

        public string? WordType { get; set; }

        // Khóa ngoại liên kết với Topic
        public int TopicId { get; set; }

        [ForeignKey("TopicId")]
        public Topic? Topic { get; set; }
    }
}