using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications.Enums;
using EM.Entities.Helpers;
using System.Collections.Generic;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class FeatureFilterRepository : IFeatureFilterRepository
    {
        private readonly IOracleContext _oracleContext;
        private readonly FeatureFilterKeyEnumTranslator _featureFilterKeyEnumTranslator;

        public FeatureFilterRepository(IOracleContext oracleContext, FeatureFilterKeyEnumTranslator featureFilterKeyEnumTranslator)
        {
            _oracleContext = oracleContext;
            _featureFilterKeyEnumTranslator = featureFilterKeyEnumTranslator;
        }

        [Transaction]
        public List<string> GetFilteredLookupTableCategories(FeatureFilterKey featureFilterKey)
        {
            string filter = _featureFilterKeyEnumTranslator.GetName(featureFilterKey);
            return _oracleContext.FEATURE_FILTERS.Where(f => f.KEY == filter)
                .Join(_oracleContext.BS__LOOKUP_CATEGORIES,
                    f => f.REFERENCEID,
                    l => l.LOOKUPCATEGORYID,
                    (f, l) => l.LOOKUPCATEGORY)
                .ToList();
        }

        [Transaction]
        public List<string> GetFilteredAccessibleMenus(FeatureFilterKey featureFilterKey)
        {
            string filter = _featureFilterKeyEnumTranslator.GetName(featureFilterKey);
            return _oracleContext.FEATURE_FILTERS.Where(f => f.KEY == filter)
                .Join(_oracleContext.EMS_VIEW_ROUTE_SECURITY,
                    f => f.REFERENCEID,
                    s => s.ROUTEID,
                    (f, s) => s.ROUTE)
                .ToList();
        }

        [Transaction]
        public List<decimal> GetFeatureNotificationTypeIds(decimal featureId)
        {
            return _oracleContext.NOTIFICATION_GROUPS
                .Where(x => x.NotificationGroupType == NotificationGroupType.Feature && x.ENTITYID == featureId)
                .SelectMany(x => x.NOTIFICATION_TYPE_GROUPS)
                .Select(x => x.TYPEID)
                .ToList();
        }
    }
}
