using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Net.Mime.MediaTypeNames;

namespace CVision.Data.Models
{
    public class CV
    {

        public int CVId { get; set; }
        public int UserId { get; set; }
        public string FileId { get; set; } = "";
        public string? ExtractedSkills { get; set; }
        public string? ExtractedEducation { get; set; }
        public string? ExtractedExperience { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.Now;

        public User User { get; set; } = null!;
        public ICollection<Application>? Applications { get; set; }
        public ICollection<ATSResult>? ATSResults { get; set; }
    }
}
