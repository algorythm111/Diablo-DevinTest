using EM.BusinessLogic.ESPP;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPEnrollmentRepository
    {
        List<ESPPEmployeeEnrollmentShallow> GetESPPEnrollments(int companyId, int equityHolderId);
        List<ESPPEnrollment> GetESPPEnrollmentsByEquityHolderId(int companyId, int equityHolderId);
        Tuple<int, List<ESPPEnrollmentList>> GetESPPEnrollmentList(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        void SetRestrictionPredicate(int userId, int companyId);
    }
}
