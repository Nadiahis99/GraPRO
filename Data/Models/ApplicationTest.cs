using System.ComponentModel.DataAnnotations;

namespace CVision.Data.Models
{
    public class ApplicationTest
    {
        [Key]
        public int TestId { get; set; } 
        public int ApplicationId { get; set; }
        public string? TestName { get; set; }
        public decimal? Score { get; set; }
        public DateTime TakenAt { get; set; } = DateTime.Now;

        public Application Application { get; set; } = null!;
    }
}
