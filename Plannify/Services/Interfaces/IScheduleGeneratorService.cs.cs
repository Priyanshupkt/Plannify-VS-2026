namespace Plannify.Services.Interfaces
{
    /// <summary>
    /// Main orchestration service for schedule generation
    /// Coordinates: data fetching, statistics calculation, PDF generation, and audit logging
    /// </summary>
    public interface IScheduleGeneratorService
    {
        /// <summary>
        /// Generates a PDF schedule for a specific teacher
        /// </summary>
        /// <param name="teacherId">Teacher identifier</param>
        /// <param name="versionId">Timetable version identifier</param>
        /// <param name="generatedBy">Username/email of user triggering generation</param>
        /// <returns>Unique identifier of generated schedule record</returns>
        /// <exception cref="ArgumentException">If teacher or version not found</exception>
        /// <exception cref="InvalidOperationException">If no slots found for teacher</exception>
        /// <remarks>
        /// Process flow:
        /// 1. Validate teacher and version exist
        /// 2. Fetch all active slots for teacher in specified version
        /// 3. Throw exception if no slots found
        /// 4. Build TeacherScheduleDto
        /// 5. Call StatisticsService to calculate workload
        /// 6. Call PdfService to generate PDF
        /// 7. Save GeneratedSchedule record to database
        /// 8. Log action via AuditService
        /// 9. Return GeneratedSchedule.ScheduleId
        /// </remarks>
        Task<Guid> GenerateForTeacherAsync(
            Guid teacherId,
            Guid versionId,
            string generatedBy);

        /// <summary>
        /// Generates a PDF schedule for a specific batch/class
        /// </summary>
        /// <param name="batchId">Batch identifier</param>
        /// <param name="versionId">Timetable version identifier</param>
        /// <param name="generatedBy">Username/email of user triggering generation</param>
        /// <returns>Unique identifier of generated schedule record</returns>
        /// <exception cref="ArgumentException">If batch or version not found</exception>
        /// <exception cref="InvalidOperationException">If no slots found for batch</exception>
        /// <remarks>
        /// Process flow:
        /// 1. Validate batch and version exist
        /// 2. Fetch all active slots for batch in specified version
        /// 3. Throw exception if no slots found
        /// 4. Build BatchScheduleDto
        /// 5. Call PdfService to generate PDF
        /// 6. Save GeneratedSchedule record to database
        /// 7. Log action via AuditService
        /// 8. Return GeneratedSchedule.ScheduleId
        /// </remarks>
        Task<Guid> GenerateForBatchAsync(
            Guid batchId,
            Guid versionId,
            string generatedBy);

        /// <summary>
        /// Gets details of a generated schedule
        /// </summary>
        /// <param name="scheduleId">Generated schedule identifier</param>
        /// <returns>Generated schedule details or null if not found</returns>
        Task<Models.GeneratedSchedule?> GetGeneratedScheduleAsync(Guid scheduleId);

        /// <summary>
        /// Gets all generated schedules for a specific teacher
        /// </summary>
        /// <param name="teacherId">Teacher identifier</param>
        /// <param name="limit">Maximum number of records to return</param>
        /// <returns>List of generated schedules, most recent first</returns>
        Task<List<Models.GeneratedSchedule>> GetTeacherSchedulesAsync(
            Guid teacherId,
            int limit = 10);

        /// <summary>
        /// Gets all generated schedules for a specific batch
        /// </summary>
        /// <param name="batchId">Batch identifier</param>
        /// <param name="limit">Maximum number of records to return</param>
        /// <returns>List of generated schedules, most recent first</returns>
        Task<List<Models.GeneratedSchedule>> GetBatchSchedulesAsync(
            Guid batchId,
            int limit = 10);
    }
}