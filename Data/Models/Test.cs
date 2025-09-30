using System.ComponentModel.DataAnnotations;

namespace CVision.Data.Models
{
    public class Test
    {
        [Key]
        public int TestId { get; set; }
        public string Title { get; set; } = "";
        public string? Type { get; set; }
        public string? Difficulty { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    
}
}
