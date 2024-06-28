using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Lookup;
using EM.Entities.Enums;
using EM.Entities.Helpers;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Entities.Repositories.Validation
{
    public class EquityHolderValidationRepository : SessionInfoRepository, IEquityHolderValidationRepository
    {
        IFeatureRepository _featureRepository;
        public EquityHolderValidationRepository(IOracleContext dbContext, IFeatureRepository featureRepository) : base(dbContext)
        {
            _featureRepository = featureRepository;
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
            return _featureRepository.IsMulticurrencyEnabled(companyId);
        }

        [Transaction]
        public bool IsValidCompensationCurrencies(int equityHolderId, int companyId, List<CompensationEntry> compensationEntries)
        {
            if (compensationEntries is null) throw new ArgumentNullException(nameof(compensationEntries));

            var compensationCurrencies = compensationEntries
                .Select(x => x.CompensationCurrency)
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct();

            if (!compensationCurrencies.Any()) return true;

            var companyCurrencies = context.EMS_COMPANY_CURRENCIES
                .Where(x => x.COMPANYID == companyId)
                .Select(c => c.ISOCURRENCYSYMBOL)
                .Distinct()
                .ToList();

            return !compensationCurrencies.Except(companyCurrencies).Any();
        }

        /// <inheritdoc cref="IEquityHolderValidationRepository.IsTrackedEntity"/>
        [Transaction]
        public bool IsTrackedEntity(decimal attributeId)
        {
            var participantAttribute = context.EMS_PARTICIPANT_ATTRIBUTE.Find(attributeId);
            return participantAttribute?.ISTRACKED.Equals("Y", StringComparison.OrdinalIgnoreCase) ?? false;
        }

        [Transaction]
        public bool IsValueAvailableForSameDate(decimal attributeId, DateTime? asOfDate, decimal equityHolderId, string value)
        {
            var res = context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.FirstOrDefault(x => x.PARTICIPANTATTRIBUTEID == attributeId && x.EQUITYHOLDERID == equityHolderId);
            if (res != null && ((res.ASOFDATE == asOfDate && res.PARTICIPANTATTRIBUTEVALUE.ToUpper() != value.ToUpper()) || res.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.Any(y => y.ASOFDATE == asOfDate && y.PARTICIPANTATTRIBUTEVALUE.ToUpper() != value.ToUpper()) || res.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA.Any(y => y.ASOFDATE == asOfDate && y.PARTICIPANTATTRIBUTEVALUE.ToUpper() != value.ToUpper())))
                return true;
            return false;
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
