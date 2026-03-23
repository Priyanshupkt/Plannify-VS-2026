using Plannify.Models;
using Plannify.Services.DTOs;
using Plannify.Services.Interfaces;

namespace Plannify.Services
{
    public class StatisticsService : IStatisticsService
    {
        public WorkloadSummary Calculate(IEnumerable<TimetableSlot> slots, TimeSpan workingStartTime, TimeSpan workingEndTime)
        {
            throw new NotImplementedException();
        }
    }
}
