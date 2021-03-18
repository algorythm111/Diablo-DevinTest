namespace EM.Imports.Common.Services.Interfaces
{
    public interface IImportService
    {
        void UpdateRunLog(decimal runLogId, decimal completedCount, bool updateEndTimeIfCompleted = false);
    }
}
