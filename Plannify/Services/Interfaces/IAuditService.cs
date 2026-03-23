using Plannify.Models;

namespace Plannify.Services.Interfaces
{
    /// <summary>
    /// Service for audit logging
    /// Pure logging service - tracks all significant system actions
    /// </summary>
    public interface IAuditService
    {
        /// <summary>
        /// Logs an action to the audit trail
        /// </summary>
        /// <param name="actionType">Type of action (Create, Update, Delete, Generate, Download, etc.)</param>
        /// <param name="entityType">Type of entity affected (Teacher, Subject, TimetableSlot, etc.)</param>
        /// <param name="entityId">Unique identifier of affected entity</param>
        /// <param name="performedBy">Username/email of user who performed action</param>
        /// <param name="details">Optional additional details (JSON or free text)</param>
        /// <param name="isSuccess">Whether action succeeded</param>
        /// <param name="errorMessage">Error message if action failed</param>
        /// <returns>Task representing the async operation</returns>
        /// <example>
        /// await _auditService.LogAsync(
        ///     "Generate",
        ///     "GeneratedSchedule",
        ///     scheduleId,
        ///     "admin@institute.edu",
        ///     $"Generated teacher schedule for {teacher.Initials}",
        ///     isSuccess: true
        /// );
        /// </example>
        Task LogAsync(
            string actionType,
            string entityType,
            Guid entityId,
            string performedBy,
            string? details = null,
            bool isSuccess = true,
            string? errorMessage = null);

        /// <summary>
        /// Gets recent audit logs for a specific entity
        /// </summary>
        /// <param name="entityType">Type of entity</param>
        /// <param name="entityId">Entity identifier</param>
        /// <param name="limit">Maximum number of logs to return</param>
        /// <returns>List of audit logs, most recent first</returns>
        Task<List<AuditLog>> GetLogsForEntityAsync(
            string entityType,
            Guid entityId,
            int limit = 50);

        /// <summary>
        /// Gets recent audit logs for a specific user
        /// </summary>
        /// <param name="performedBy">Username/email</param>
        /// <param name="limit">Maximum number of logs to return</param>
        /// <returns>List of audit logs, most recent first</returns>
        Task<List<AuditLog>> GetLogsForUserAsync(
            string performedBy,
            int limit = 100);

        /// <summary>
        /// Gets all audit logs within a date range
        /// </summary>
        /// <param name="startDate">Start of date range (inclusive)</param>
        /// <param name="endDate">End of date range (inclusive)</param>
        /// <returns>List of audit logs in chronological order</returns>
        Task<List<AuditLog>> GetLogsByDateRangeAsync(
            DateTime startDate,
            DateTime endDate);
    }
}