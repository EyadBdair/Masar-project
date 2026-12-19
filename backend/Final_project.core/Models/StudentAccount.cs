using System.ComponentModel.DataAnnotations;

namespace Final_project.Core.Models
{
    /// <summary>Everything the student profile page shows, in one object.</summary>
    public class StudentAccount
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string University { get; set; } = "";
        public string Major { get; set; } = "";
        public string CvFileName { get; set; } = "";
        public List<string> Skills { get; set; } = new();
        public List<ExperienceItem> Experiences { get; set; } = new();
    }

    /// <summary>What a student may change on their own profile. The role and the password are not here on purpose.</summary>
    public class StudentAccountUpdate
    {
        [Required, StringLength(100)] public string FullName { get; set; } = "";
        [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = "";
        [Required, RegularExpression(@"^\+?[0-9]{9,15}$")] public string Phone { get; set; } = "";
        [Required, StringLength(200)] public string University { get; set; } = "";
        [Required, StringLength(200)] public string Major { get; set; } = "";
        public List<string> Skills { get; set; } = new();
        public List<ExperienceItem> Experiences { get; set; } = new();
    }

    public class ExperienceItem
    {
        [Required, StringLength(200)] public string Title { get; set; } = "";
        [StringLength(200)] public string? Organization { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    /// <summary>Public counters for the home page (numbers only, no personal data).</summary>
    public class PortalStats
    {
        public int Opportunities { get; set; }
        public int Companies { get; set; }
        public int Students { get; set; }
        public int Applications { get; set; }
    }
}
