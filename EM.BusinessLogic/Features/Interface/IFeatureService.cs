using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Lookup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Features.Interface
{
    public interface IFeatureService
    {
        IList<LookupCategoryDomain> FilterLookupTableCategories(int companyID, IList<LookupCategoryDomain> categories);
        List<string> FilterAccessibleMenus(int id, List<string> accessibleMenus);
        List<NotificationConfiguration> FilterNotifications(decimal companyId, IEnumerable<NotificationConfiguration> notificationConfigurations);
    }
}
