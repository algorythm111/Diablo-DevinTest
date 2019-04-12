using System.Collections.Generic;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPEnrollmentRepository
    {
        List<ESPPEmployeeEnrollmentShallow> GetESPPEnrollments(int companyId, int equityHolderId);
        List<ESPPEnrollment> GetESPPEnrollmentsByEquityHolderId(int companyId, int equityHolderId);
    }
}
