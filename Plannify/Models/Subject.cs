using System.ComponentModel.DataAnnotations;

namespace Plannify.Models
{
    /// <summary>
    /// Represents an academic subject/course
    /// Contains metadata only - no timetable logic
    /// </summary>
    public class Subject
    {
        /// <summary>
        /// Primary key - unique identifier for subject
        /// </summary>
        [Key]
        public Guid SubjectId { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Full name of the subject (e.g., "Web Technologies & .NET Framework")
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string SubjectName { get; set; } = string.Empty;

        /// <summary>
        /// Official subject code (e.g., "IT3EPHC550")
        /// Must be unique across all subjects
        /// </summary>
        [Required]
        [MaxLength(50)]
        [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Subject code must be alphanumeric uppercase")]
        public string SubjectCode { get; set; } = string.Empty;

        /// <summary>
        /// Type/category of subject
        /// </summary>
        [Required]
        public SubjectType SubjectType { get; set; }

        /// <summary>
        /// Total hours required for this subject in the semester
        /// Used for workload planning and statistics
        /// </summary>
        [Required]
        [Range(1, 200, ErrorMessage = "Total hours must be between 1 and 200")]
        public int TotalHoursPerSemester { get; set; }

        /// <summary>
        /// Department offering this subject (e.g., "MCA", "M.Sc DS")
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        /// <summary>
        /// Indicates if this is a lab/practical subject
        /// Lab subjects typically require longer time slots
        /// </summary>
        public bool IsLab { get; set; } = false;

        /// <summary>
        /// Indicates if this subject requires consecutive 2-hour slots
        /// Useful for labs or intensive sessions
        /// </summary>
        public bool RequiresDoubleSlot { get; set; } = false;

        /// <summary>
        /// Soft delete flag
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Timestamp when subject was created
        /// </summary>
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Timestamp when subject was last modified
        /// </summary>
        public DateTime? UpdatedOn { get; set; }

        // Navigation Properties

        /// <summary>
        /// All timetable slots for this subject
        /// Populated by EF Core
        /// </summary>
        public virtual ICollection<TimetableSlot> Slots { get; set; } = new List<TimetableSlot>();
    }

    /// <summary>
    /// Subject type enumeration
    /// Stored as integer in database
    /// </summary>
    public enum SubjectType
    {
        Core = 1,
        Elective = 2,
        Lab = 3,
        Library = 4,
        Aptitude = 5,
        Theory = 6
    }
}