using System.ComponentModel.DataAnnotations;

namespace Plannify.Models
{
    /// <summary>
    /// Represents a version of the timetable
    /// Enables historical tracking and rollback capability
    /// Only one version can be active at a time
    /// </summary>
    public class TimetableVersion
    {
        /// <summary>
        /// Primary key - unique identifier for version
        /// </summary>
        [Key]
        public Guid VersionId { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Sequential version number (1, 2, 3, etc.)
        /// Increments with each new version created
        /// </summary>
        [Required]
        public int VersionNumber { get; set; }

        /// <summary>
        /// Academic year this version applies to (e.g., "2025-26")
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string AcademicYear { get; set; } = string.Empty;

        /// <summary>
        /// Semester this version applies to (1-8 typically)
        /// </summary>
        [Required]
        [Range(1, 12, ErrorMessage = "Semester must be between 1 and 12")]
        public int Semester { get; set; }

        /// <summary>
        /// Indicates if this is the currently active version
        /// RULE: Only ONE version can have IsActive = true at any time
        /// Enforced at application level and database level
        /// </summary>
        public bool IsActive { get; set; } = false;

        /// <summary>
        /// Optional description/notes about this version
        /// e.g., "Initial timetable", "Revised after room changes"
        /// </summary>
        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Timestamp when this version was created
        /// </summary>
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Username/email of admin who created this version
        /// Captured from Identity context
        /// </summary>
        [Required]
        [MaxLength(256)]
        public string CreatedBy { get; set; } = string.Empty;

        /// <summary>
        /// Timestamp when this version was archived/deactivated
        /// Null if version is still active or never activated
        /// </summary>
        public DateTime? ArchivedOn { get; set; }

        /// <summary>
        /// Username of admin who archived this version
        /// </summary>
        [MaxLength(256)]
        public string? ArchivedBy { get; set; }

        // Navigation Properties

        /// <summary>
        /// All timetable slots belonging to this version
        /// Populated by EF Core
        /// </summary>
        public virtual ICollection<TimetableSlot> Slots { get; set; } = new List<TimetableSlot>();

        /// <summary>
        /// All generated schedules created from this version
        /// Tracks all PDF generations for this version
        /// </summary>
        public virtual ICollection<GeneratedSchedule> GeneratedSchedules { get; set; } = new List<GeneratedSchedule>();
    }
}