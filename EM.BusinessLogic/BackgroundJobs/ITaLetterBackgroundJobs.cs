using EM.BusinessLogic.Enums;
using Hangfire;
using System;

namespace EM.BusinessLogic.BackgroundJobs
{
    public interface ITaLetterBackgroundJobs
    {
        /// <summary>
        /// Enqueue time-based TA letters.
        /// </summary>
        /// <param name="timeZoneInfo"></param>
        [Queue(JobNames.NGQueueId)]
        void EnqueueTaLetters(TimeZoneInfo timeZoneInfo);

        /// <summary>
        /// Enqueue TA letters for a specific company that are scheduled to run after importing transactions.
        /// </summary>
        /// <remarks>
        /// This method is triggered by a stored procedure written in PL/SQL within the database. 
        /// To ensure compatibility, the method signature must exactly match the stored procedure's signature.
        /// 
        /// **Important:** If you modify the name, parameters or return type of this method, you must also update  
        /// the stored procedure `pkg_hangfire.enqueue_ta_letters(in_companyid in integer)` accordingly.
        /// </remarks>
        /// <param name="companyId">The unique identifier of the company for which TA letters to run.</param>
        [Queue(JobNames.NGQueueId)]
        void EnqueueTaLetters(int companyId);

        /// <summary>
        /// Run the given TA letter.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="letterId"></param>
        /// <param name="date"></param>
        void RunTaLetter(decimal companyId, long letterId, DateTime date);

        /// <summary>
        /// Upload file of given TA letter log record.
        /// </summary>
        /// <param name="logId"></param>
        void UploadTaLetter(long logId);
    }
}
