using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces
{
    public interface IDeltaFilesRepository
    {
        Dictionary<string, int> DeleteRedundantNextGenDeltaHistoryRecords();
    }
}
