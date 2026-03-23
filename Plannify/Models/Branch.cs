using System.ComponentModel.DataAnnotations;

namespace Plannify.Models
{
    /// <summary>
    /// Represents a class/batch of students
    /// Contains physical location metadata
    /// </summary>
    public class Batch
    {
        /// <summary>
        /// Primary key - unique identifier for batch
        /// </summary>
        [Key]
        public Guid BatchId { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Display name of batch (e.g., "MCA-A", "M.Sc DS", "M.Sc BDA")
        /// Must be unique
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string BatchName { get; set; } = string.Empty;

        /// <summary>
        /// Department/program this batch belongs to (e.g., "MCA", "M.Sc DS")
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        /// <summary>
        /// Default classroom assigned to this batch (e.g., "G03", "104")
        /// Can be overridden at slot level
        /// </summary>
        [MaxLength(50)]
        public string? RoomNumber { get; set; }

        /// <summary>
        /// Default lab assigned to this batch (e.g., "Lab 01", "Lab 02")
        /// Used for lab sessions
        /// </summary>
        [MaxLength(50)]
        public string? LabNumber { get; set; }

        /// <summary>
        /// Current semester number (1-8 typically)
        /// </summary>
        [Required]
        [Range(1, 12, ErrorMessage = "Semester must be between 1 and 12")]
        public int Semester { get; set; }

        /// <summary>
        /// Academic year for this batch (e.g., "2025-26")
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string AcademicYear { get; set; } = string.Empty;

        /// <summary>
        /// Number of students in this batch
        /// Optional - used for capacity planning
        /// </summary>
        [Range(0, 500, ErrorMessage = "Student count must be between 0 and 500")]
        public int? StudentCount { get; set; }

        /// <summary>
        /// Soft delete flag
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Timestamp when batch was created
        /// </summary>
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Timestamp when batch was last modified
        /// </summary>
        public DateTime? UpdatedOn { get; set; }

        // Navigation Properties

        /// <summary>
        /// All timetable slots for this batch
        /// Populated by EF Core
        /// </summary>
        public virtual ICollection<TimetableSlot> Slots { get; set; } = new List<TimetableSlot>();

        /// <summary>
        /// All generated schedules for this batch
        /// Tracks historical PDF generations
        /// </summary>
        public virtual ICollection<GeneratedSchedule> GeneratedSchedules { get; set; } = new List<GeneratedSchedule>();
    }
}