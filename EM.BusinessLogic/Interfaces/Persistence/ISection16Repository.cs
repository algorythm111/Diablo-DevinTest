using System;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Section16;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ISection16Repository
    {
        List<Section16Event> GetSection16Events(int companyId, int pageSize, int pageNum);
        ISaveResult UpdateFilingDate(int companyId, int section16EventId, DateTime filingDate);
        ISaveResult DeleteSection16Event(int companyId, int section16EventId);
    }
}
