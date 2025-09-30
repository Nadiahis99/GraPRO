using static System.Net.Mime.MediaTypeNames;

namespace CVision.Data.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = ""; // Student or HR
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<HR>? HRs { get; set; }
        public ICollection<GoalTracking>? Goals { get; set; }
        public ICollection<CV>? CVs { get; set; }
        public ICollection<Application>? Applications { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
    }
}
