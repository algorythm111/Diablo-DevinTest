using System;

namespace EM.BusinessLogic.BackgroundJobs
{
    public interface ITaLetterBackgroundJobs
    {
        void EnqueueTaLetters(TimeZoneInfo timeZoneInfo);
        void RunTaLetter(decimal companyId, long letterId, DateTime date);
        void UploadTaLetter(long logId);
    }
}
