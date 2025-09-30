using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;

namespace CVision.Data.Models
{
    public class Job
    {

        [Key]
        public int JobId { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public string? Skills { get; set; }
        public int HRId { get; set; }
        public DateTime PostedAt { get; set; } = DateTime.Now;

        public HR HR { get; set; } = null!;
        public ICollection<Application>? Applications { get; set; }
    }
}
