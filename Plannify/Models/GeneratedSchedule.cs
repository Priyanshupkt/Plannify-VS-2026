using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plannify.Models
{
    /// <summary>
    /// Tracks generated PDF schedule artifacts
    /// Links generated files to their source version and target entity
    /// File binary is NOT stored in database - only file path
    /// </summary>
    public class GeneratedSchedule
    {
        /// <summary>
        /// Primary key - unique identifier for generated schedule
        /// </summary>
        [Key]
        public Guid ScheduleId { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Foreign key to TimetableVersion
        /// Indicates which version this schedule was generated from
        /// </summary>
        [Required]
        public Guid VersionId { get; set; }

        /// <summary>
        /// Type of schedule generated
        /// "Teacher" for individual teacher schedules
        /// "Batch" for class/batch schedules
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string GeneratedForType { get; set; } = string.Empty;

        /// <summary>
        /// Reference ID to the target entity
        /// - TeacherId if GeneratedForType = "Teacher"
        /// - BatchId if GeneratedForType = "Batch"
        /// </summary>
        [Required]
        public Guid ReferenceId { get; set; }

        /// <summary>
        /// Physical file path where PDF is stored on server
        /// e.g., "/Storage/TeacherPDFs/JP_Semester1_2025-26_v1.pdf"
        /// Relative to application root or absolute path
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// Original filename (for download purposes)
        /// e.g., "JP_Semester1_2025-26_v1.pdf"
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// File size in bytes
        /// Useful for storage management
        /// </summary>
        public long FileSizeBytes { get; set; }

        /// <summary>
        /// Timestamp when PDF was generated
        /// </summary>
        public DateTime GeneratedOn { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Username/email of user who triggered generation
        /// Captured from Identity context
        /// </summary>
        [Required]
        [MaxLength(256)]
        public string GeneratedBy { get; set; } = string.Empty;

        /// <summary>
        /// Optional notes about generation
        /// e.g., "Re-generated after correction", "Initial generation"
        /// </summary>
        [MaxLength(500)]
        public string? Notes { get; set; }

        /// <summary>
        /// Indicates if this file has been downloaded by the target user
        /// Useful for tracking distribution
        /// </summary>
        public bool HasBeenDownloaded { get; set; } = false;

        /// <summary>
        /// First download timestamp
        /// </summary>
        public DateTime? FirstDownloadedOn { get; set; }

        /// <summary>
        /// Total number of times downloaded
        /// </summary>
        public int DownloadCount { get; set; } = 0;

        // Navigation Properties

        /// <summary>
        /// The timetable version this schedule was generated from
        /// Populated by EF Core
        /// </summary>
        [ForeignKey(nameof(VersionId))]
        public virtual TimetableVersion? Version { get; set; }

        /// <summary>
        /// The teacher this schedule was generated for
        /// Only populated if GeneratedForType = "Teacher"
        /// ReferenceId must match TeacherId
        /// </summary>
        [ForeignKey(nameof(ReferenceId))]
        public virtual Teacher? Teacher { get; set; }

        /// <summary>
        /// The batch this schedule was generated for
        /// Only populated if GeneratedForType = "Batch"
        /// ReferenceId must match BatchId
        /// </summary>
        [ForeignKey(nameof(ReferenceId))]
        public virtual Batch? Batch { get; set; }
    }
}