using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Users;
using EM.Entities.Enums;
using EM.Entities.Helpers;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories.Validation
{
    public class EquityHolderValidationRepository : SessionInfoRepository, IEquityHolderValidationRepository
    {
        public EquityHolderValidationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        [Transaction]
        public bool Exists(int equityHolderID, int companyId)
        {
            return context.EMS_EQUITYHOLDERS.Any(x => x.EQUITYHOLDERID == equityHolderID && x.COMPANYID.HasValue && x.COMPANYID == companyId);
        }

        [Transaction]
        public bool IsUniqueTaxId(string taxId, int companyId, int equityHolderId)
        {
            var count = context.Database.SqlQuery<int>("select count(*) from ems_equityholder where companyid = :company and taxid = crypt(:taxid) and equityholderid != :equityHolderId", companyId, taxId, equityHolderId).FirstOrDefault();
            return count == 0;
        }

        [Transaction]
        public bool IsUniqueEquityholderCode(string equityholderCode, int companyId, int equityHolderId)
        {
            var count =
                context.EMS_EQUITYHOLDERS.Where(
                    x =>
                        x.EQUITYHOLDERCODE == equityholderCode && x.COMPANYID == companyId &&
                        x.EQUITYHOLDERID != equityHolderId).ToList().Count;
            return count == 0;
        }

        [Transaction]
        public bool IsTerminationDateBeforeCancellationDateForGrant(EquityHolder equityHolder)
        {
            var eqh = context.EMS_EQUITYHOLDERS.FirstOrDefault(a =>
                a.COMPANYID == equityHolder.CompanyId && a.EQUITYHOLDERID == equityHolder.Id &&
                a.EMS_EQUITYHOLDER_DATA.Any());

            var data = eqh?.EMS_EQUITYHOLDER_DATA.OrderBy(a => a.ASOFDATE).ToList()[eqh.EMS_EQUITYHOLDER_DATA.Count - 1];

            if (data != null && data.STATUSCODE.Equals("T")) return true;

            var awardResult = context.EMS_RS_AWARDS.Any(a =>
                a.COMPANYID == equityHolder.CompanyId && a.EQUITYHOLDERID == equityHolder.Id &&
                a.EMS_RS_AWARD_CANCELLATION.Any(c =>
                    c.CANCELLATIONDATE > equityHolder.EquityHolderCompanyInfo.TerminationDate));

            if (awardResult) return false;

            var optionResult = context.BS__EMS_OPTION_GRANTS.Any(a =>
                a.COMPANYID == equityHolder.CompanyId && a.EQUITYHOLDERID == equityHolder.Id &&
                a.EMS_OPTION_CANCELLATION.Any(c =>
                    c.TRANSACTIONDATE > equityHolder.EquityHolderCompanyInfo.TerminationDate));

            if (optionResult) return false;

            return true;
        }

        [Transaction]
        public bool IsTerminationDateBeforeRepurchaseDateForGrant(EquityHolder equityHolder)
        {
            var eqh = context.EMS_EQUITYHOLDERS.FirstOrDefault(a =>
                a.COMPANYID == equityHolder.CompanyId && a.EQUITYHOLDERID == equityHolder.Id &&
                a.EMS_EQUITYHOLDER_DATA.Any());

            var data = eqh?.EMS_EQUITYHOLDER_DATA.OrderBy(a => a.ASOFDATE).ToList()[eqh.EMS_EQUITYHOLDER_DATA.Count - 1];

            if (data != null && data.STATUSCODE.Equals("T")) return true;

            var awardResult = context.EMS_RS_AWARDS.Any(a =>
                a.COMPANYID == equityHolder.CompanyId && a.EQUITYHOLDERID == equityHolder.Id &&
                a.EMS_STOCK_REPURCHASE.Any(c =>
                    c.REPURCHASEDATE > equityHolder.EquityHolderCompanyInfo.TerminationDate));

            if (awardResult) return false;

            return true;
        }

        [Transaction]
        public bool IsTerminationDateBeforeEventDateForGrant(EquityHolder equityHolder)
        {
            var eqh = context.EMS_EQUITYHOLDERS.FirstOrDefault(a =>
                a.COMPANYID == equityHolder.CompanyId && a.EQUITYHOLDERID == equityHolder.Id &&
                a.EMS_EQUITYHOLDER_DATA.Any());

            var data = eqh?.EMS_EQUITYHOLDER_DATA.OrderBy(a => a.ASOFDATE).ToList()[eqh.EMS_EQUITYHOLDER_DATA.Count - 1];

            if (data != null && data.STATUSCODE.Equals("T")) return true;

            var translator = new EquityHolderEnumTranslator();

            var terminationType =
                translator.TranslateTerminationType(equityHolder.EquityHolderCompanyInfo.TerminationType);

            if (!terminationType.HasValue) return true;

            var eventResult = context.EMS_RS_TAXABLE_EVENTS.Any(a =>
                a.EMS_RS_AWARD.EQUITYHOLDERID == equityHolder.Id &&
                a.EVENTSCHEDULEDDATE > equityHolder.EquityHolderCompanyInfo.TerminationDate &&
                a.EMS_RS_AWARD.EMS_RS_AWARD_TERM_ACTION.Any(b =>
                    b.TERMINATIONTYPELOOKUPID == (int)terminationType && b.TERMINATIONACTION != "V"));

            if (eventResult) return false;

            return true;
        }

        [Transaction]
        public bool IsEquityHolderContactExists(int companyId, int equityHolderId)
        {
            return context.COMPANY_CONTACT
                .Any(x => x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId);
        }

        [Transaction]
        public bool IsValidJobTitle(int companyId, LookupValueDomain lookup)
        {
            return IsValidLookupIds(companyId, (int)LookupCategory.JobTitle, lookup.Id);
        }

        [Transaction]
        public bool IsValidDistributionGroups(int companyId, IEnumerable<LookupValueDomain> lookups)
        {
            var ids = lookups.Select(l => l.Id).ToArray();
            return IsValidLookupIds(companyId, (int)LookupCategory.DistributionGroup, ids);
        }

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

        [Transaction]
        public bool IsValidCompensationCurrencies(int companyId, List<CompensationEntry> compensationEntries)
        {
            var currencies = compensationEntries.Select(c => c.CompensationCurrency).ToArray();
            var companyCurrencies = context.BS__LOOKUP_VALUES
                .Where(x => x.COMPANYID == companyId
                         && x.LOOKUPCATEGORYID == (int)LookupCategory.CountryCurrency
                         && !string.IsNullOrEmpty(x.DESCRIPTION))
                .Select(c => c.DESCRIPTION)
                .ToList();

            return currencies.All(c => !string.IsNullOrWhiteSpace(c) && companyCurrencies.Any(x => ExtractCurrency(x).Equals(c)));
        }

        [Trace]
        private string ExtractCurrency(string description)
        {
            var parts = description.Split('|');
            if(parts.Length > 1 ) return parts[1].Trim();
            return string.Empty;
        }

        [Trace]
        private bool IsValidLookupIds(int companyId, int lookupCategory, params int[] lookupIds)
        {
            var entities = context.BS__LOOKUP_VALUES
                .Count(x => x.COMPANYID == companyId
                         && x.LOOKUPCATEGORYID == lookupCategory
                         && lookupIds.Contains((int)x.LOOKUPID));

            return entities == lookupIds.Length;
        }
    }
}
