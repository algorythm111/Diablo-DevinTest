using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Features;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.Repositories
{
    public class FeatureRepository : SessionInfoRepository, IFeatureRepository
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<FeatureRepository>();

        public FeatureRepository(IOracleContext databaseContext)
            : base(databaseContext)
        { }

        [Transaction]
        public void EnableFeatureForCompany(FeatureCode featureCode, decimal companyId)
        {
            string featureCodeString = featureCode.ToString().ToUpper();
            EMS_FEATURE docManagementFeature = context.EMS_FEATURES.First(ef => ef.FEATURECODE.ToUpper() == featureCodeString);
            EMS_FEATURE_COMPANY companyFeature = docManagementFeature.EMS_FEATURE_COMPANY.FirstOrDefault(c => c.COMPANYID == companyId);

            if (companyFeature != null)
            {
                companyFeature.ENABLED = "Y";
                this.context.SaveChanges();
                return;
            }

            context.EMS_FEATURE_COMPANIES.Add(new EMS_FEATURE_COMPANY()
            {
                COMPANYID = companyId,
                EMS_FEATURE = docManagementFeature,
                ENABLED = "Y",
                FEATUREID = docManagementFeature.FEATUREID,
                FEATURECOMPANYID = context.GetSequence("SEQ_FEATURE_COMPANY").GetNextVal()
            });
            this.context.SaveChanges();
        }

        [Transaction]
        public IsFeatureEnabledResult IsFeatureEnabled(FeatureCode featureCode, decimal companyId)
        {
            var translator = new FeatureCodeEnumTranslator();
            return IsFeatureEnabled(translator.TranslateFeatureCode(featureCode), companyId);
        }

        [Transaction]
        public IsFeatureEnabledResult IsFeatureEnabled(string featureCode, decimal companyId)
        {
            if (string.IsNullOrWhiteSpace(featureCode))
            {
                throw new ArgumentException("Argument is null or white space", nameof(featureCode));
            }

            var featurePredicate = PredicateBuilder
                .True<EMS_FEATURE>()
                .And(x => x.FEATURECODE.ToUpper() == featureCode.ToUpper());
            return IsFeatureEnabled(featurePredicate, companyId, featureCode);
        }

        [Transaction]
        public IsFeatureEnabledResult IsFeatureEnabled(int featureId, decimal companyId)
        {
            return IsFeatureEnabled((decimal)featureId, companyId);
        }

        [Transaction]
        public IsFeatureEnabledResult IsFeatureEnabled(decimal featureId, decimal companyId)
        {
            var featurePredicate = PredicateBuilder
                .True<EMS_FEATURE>()
                .And(x => x.FEATUREID == featureId);
            return IsFeatureEnabled(featurePredicate, companyId, featureId.ToString());
        }

        [Transaction]
        public IList<IsFeatureEnabledResult> GetEnabledFeatures(int companyId)
        {
            // TODO consider optimization: select by one query
            return Enum.GetValues(typeof(FeatureCode))
                .OfType<FeatureCode>()
                .Select(x => IsFeatureEnabled(x, companyId))
                .Where(x => x.Enabled)
                .ToList();
        }

        [Transaction]
        public bool IsNotificationAutomationEnabled(decimal entityCompanyId)
        {
            var isOnboardingEnabled = IsFeatureEnabled(FeatureCode.Onboarding, entityCompanyId).Enabled;
            var isLongSharesEnabled = IsFeatureEnabled(FeatureCode.LongShares, entityCompanyId).Enabled;
            var isDocumentManagementEnabled = IsFeatureEnabled(FeatureCode.DocumentManagement, entityCompanyId).Enabled;
            var pleclearanceEnabled = IsFeatureEnabled(FeatureCode.EnablePreClearance, entityCompanyId).Enabled;

            return isOnboardingEnabled || isLongSharesEnabled || isDocumentManagementEnabled || pleclearanceEnabled;
        }

        /// <inheritdoc/>
        [Transaction]
        public bool IsMultiCurrencyEnabled(int companyId)
        {
            string featureCode = new FeatureCodeEnumTranslator()
                .TranslateFeatureCode(FeatureCode.EnableForeignExchangeRate).ToUpper();
            return context.BS__EMS_COMPANIES.Any(
                c => c.COMPANYID == companyId
                     && c.ALLOWMULTICURRENCY == "Y"
                     && c.EMS_COMPANY_CURRENCIES.Any()
                     && c.EMS_FEATURE_COMPANY.Any(
                         f => f.EMS_FEATURE.FEATURECODE.ToUpper() == featureCode
                              && f.ENABLED.ToUpper() == "Y"));
        }

        [Trace]
        private IsFeatureEnabledResult IsFeatureEnabled(Expression<Func<EMS_FEATURE, bool>> featurePredicate,
            decimal companyId, string featureId)
        {
            EMS_FEATURE entity = context.EMS_FEATURES
                .AsExpandable()
                .Include(f => f.EMS_FEATURE_PARTNER.Select(p => p.EMS_FEATURE_PARTNER_ISSUER))
                .Include(f => f.EMS_FEATURE_COMPANY)
                .Where(featurePredicate)
                .FirstOrDefault();

            if (entity == null)
            {
                log.Warning("Feature code {FeatureCode} does not exist for company {CompanyId}", featureId, companyId);
                return new IsFeatureEnabledResult();
            }

            var translator = new FeatureCodeEnumTranslator();
            var code = translator.TranslateFeatureCode(entity.FEATURECODE);
            var mappedFeature = new Feature
            {
                Code = code,
                Description = entity.DESCRIPTION,
                Id = entity.FEATUREID.ToInt(),
                RequiresDedicatedFixBroker = (code == FeatureCode.LongShares || code == FeatureCode.Onboarding)
            };

            if (entity.EMS_FEATURE_PARTNER.Any())
            {
                var partnerIds = entity.EMS_FEATURE_PARTNER
                    .Where(x => "Y".Equals(x.ENABLED, StringComparison.InvariantCultureIgnoreCase)
                        && x.EMS_FEATURE_PARTNER_ISSUER
                            .Any(y => y.COMPANYID == companyId
                                && "Y".Equals(y.ENABLED, StringComparison.InvariantCultureIgnoreCase)))
                    .Select(x => x.PARTNERID.ToInt())
                    .ToList();
                return new IsFeatureEnabledResult(mappedFeature, partnerIds.Count > 0, true, partnerIds);
            }

            var companyFeature = entity.EMS_FEATURE_COMPANY
                .FirstOrDefault(x => x.COMPANYID == companyId
                                     && "Y".Equals(x.ENABLED, StringComparison.InvariantCultureIgnoreCase));
            return new IsFeatureEnabledResult(mappedFeature, companyFeature != null, false, null);
        }
    }
}
