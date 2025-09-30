using System.ComponentModel.DataAnnotations;

namespace CVision.Data.Models
{
    public class Application
    {

       
        public int ApplicationId { get; set; }
        public int UserId { get; set; }
        public int JobId { get; set; }
        public int CVId { get; set; }
        public string Status { get; set; } = "Submitted";
        public DateTime AppliedAt { get; set; } = DateTime.Now;

        public User User { get; set; } = null!;
        public Job Job { get; set; } = null!;
        public CV CV { get; set; } = null!;
        public ICollection<ATSResult>? ATSResults { get; set; }
        public ICollection<ApplicationTest>? ApplicationTests { get; set; }
    
}
}
