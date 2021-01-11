using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;
using EM.DTO.Users;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Features
{
    public class DocumentManagementFeature : BaseFeature
    {
        private static readonly List<UserProfileFeatures> supportedUserProfileFeatures = new List<UserProfileFeatures>() {
            UserProfileFeatures.ExerciseAgreementTypeSelection,
            UserProfileFeatures.PlanExercisePackageForTransaction,
        };

        private readonly IFeatureRepository _featureRepository;
        private readonly IFeatureFilterRepository _featureFilterRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;

        public DocumentManagementFeature(IFeatureRepository featureRepository,
            IFeatureFilterRepository featureFilterRepository,
            ISchemaPropertiesRepository schemaPropertiesRepository)
            : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
            _featureFilterRepository = featureFilterRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
        }

        [Transaction]
        public override IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IEnumerable<LookupCategoryDomain> categories)
        {
            if (this.IsFeatureEnabled(companyId).enabled)
            {
                return categories;
            }
            return base.FilterLookupTableCategories(FeatureFilterKey.DocumentManagementLookupTable, categories);
        }

        [Transaction]
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus)
        {
            if (this.IsFeatureEnabled(companyId).enabled)
            {
                return base.FilterAccessibleMenus(FeatureFilterKey.DocumentManagementAccessibleMenusReplaced, accessibleMenus);
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.DocumentManagementAccessibleMenus, accessibleMenus);
        }

        [Transaction]
        public override IEnumerable<NotificationConfiguration> FilterNotifications(decimal companyId, IEnumerable<NotificationConfiguration> notificationConfigurations)
        {
            var (enabled, result) = this.IsFeatureEnabled(companyId);
            if (!enabled)
            {
                var featureNotificationTypeIds = _featureFilterRepository.GetFeatureNotificationTypeIds(result.Feature.Id);
                return notificationConfigurations
                    .Where(x => !featureNotificationTypeIds.Contains(x.TypeId));
            }
            return base.FilterNotifications(companyId, notificationConfigurations);
        }

        [Transaction]
        public override IEnumerable<UserProfileFeatures> FilterUserProfileFeatures(decimal companyId, IEnumerable<UserProfileFeatures> userProfileFeatures)
        {
            if (!this.IsFeatureEnabled(companyId).enabled)
            {
                userProfileFeatures = userProfileFeatures.Except(supportedUserProfileFeatures);
            }

            return base.FilterUserProfileFeatures(companyId, userProfileFeatures);
        }

        [Trace]
        private (bool enabled, IsFeatureEnabledResult result) IsFeatureEnabled(decimal companyId)
        {
            bool privateMarketFeature = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", "OFF") == "ON";
            IsFeatureEnabledResult documentManagementEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId);
            return (privateMarketFeature && documentManagementEnabled.Enabled, documentManagementEnabled);
        }
    }
}
