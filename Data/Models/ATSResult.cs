using System.ComponentModel.DataAnnotations;

namespace CVision.Data.Models
{
    public class ATSResult
    {
        [Key]
        public int ATSId { get; set; }  

        public int ApplicationId { get; set; }
        public int CVId { get; set; }
        public string? MatchedSkills { get; set; }
        public decimal? MatchScore { get; set; }
        public DateTime EvaluatedAt { get; set; } = DateTime.Now;

        public Application Application { get; set; } = null!;
        public CV CV { get; set; } = null!;
    }
}
