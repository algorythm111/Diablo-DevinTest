using System.Collections.Generic;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPEnrollmentPeriodRepository
    {
        List<ESPPEnrollmentPeriod> GetESPPEnrollmentPeriodsByEquityHolderCode(int companyId, string equityHolderCode);
        List<ESPPEnrollmentPeriod> GetESPPEnrollmentPeriodsByEquityHolderId(int companyId, int equityHolderId);
        List<ESPPEnrollmentPeriod> GetESPPEnrollmentPeriodsByEquityHolderIdShallow(int companyId, int equityHolderId);
    }
}
