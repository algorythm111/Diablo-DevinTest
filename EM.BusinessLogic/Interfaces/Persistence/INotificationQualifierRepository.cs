using EM.BusinessLogic.PartnerIntegration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface INotificationQualifierRepository
    {
        IEnumerable<(decimal EquityHolderId, decimal? TransactionId)> GetQualifiedEquityHolderIds(decimal companyId, decimal typeTemplateId, DateTime lastRun, Partner partner = null);
    }
}
