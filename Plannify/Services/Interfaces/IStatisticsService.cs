using Plannify.Models;
using Plannify.Services.DTOs;
using Plannify.Services.DTOs;

namespace Plannify.Services.Interfaces
{
    /// <summary>
    /// Service for calculating workload statistics from timetable slots
    /// Pure calculation service - no database access
    /// </summary>
    public interface IStatisticsService
    {
        /// <summary>
        /// Calculates workload summary from a collection of timetable slots
        /// </summary>
        /// <param name="slots">Collection of timetable slots to analyze</param>
        /// <param name="workingStartTime">Teacher's working start time (for utilization calculation)</param>
        /// <param name="workingEndTime">Teacher's working end time (for utilization calculation)</param>
        /// <returns>Calculated workload summary with all metrics</returns>
        /// <remarks>
        /// Rules:
        /// - Ignores slots where IsDeleted = true
        /// - Teaching hours = sum of (!IsGap) slot durations
        /// - Gap hours = sum of (IsGap) slot durations
        /// - Groups by day for daily breakdown
        /// - Calculates utilization percentage based on working window
        /// </remarks>
        WorkloadSummary Calculate(
            IEnumerable<TimetableSlot> slots,
            TimeSpan workingStartTime,
            TimeSpan workingEndTime);
    }
}