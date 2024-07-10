using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Notifications;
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
        private readonly IDocumentManagementNotificationRepository _documentManagementNotificationRepository;

        public DocumentManagementFeature(IFeatureRepository featureRepository,
            IFeatureFilterRepository featureFilterRepository,
            ISchemaPropertiesRepository schemaPropertiesRepository,
            IDocumentManagementNotificationRepository documentManagementNotificationRepository)
            : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
            _featureFilterRepository = featureFilterRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
            _documentManagementNotificationRepository = documentManagementNotificationRepository;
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
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (this.IsFeatureEnabled(feaCodes))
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
        public override IEnumerable<UserProfileFeatures> FilterUserProfileFeatures(decimal companyId, IEnumerable<UserProfileFeatures> userProfileFeatures, List<FeatureCode> feaCodes)
        {
            if (!this.IsFeatureEnabled(feaCodes))
            {
                userProfileFeatures = userProfileFeatures.Except(supportedUserProfileFeatures);
            }

            return base.FilterUserProfileFeatures(companyId, userProfileFeatures, feaCodes);
        }

        [Transaction]
        public override void HandleNotificationWebhook(INotificationWebHookBodyReader bodyReader)
        {
            _documentManagementNotificationRepository.HandleNotificationWebhook(bodyReader);
            base.HandleNotificationWebhook(bodyReader);
        }

        [Trace]
        private (bool enabled, IsFeatureEnabledResult result) IsFeatureEnabled(decimal companyId)
        {
            bool privateMarketFeature = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", "OFF") == "ON";
            IsFeatureEnabledResult documentManagementEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId);
            return (privateMarketFeature && documentManagementEnabled.Enabled, documentManagementEnabled);
        }

        [Trace]
        private bool IsFeatureEnabled(List<FeatureCode> feaCodes)
        {
            bool privateMarketFeature = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", "OFF") == "ON";
            return privateMarketFeature && feaCodes.Contains(FeatureCode.DocumentManagement);
        }
    }
}
