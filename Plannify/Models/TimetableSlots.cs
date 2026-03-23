using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plannify.Models
{
    /// <summary>
    /// Core scheduling unit - represents a single slot in the timetable
    /// Links together: Version, Teacher, Subject, Batch, Time, Location
    /// No overlap validation in Phase 1 (handled in future phases)
    /// No derived fields (duration, teaching hours) stored - calculated on demand
    /// </summary>
    public class TimetableSlot
    {
        /// <summary>
        /// Primary key - unique identifier for slot
        /// </summary>
        [Key]
        public Guid SlotId { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Foreign key to TimetableVersion
        /// All slots belong to exactly one version
        /// </summary>
        [Required]
        public Guid VersionId { get; set; }

        /// <summary>
        /// Foreign key to Teacher
        /// Nullable to support gap/free periods or unassigned slots
        /// </summary>
        public Guid? TeacherId { get; set; }

        /// <summary>
        /// Foreign key to Batch
        /// Required - every slot must be assigned to a batch
        /// </summary>
        [Required]
        public Guid BatchId { get; set; }

        /// <summary>
        /// Foreign key to Subject
        /// Nullable to support gap/free periods
        /// </summary>
        public Guid? SubjectId { get; set; }

        /// <summary>
        /// Day of week this slot occurs
        /// Monday = 1, Sunday = 0
        /// </summary>
        [Required]
        public DayOfWeek Day { get; set; }

        /// <summary>
        /// Start time of the slot (e.g., 09:00, 14:00)
        /// </summary>
        [Required]
        public TimeSpan StartTime { get; set; }

        /// <summary>
        /// End time of the slot (e.g., 10:00, 15:00)
        /// Must be greater than StartTime
        /// </summary>
        [Required]
        public TimeSpan EndTime { get; set; }

        /// <summary>
        /// Room/Lab location for this specific slot
        /// Can override batch default location
        /// </summary>
        [MaxLength(100)]
        public string? RoomNumber { get; set; }

        /// <summary>
        /// Indicates if this is a gap/free period
        /// If true, TeacherId and SubjectId should be null
        /// Gap periods count toward teacher workload statistics
        /// </summary>
        public bool IsGap { get; set; } = false;

        /// <summary>
        /// Soft delete flag
        /// Allows slots to be removed without hard deletion
        /// Preserves historical data integrity
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// Timestamp when slot was created
        /// </summary>
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Timestamp when slot was last modified
        /// </summary>
        public DateTime? UpdatedOn { get; set; }

        /// <summary>
        /// Optional notes/comments about this slot
        /// e.g., "Double period for lab", "Combined with Section B"
        /// </summary>
        [MaxLength(500)]
        public string? Notes { get; set; }

        // Navigation Properties

        /// <summary>
        /// The timetable version this slot belongs to
        /// Populated by EF Core
        /// </summary>
        [ForeignKey(nameof(VersionId))]
        public virtual TimetableVersion? Version { get; set; }

        /// <summary>
        /// The teacher assigned to this slot
        /// Null for gap periods
        /// Populated by EF Core
        /// </summary>
        [ForeignKey(nameof(TeacherId))]
        public virtual Teacher? Teacher { get; set; }

        /// <summary>
        /// The subject taught in this slot
        /// Null for gap periods
        /// Populated by EF Core
        /// </summary>
        [ForeignKey(nameof(SubjectId))]
        public virtual Subject? Subject { get; set; }

        /// <summary>
        /// The batch/class attending this slot
        /// Populated by EF Core
        /// </summary>
        [ForeignKey(nameof(BatchId))]
        public virtual Batch? Batch { get; set; }

        // Computed Properties (not stored in DB)

        /// <summary>
        /// Calculated duration of the slot in hours
        /// Not stored - computed on demand
        /// </summary>
        [NotMapped]
        public double DurationHours => (EndTime - StartTime).TotalHours;

        /// <summary>
        /// Human-readable time slot display
        /// e.g., "09:00 - 10:00"
        /// </summary>
        [NotMapped]
        public string TimeSlotDisplay => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
    }
}