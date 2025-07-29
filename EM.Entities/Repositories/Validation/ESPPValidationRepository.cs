using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Entities.ESPP;
using EM.Entities.Helpers;
using LinqKit;
using EM.BusinessLogic.ESPP.Enums;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;

namespace EM.Entities.Repositories.Validation
{
    public class ESPPValidationRepository : SessionInfoRepository, IESPPValidationRepository
    {
        private readonly ReverseLookup _reverseLookup;
        private readonly IFeatureRepository _featureRepo;
        public ESPPValidationRepository(IOracleContext dbContext, IFeatureRepository featureRepo) : base(dbContext)
        {
            _reverseLookup = new ReverseLookup(dbContext);
            _featureRepo = featureRepo ?? throw new ArgumentNullException(nameof(featureRepo));
        }

        [Trace]
        public bool IsValidOfferingPeriodBeginDate(DateTime beginDate, int planId)
        {
            var planEffectiveDate =
                context.ESPP_PLANS.Where(x => x.ESPPPLANID == planId).Select(x => x.EFFECTIVEDATE).FirstOrDefault();
            return beginDate >= planEffectiveDate;
        }

        [Trace]
        public bool IsOfferingPeriodUniqueUnderPlan(int planId, string offeringPeriodNumber, int offeringPeriodId)
        {
            var offeringPeriodNumbers =
                context.ESPP_OFFERING_PERIODS.Where(x => x.ESPPPLANID == planId && x.OFFERINGPERIODID != offeringPeriodId)
                    .Select(x => x.OFFERINGPERIODNUM)
                    .ToList();
            return !offeringPeriodNumbers.Contains(offeringPeriodNumber);
        }

        [Trace]
        public bool IsEnrollmentNumberUnique(int? enrollmentPeriodId, decimal enrollmentNumber, int companyId)
        {
            var enrollmentPeriod =
                context.ESPP_ENROLLMENT_PERIODS.FirstOrDefault(x => x.COMPANYID == companyId && x.ENROLLMENTNUMBER == enrollmentNumber && x.ENROLLMENTPERIODID != enrollmentPeriodId);
            return enrollmentPeriod == null;
        }

        [Trace]
        public bool IsCloseDateValid(int offeringPeriodId, DateTime endDate, int? purchasePeriodId)
        {
            var predicate = PredicateBuilder.True<ESPP_PURCHASE_PERIOD>();
            predicate = predicate.And(x => x.OFFERINGPERIODID == offeringPeriodId && x.PERIODENDDATE == endDate.Date);
            if (purchasePeriodId > 0)
                predicate = predicate.And(x => x.PURCHASEPERIODID == purchasePeriodId);
            var enrollmentPeriod =
                context.ESPP_PURCHASE_PERIODS.AsExpandable().Where(predicate).FirstOrDefault();
            return enrollmentPeriod == null;
        }

        [Trace]
        public bool isAnotherActiveEnrollmentPeriodPresent(int offeringPeriodId, DateTime enrollmentPeriodOpenDate, DateTime enrollmentPeriodCloseDate, int? enrollmentPeriodId)
        {
            if (enrollmentPeriodId == null)
            {
                var enrollmentPeriodBegin =
                context.ESPP_ENROLLMENT_PERIODS.FirstOrDefault(x => x.OFFERINGPERIODID == offeringPeriodId && x.ENROLLMENTBEGINDATE <= enrollmentPeriodOpenDate && enrollmentPeriodOpenDate <= x.ENROLLMENTENDDATE);
                var enrollmentPeriodEnd =
                   context.ESPP_ENROLLMENT_PERIODS.FirstOrDefault(x => x.OFFERINGPERIODID == offeringPeriodId && x.ENROLLMENTBEGINDATE <= enrollmentPeriodCloseDate && enrollmentPeriodCloseDate <= x.ENROLLMENTENDDATE);

                return enrollmentPeriodBegin == null && enrollmentPeriodEnd == null;
            }
            else
            {
                return true;
            }
            
        }

        [Trace]
        public bool IsPlanNumberUnique(int planNumber, int securityId, int planId)
        {
            var plan = context.ESPP_PLANS.FirstOrDefault(x => x.ESPPPLANNUM == planNumber && x.SECURITYID == securityId && x.ESPPPLANID != planId);
            return plan == null;
        }

        [Trace]
        public bool IsDispositionNumberUnique(string dispNumber, int eqhId, int dispId)
        {
            var disp = context.ESPP_DISPOSITIONS.FirstOrDefault(x => x.DISPOSITIONNUMBER == dispNumber && x.EQUITYHOLDERID == eqhId && x.DISPOSITIONID != dispId);
            return disp == null;
        }

        [Trace]
        public bool IsVolatilityRateUnique(int securityId, DateTime volatilityDate, int planId, int opId, int ppId)
        {
            var predicate = PredicateBuilder.True<ESPP_VOLATILITY_RATE>();
            predicate = predicate.And(x => x.SECURITYID == securityId && x.VOLATILITYDATE == volatilityDate);
            if (planId != 0)
                predicate = predicate.And(x => x.ESPPPLANID == planId);
            if (opId != 0)
                predicate = predicate.And(x => x.OFFERINGPERIODID == opId);
            if (ppId != 0)
                predicate = predicate.And(x => x.PURCHASEPERIODID == ppId);
            var entity =
                context.ESPP_VOLATILITY_RATES.AsExpandable().Where(predicate).FirstOrDefault();
            return entity == null;
        }

        [Trace]
        public bool IsPayrollDataUnique(int equityholderId,DateTime asOfDate)
        {
            var predicate = PredicateBuilder.True<ESPP_EQUITYHOLDER_PAYROLL_DATA>();
            predicate = predicate.And(x => x.EQUITYHOLDERID == equityholderId && x.ASOFDATE == asOfDate);
            var entity =
                context.ESPP_EQUITYHOLDER_PAYROLL_DATA.AsExpandable().Where(predicate).FirstOrDefault();
            return entity == null;
        }

        [Trace]
        public bool IsForfeitureExpPercentUnique(DateTime asofdate, int companyId, int experiencegroupId, int ppmonths)
        {
            var predicate = PredicateBuilder.True<ESPP_FORFEITURE_EXP_PERCENTAGE>();
            predicate = predicate.And(x => x.ASOFDATE == asofdate && x.COMPANYID == companyId);
            //int experiencegroupId = _reverseLookup.LookupUsingValue(experiencegroup, EM.Entities.Enums.LookupCategory.ExperienceGroup, true, companyId).Select(x => x.LOOKUPID).FirstOrDefault().ToInt();

            if (experiencegroupId == 0)
            {
                predicate = predicate.And(x => x.ALLEXPERIENCEGROUPS == "Y");
            }
            else
            {
                predicate = predicate.And(x => x.EXPERIENCEGROUPID == experiencegroupId);
            }
            if (ppmonths == 0)
            {
                predicate = predicate.And(x => x.ALLPPMONTHS == "Y");
            }
            else
            {
                predicate = predicate.And(x => x.PPMONTHS == ppmonths);

            }
            var entity = context.ESPP_FORFEITURE_EXP_PERCENTAGES.AsExpandable().Where(predicate).FirstOrDefault();
            return entity ==null;

        }

        [Trace]
        public bool IsNotDuplicateEnrollment(int equityholderId, int offeringPeriodId, DateTime enrollmentDate)
        {
            return
                context.ESPP_EMPLOYEE_ENROLLMENTS.Where(
                    x =>
                        x.EQUITYHOLDERID == equityholderId && x.OFFERINGPERIODID == offeringPeriodId &&
                        x.ASOFDATE == enrollmentDate).ToList().Count == 0;
        }

        [Trace]
        public bool IsNoActiveEnrollment(int equityholderId, int offeringPeriodId )
        {
            return
                context.ESPP_EMPLOYEE_ENROLLMENTS.Where(
                    x =>
                        x.EQUITYHOLDERID == equityholderId && x.OFFERINGPERIODID == offeringPeriodId &&
                        x.WITHDRAWDATE == null).ToList().Count == 0;
        }

        [Trace]
        public bool IsNotOverSingleContributionLimit(int offeringPeriodId, decimal ElectionAmount)
        {
            var contributionLimit =
                context.ESPP_OFFERING_PERIODS.Where(x => x.OFFERINGPERIODID == offeringPeriodId)
                    .Select(x => x.SINGLECONTRIBUTIONLIMIT)
                    .First();
            return !contributionLimit.HasValue || contributionLimit >= ElectionAmount;
        }

        [Trace]
        public bool IsContributionDateWithinPurchasePeriod(DateTime contributionDate, int purchasePeriodId)
        {
            var purchasePeriod =
                context.ESPP_PURCHASE_PERIODS.FirstOrDefault(x => x.PURCHASEPERIODID == purchasePeriodId);
            return purchasePeriod != null && (purchasePeriod.PERIODBEGINDATE <= contributionDate &&
                                              purchasePeriod.PERIODENDDATE >= contributionDate);
        }

        [Trace]
        public bool HasContributionBeenUsedToPurchase(int purchasePeriodId, int equityHolderId)
        {
            var goodTransactionCode = new List<string> {"PURCHASE", "REFUND"};
            var entities = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(
                x =>
                    x.PURCHASEPERIODID == purchasePeriodId && x.EQUITYHOLDERID == equityHolderId &&
                    goodTransactionCode.Contains(x.TRANSACTIONTYPECODE)).ToList();
            return entities.Count > 0;
        }

        [Trace]
        public bool IsContributiongreaterthanSingleContributionLimit(decimal contributionAmount, int purchasePeriodId)
        {
            var purchasePeriod =
                context.ESPP_PURCHASE_PERIODS.FirstOrDefault(x => x.PURCHASEPERIODID == purchasePeriodId);
            var singleContributionLimit = purchasePeriod.ESPP_OFFERING_PERIOD.SINGLECONTRIBUTIONLIMIT == null
                ? purchasePeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.SINGLECONTRIBUTIONLIMIT
                : purchasePeriod.ESPP_OFFERING_PERIOD.SINGLECONTRIBUTIONLIMIT;
            if (singleContributionLimit == null)
                return false;
            else
                return  contributionAmount > singleContributionLimit;
        }

        [Trace]
        public bool IsValidElectionDate(int offeringPeriodId, int? enrollmentPeriodId, DateTime electionDate)
        {
            ReadyState();

            var offeringPeriod = context.ESPP_OFFERING_PERIODS.FirstOrDefault(x => x.OFFERINGPERIODID==offeringPeriodId);
            var enrollmentPeriod = context.ESPP_ENROLLMENT_PERIODS.FirstOrDefault(x => x.ENROLLMENTPERIODID == enrollmentPeriodId);
            if (enrollmentPeriod == null)
                return false;

            if (enrollmentPeriod.ENROLLMENTBEGINDATE <= electionDate &&electionDate <= enrollmentPeriod.ENROLLMENTENDDATE)
            {
                return true;
            }
            else
            {
                if (offeringPeriod.OFFERINGBEGINDATE <= electionDate && electionDate <= offeringPeriod.OFFERINGENDDATE)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        [Trace]
        public bool IsPurchaseonLastDateOfOP(int offeringPeriodId,DateTime electionDate)
        {
            var offeringPeriod = context.ESPP_OFFERING_PERIODS.FirstOrDefault(x => x.OFFERINGPERIODID == offeringPeriodId);
            if (offeringPeriod.OFFERINGENDDATE == electionDate)
            {
                var purchaseperiod = context.ESPP_PURCHASE_PERIODS.FirstOrDefault(x => x.OFFERINGPERIODID == offeringPeriodId &&
                                                                    x.PERIODBEGINDATE <= electionDate && electionDate <= x.PERIODENDDATE);
                if(purchaseperiod == null)
                {
                    return false;
                }
                else
                {
                    var purchase = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(x => x.PURCHASEPERIODID == purchaseperiod.PURCHASEPERIODID
                                                                            && x.TRANSACTIONTYPECODE == "PURCHASE").Count();
                    if (purchase >0 )
                        return true;
                    else
                        return false; 
                }
            }
            else
            {
                return false;
            }
        }

        [Trace]
        public bool IsElectiongreaterthanOPorPlanSetting(decimal? Election, ElectionContributionMethod electiontype, int? enrollmentPeriodId)
        {
            var enrollmentPeriod =
                context.ESPP_ENROLLMENT_PERIODS.FirstOrDefault(x => x.ENROLLMENTPERIODID == enrollmentPeriodId);
            if (enrollmentPeriod == null)
                return false;

            var minElection = Election;
            var maxElection = Election;
            if( electiontype == ElectionContributionMethod.Percentage)
            {
                if (enrollmentPeriod.ESPP_OFFERING_PERIOD.ALLOW_PERCENT_CONTRIB == "Y")
                {
                    minElection = enrollmentPeriod.ESPP_OFFERING_PERIOD.PERCENT_CONTRIB_MIN == null ? minElection : enrollmentPeriod.ESPP_OFFERING_PERIOD.PERCENT_CONTRIB_MIN;
                    maxElection = enrollmentPeriod.ESPP_OFFERING_PERIOD.PERCENT_CONTRIB_MAX == null ? maxElection : enrollmentPeriod.ESPP_OFFERING_PERIOD.PERCENT_CONTRIB_MAX;
                }
                else
                {
                    if (enrollmentPeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.ALLOW_PERCENT_CONTRIB == "Y")
                    {
                        minElection = enrollmentPeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.PERCENT_CONTRIB_MIN == null ? minElection : enrollmentPeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.PERCENT_CONTRIB_MIN;
                        maxElection = enrollmentPeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.PERCENT_CONTRIB_MAX == null ? maxElection : enrollmentPeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.PERCENT_CONTRIB_MAX;
                    }
                }
            }
            else if (electiontype == ElectionContributionMethod.Dollar)
            {
                if (enrollmentPeriod.ESPP_OFFERING_PERIOD.ALLOW_AMOUNT_CONTRIB == "Y")
                {
                    minElection = enrollmentPeriod.ESPP_OFFERING_PERIOD.AMOUNT_CONTRIB_MIN == null ? minElection : enrollmentPeriod.ESPP_OFFERING_PERIOD.AMOUNT_CONTRIB_MIN;
                    maxElection = enrollmentPeriod.ESPP_OFFERING_PERIOD.AMOUNT_CONTRIB_MAX == null ? maxElection : enrollmentPeriod.ESPP_OFFERING_PERIOD.AMOUNT_CONTRIB_MAX;
                }
                else
                {
                    if (enrollmentPeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.ALLOW_AMOUNT_CONTRIB == "Y")
                    {
                        minElection = enrollmentPeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.AMOUNT_CONTRIB_MIN == null ? minElection : enrollmentPeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.AMOUNT_CONTRIB_MIN;
                        maxElection = enrollmentPeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.AMOUNT_CONTRIB_MAX == null ? maxElection : enrollmentPeriod.ESPP_OFFERING_PERIOD.ESPP_PLAN.AMOUNT_CONTRIB_MAX;
                    }
                }
            }
            if (Election >= minElection && Election <= maxElection)
                return false;
            else
                return true;
        }

        [Trace]
        public bool IsUnqiueForEligibilityForNew(string equitHolderCode, decimal? enrollmentNumber, int companyId)
        {
            var entity =
                context.ESPP_ELIGIBILITIES.FirstOrDefault(x => x.EQUITYHOLDERCODE == equitHolderCode && x.ENROLLMENTNUMBER == enrollmentNumber &&
                        x.COMPANYID == companyId);
            return entity == null;
        }

        [Trace]
        public bool IsUnqiueForEligibilityForUpdate(string equitHolderCode, decimal? enrollmentNumber, int companyId, int eligibilityId)
        {
            var entity =
                context.ESPP_ELIGIBILITIES.FirstOrDefault(x => x.EQUITYHOLDERCODE == equitHolderCode && x.ENROLLMENTNUMBER == enrollmentNumber &&
                        x.COMPANYID == companyId && x.ELIGIBILITYID != eligibilityId);
            return entity == null;
        }

        [Trace]
        public bool IsAuthenticationFieldValid(int authenticationFieldNumber, int companyId,string val)
        {
            var entity = context.EMS_COMPANY_AUTH.FirstOrDefault(x => x.COMPANYID == companyId);
            bool result = true;
            string authfieldLabel = null;
            string authfieldDataType = "";
            string authfieldFormat = "";

            if (entity == null)
                return true;
            else
            {
                switch (authenticationFieldNumber)
                {
                    case 1: authfieldLabel = entity.AUTH1LABEL; authfieldDataType = entity.AUTH1DATATYPE; authfieldFormat = entity.AUTH1DATAFORMAT; break;
                    case 2: authfieldLabel = entity.AUTH2LABEL; authfieldDataType = entity.AUTH2DATATYPE; authfieldFormat = entity.AUTH2DATAFORMAT; break;
                    case 3: authfieldLabel = entity.AUTH3LABEL; authfieldDataType = entity.AUTH3DATATYPE; authfieldFormat = entity.AUTH3DATAFORMAT; break;
                    case 4: authfieldLabel = entity.AUTH4LABEL; authfieldDataType = entity.AUTH4DATATYPE; authfieldFormat = entity.AUTH4DATAFORMAT; break;
                }

                if (authfieldLabel == null)
                {
                    return true;
                }
                else
                {
                    switch (authfieldDataType.ToLower())
                    {
                        case "text": result = true; break;
                        case "number":
                            long no = 0;
                            if (Int64.TryParse(val, out no))
                                result = true;
                            else
                                result = false;
                            break;
                        case "date":
                            DateTime dt;
                            if (DateTime.TryParseExact(val, authfieldFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt))
                                result = true;
                            else
                                result = false;
                            break;
                    }
                }
            }
            return result;
        }

        [Trace]
        public bool IsMultiCurrencyEnabled(int companyId)
        {
            return _featureRepo.IsMulticurrencyEnabled(companyId);
        }

        [Trace]
        public bool IsValidPlanCurrency(string planCurrency, int companyId)
        {
            var companyCurrencies = context.EMS_COMPANY_CURRENCIES
                .Where(x => x.COMPANYID == companyId)
                .Select(c => c.ISOCURRENCYSYMBOL)
                .Distinct()
                .ToList();
            return companyCurrencies.Contains(planCurrency);
        }

        [Trace]
        public IsFeatureEnabledResult IsFeatureEnabled(FeatureCode featureCode, decimal companyId)
        {
            return _featureRepo.IsFeatureEnabled(featureCode, companyId);
        }
    }
}
