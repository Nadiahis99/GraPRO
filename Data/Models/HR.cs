using System.ComponentModel.DataAnnotations;

namespace CVision.Data.Models
{
    public class HR
    {
        [Key]
        public int HRId { get; set; }
        public int UserId { get; set; }
        public string? Industry { get; set; }
        public string? Location { get; set; }

        public User User { get; set; } = null!;
        public ICollection<Job>? Jobs { get; set; }
    }
}

