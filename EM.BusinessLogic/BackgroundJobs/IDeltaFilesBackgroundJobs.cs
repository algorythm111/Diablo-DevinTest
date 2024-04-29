namespace EM.BusinessLogic.BackgroundJobs
{
    public interface IDeltaFilesBackgroundJobs
    {
        void DeleteRedundantDeltaHistoryRecords();
    }
}
