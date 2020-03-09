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
        IEnumerable<decimal> GetQualifiedEquityHolderIds(decimal companyId, decimal typeTemplateId, Partner partner = null);
    }
}
