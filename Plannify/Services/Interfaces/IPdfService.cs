using Plannify.Services.DTOs;
using Plannify.Services.DTOs;

namespace Plannify.Services.Interfaces
{
    /// <summary>
    /// Service for generating PDF schedule documents
    /// Layout only - accepts pre-structured DTOs
    /// Never queries database directly
    /// </summary>
    public interface IPdfService
    {
        /// <summary>
        /// Generates a PDF schedule for a teacher
        /// </summary>
        /// <param name="dto">Complete teacher schedule data</param>
        /// <returns>Full file path where PDF was saved</returns>
        /// <remarks>
        /// File naming format: {Initials}_Semester{Semester}_{AcademicYear}_v{Version}.pdf
        /// Example: JP_Semester1_2025-26_v1.pdf
        /// 
        /// PDF must contain:
        /// - Header: College name, academic year, semester, version
        /// - Teacher info: Name, initials, department, working hours
        /// - Body: Slots grouped by day with complete details
        /// - Footer: Total teaching hours, gap hours, generation timestamp
        /// 
        /// Saves to: /Storage/TeacherPDFs/
        /// </remarks>
        Task<string> GenerateTeacherSchedulePdfAsync(TeacherScheduleDto dto);

        /// <summary>
        /// Generates a PDF schedule for a batch/class
        /// </summary>
        /// <param name="dto">Complete batch schedule data</param>
        /// <returns>Full file path where PDF was saved</returns>
        /// <remarks>
        /// File naming format: {BatchName}_Semester{Semester}_{AcademicYear}_v{Version}.pdf
        /// Example: MCA-A_Semester1_2025-26_v1.pdf
        /// 
        /// PDF must contain:
        /// - Header: College name, academic year, semester, version
        /// - Batch info: Name, department, room, lab
        /// - Body: Slots grouped by day with teacher details
        /// - Footer: Generation timestamp
        /// 
        /// Saves to: /Storage/BatchPDFs/
        /// </remarks>
        Task<string> GenerateBatchSchedulePdfAsync(BatchScheduleDto dto);
    }
}