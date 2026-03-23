using System.ComponentModel.DataAnnotations;

namespace Plannify.Models
{
    /// <summary>
    /// Tracks all significant actions in the system
    /// Provides audit trail for compliance and debugging
    /// Kept intentionally flexible to accommodate various action types
    /// </summary>
    public class AuditLog
    {
        /// <summary>
        /// Primary key - unique identifier for log entry
        /// </summary>
        [Key]
        public Guid LogId { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Type of action performed
        /// e.g., "Create", "Update", "Delete", "Generate", "Download", "Activate", "Archive"
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string ActionType { get; set; } = string.Empty;

        /// <summary>
        /// Type of entity the action was performed on
        /// e.g., "Teacher", "Subject", "Batch", "TimetableVersion", "TimetableSlot", "GeneratedSchedule"
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string EntityType { get; set; } = string.Empty;

        /// <summary>
        /// Unique identifier of the entity affected
        /// Can reference any entity type (Teacher, Subject, Batch, etc.)
        /// </summary>
        [Required]
        public Guid EntityId { get; set; }

        /// <summary>
        /// Username/email of user who performed the action
        /// Captured from Identity context
        /// </summary>
        [Required]
        [MaxLength(256)]
        public string PerformedBy { get; set; } = string.Empty;

        /// <summary>
        /// Timestamp when action was performed
        /// Stored in UTC for consistency
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Additional details about the action
        /// JSON serialized data or free-form text
        /// Max 4000 chars to stay within SQL Server limits
        /// </summary>
        [MaxLength(4000)]
        public string? Details { get; set; }

        /// <summary>
        /// IP address of user who performed the action
        /// Optional - useful for security auditing
        /// </summary>
        [MaxLength(50)]
        public string? IpAddress { get; set; }

        /// <summary>
        /// User agent string
        /// Optional - useful for identifying access patterns
        /// </summary>
        [MaxLength(500)]
        public string? UserAgent { get; set; }

        /// <summary>
        /// Indicates if the action was successful
        /// False for failed operations (e.g., validation failures)
        /// </summary>
        public bool IsSuccess { get; set; } = true;

        /// <summary>
        /// Error message if action failed
        /// </summary>
        [MaxLength(1000)]
        public string? ErrorMessage { get; set; }

        // No navigation properties - AuditLog is intentionally decoupled
        // to prevent cascading deletes and maintain historical integrity
    }
}