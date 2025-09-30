using System.ComponentModel.DataAnnotations;

namespace CVision.Data.Models
{
    public class GoalTracking
    {
        [Key]
        public int GoalId { get; set; }
        public int UserId { get; set; }
        public string GoalName { get; set; } = "";
        public decimal Progress { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User User { get; set; } = null!;
    }
}
