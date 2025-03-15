using System;

namespace EM.BusinessLogic.BackgroundJobs
{
    public interface IPeriodEndCloseBackgroundJobs
    {
        /// <summary>
        /// Runs the job stored procedure for the period end close process
        /// </summary>
        /// <param name="companyId">The Company Id</param>
        /// <param name="beginDate">The Report begin date</param>
        /// <param name="endDate">The Report End date</param>
        /// <param name="pecMasterId">The Period End Close Master Identifier</param>
        /// <param name="useFda">Run FDA process></param>
        void RunPeriodEndCloseJob(int companyId, DateTime beginDate, DateTime endDate, int pecMasterId, bool useFda);
    }
}
