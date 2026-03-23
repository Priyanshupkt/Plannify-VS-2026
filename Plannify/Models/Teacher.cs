using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plannify.Models
{
    /// <summary>
    /// Represents a faculty member in the institute.
    /// Linked to ASP.NET Identity for authentication.
    /// Workload is calculated dynamically, never stored.
    /// </summary>
    public class Teacher
    {
        /// <summary>
        /// Primary key - unique identifier for teacher
        /// </summary>
        [Key]
        public Guid TeacherId { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Foreign key to ASP.NET Identity User
        /// Links teacher record to authentication system
        /// </summary>
        [Required]
        [MaxLength(450)]
        public string IdentityUserId { get; set; } = string.Empty;

        /// <summary>
        /// Full name of the teacher (e.g., "John Peter Smith")
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Unique initials used for display and file naming (e.g., "JP", "SB")
        /// Must be uppercase, unique across all teachers
        /// </summary>
        [Required]
        [MaxLength(10)]
        [RegularExpression(@"^[A-Z]+$", ErrorMessage = "Initials must be uppercase letters only")]
        public string Initials { get; set; } = string.Empty;

        /// <summary>
        /// Start time of teacher's working window (e.g., 09:00)
        /// </summary>
        [Required]
        public TimeSpan WorkingStartTime { get; set; } = new TimeSpan(9, 0, 0);

        /// <summary>
        /// End time of teacher's working window (e.g., 16:00)
        /// </summary>
        [Required]
        public TimeSpan WorkingEndTime { get; set; } = new TimeSpan(16, 0, 0);

        /// <summary>
        /// Maximum allowed gap/free hours per day
        /// Used for validation and workload reports
        /// </summary>
        [Required]
        [Range(0, 8, ErrorMessage = "Gap hours must be between 0 and 8")]
        public int MaxGapHoursPerDay { get; set; } = 2;

        /// <summary>
        /// Minimum break time required between consecutive slots (in minutes)
        /// </summary>
        [Required]
        [Range(0, 120, ErrorMessage = "Break minutes must be between 0 and 120")]
        public int MinBreakMinutes { get; set; } = 10;

        /// <summary>
        /// Soft delete flag - false if teacher is archived/inactive
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Timestamp when teacher record was created
        /// </summary>
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Timestamp when teacher record was last modified
        /// </summary>
        public DateTime? UpdatedOn { get; set; }

        // Navigation Properties

        /// <summary>
        /// All timetable slots assigned to this teacher
        /// Populated by EF Core, never manually set
        /// </summary>
        public virtual ICollection<TimetableSlot> Slots { get; set; } = new List<TimetableSlot>();

        /// <summary>
        /// All generated schedules for this teacher
        /// Tracks historical PDF generations
        /// </summary>
        public virtual ICollection<GeneratedSchedule> GeneratedSchedules { get; set; } = new List<GeneratedSchedule>();
    }
}