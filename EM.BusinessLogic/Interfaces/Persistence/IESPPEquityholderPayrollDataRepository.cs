using System;
using EM.BusinessLogic.ESPP;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Enums;


namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPEquityholderPayrollDataRepository: IFieldLevelRestrictionFilter
    {
        List<ESPPEquityholderPayrollData> GetEsppEquityholderPayrollDataList(int companyId);
        ISaveResult SaveEsppEquityholderPayrollData( int userId, ESPPEquityholderPayrollData payrollData);
        ISaveResult DeleteEsppEquityholderPayrollData(int payrollDataId);
        List<EquityHolder> GetEquityholderList(int companyId, string searchTerm);
        ESPPEquityholderPayrollData GetEsppEquityholderPayrollData(int payrollDataId);
        List<ESPPEquityholderPayrollDataShallow> GetEsppEquityholderPayrollData(int companyId, int equityHolderId);
        ESPPEquityholderPayrollData GetEsppEquityholderPayrollDataByEquityHolderId(int companyId, int equityHolderId);
        List<ESPPEquityholderPayrollData> GetPayrollDataWithPaging(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        int CountPayrollData(int companyId, Dictionary<string, List<string>> filters = null);
        Tuple<int, List<ESPPEquityholderPayrollData>> GetPayrolldataWithSprocNew(int companyId, int userId,int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        void SetRestrictionPredicate(int userId, int companyId);       
    }
}
