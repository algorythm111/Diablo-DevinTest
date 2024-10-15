using System;
using System.Linq;
using System.Linq.Expressions;
using EM.BusinessLogic.Features.Enums;
using EM.Entities.Companies;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Features;
using EM.Entities.Helpers;
using Datadog.Trace.Annotations;

namespace EM.Entities.DataAccess
{
    public class FeatureDal : IFeatureDal
    {
        private readonly FeatureCodeEnumTranslator _featureCodeEnumTranslator;
        private readonly IOracleContext _oracleContext;

        public FeatureDal(FeatureCodeEnumTranslator featureCodeEnumTranslator, IOracleContext oracleContext)
        {
            _featureCodeEnumTranslator = featureCodeEnumTranslator;
            _oracleContext = oracleContext;
        }

        [Trace]
        public IQueryable<EMS_FEATURE> GetFeature(FeatureCode featureCode)
        {
            string docManagementFeatureName = _featureCodeEnumTranslator.TranslateFeatureCode(featureCode);
            IQueryable<Features.EMS_FEATURE> docManagementFeature = _oracleContext.EMS_FEATURES.Where(x1 => x1.FEATURECODE.ToUpper() == docManagementFeatureName.ToUpper());
            return docManagementFeature;
        }

        [Trace]
        public static Expression<Func<BS__EMS_COMPANY, bool>> IsCompanyFeatureEnabledSelector(FeatureCode featureCode)
        {
            string featureCodeInUppercase = new FeatureCodeEnumTranslator().TranslateFeatureCode(featureCode).ToUpper();

            return c => c.EMS_FEATURE_COMPANY.Any(
                         f => f.EMS_FEATURE.FEATURECODE.ToUpper() == featureCodeInUppercase
                           && f.ENABLED.ToUpper() == "Y");
        }
    }
}
