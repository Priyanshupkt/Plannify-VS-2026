using Plannify.Models;
using Plannify.Services.Interfaces;

namespace Plannify.Services
{
    public class ScheduleGeneratorService : IScheduleGeneratorService
    {
        public Task<Guid> GenerateForBatchAsync(Guid batchId, Guid versionId, string generatedBy)
        {
            throw new NotImplementedException();
        }

        public Task<Guid> GenerateForTeacherAsync(Guid teacherId, Guid versionId, string generatedBy)
        {
            throw new NotImplementedException();
        }

        public Task<List<GeneratedSchedule>> GetBatchSchedulesAsync(Guid batchId, int limit = 10)
        {
            throw new NotImplementedException();
        }

        public Task<GeneratedSchedule?> GetGeneratedScheduleAsync(Guid scheduleId)
        {
            throw new NotImplementedException();
        }

        public Task<List<GeneratedSchedule>> GetTeacherSchedulesAsync(Guid teacherId, int limit = 10)
        {
            throw new NotImplementedException();
        }
    }
}
