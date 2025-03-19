using System;

namespace EM.BusinessLogic.BackgroundJobs
{
    public interface IPeriodEndCloseBackgroundJobs
    {
        /// <summary>
        /// Runs the job stored procedure for the period end close process
        /// </summary>
        /// <param name="pecMasterId">The Period End Close Master Identifier</param>
        /// <param name="useFda">Run FDA process</param>
        void RunPeriodEndCloseJob(int pecMasterId, bool useFda);
    }
}
