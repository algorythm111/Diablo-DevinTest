using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Features;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using System;
using System.Data;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class FeatureRepository : SessionInfoRepository, IFeatureRepository
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public FeatureRepository(IOracleContext databaseContext) 
            : base(databaseContext)
        {
        }

        public IsFeatureEnabledResult IsFeatureEnabled(FeatureCode featureCode, int companyId)
        {
            var translator = new FeatureCodeEnumTranslator();
            return IsFeatureEnabled(translator.TranslateFeatureCode(featureCode), companyId);
        }

        public IsFeatureEnabledResult IsFeatureEnabled(string featureCode, int companyId)
        {
            if (string.IsNullOrWhiteSpace(featureCode))
            {
                throw new ArgumentException("Argument is null or white space", nameof(featureCode));
            }

            EMS_FEATURE entity = context.EMS_FEATURES.FirstOrDefault(x => x.FEATURECODE.ToUpper() == featureCode.ToUpper());

            if (entity == null)
            {
                throw new InvalidOperationException($"Feature not found (Feature Code: {featureCode}).");
            }
            else
            {
                return IsFeatureEnabled(entity.FEATUREID, companyId);
            }
        }

        public IsFeatureEnabledResult IsFeatureEnabled(int featureId, int companyId)
        {
            return IsFeatureEnabled((decimal)featureId, companyId);
        }

        public IsFeatureEnabledResult IsFeatureEnabled(decimal featureId, int companyId)
        {
            var entity = context.EMS_FEATURES.FirstOrDefault(x => x.FEATUREID == featureId);
            if (entity == null)
            {
                throw new InvalidOperationException($"Feature not found (Feature ID: {featureId}).");
            }
            if (entity.EMS_FEATURE_PARTNER.Any(x => x.FEATUREID == featureId))
            {
                var partnerIds = entity.EMS_FEATURE_PARTNER.Where(x => x.FEATUREID == featureId
                    && x.ENABLED != null
                    && x.ENABLED.Equals("Y", StringComparison.InvariantCultureIgnoreCase)
                    && x.EMS_FEATURE_PARTNER_ISSUER.Any(y => y.COMPANYID == companyId && y.ENABLED != null
                        && y.ENABLED.Equals("Y", StringComparison.InvariantCultureIgnoreCase))).Select(x => x.PARTNERID.ToInt()).ToList();
                return new IsFeatureEnabledResult(MapFeature(entity), partnerIds != null && partnerIds.Count > 0, true, partnerIds);
            }
            else
            {
                var companyFeature = entity.EMS_FEATURE_COMPANY.FirstOrDefault(x => x.COMPANYID == companyId
                    && x.ENABLED != null
                    && x.ENABLED.Equals("Y", StringComparison.InvariantCultureIgnoreCase));
                return new IsFeatureEnabledResult(MapFeature(entity), companyFeature != null);
            }
        }

        private Feature MapFeature(EMS_FEATURE entity)
        {
            var feature = new Feature();
            if (entity != null)
            {
                var translator = new FeatureCodeEnumTranslator();
                feature.Code = translator.TranslateFeatureCode(entity.FEATURECODE);
                feature.Description = entity.DESCRIPTION;
                feature.Id = entity.FEATUREID.ToInt();
            }
            return feature;
        }
    }
}
