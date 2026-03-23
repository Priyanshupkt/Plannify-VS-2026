using Plannify.Services.DTOs;
using Plannify.Services.Interfaces;

namespace Plannify.Services
{
    public class PdfService : IPdfService
    {
        public Task<string> GenerateBatchSchedulePdfAsync(BatchScheduleDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<string> GenerateTeacherSchedulePdfAsync(TeacherScheduleDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
