using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.TestBase;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Factory
{
    public static class EsppFactory
    {
        public static ESPPPlan CreateEsppPlan(int securityId, string planName = null)
        {
            var date = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified).AddYears(-10);
            var plan = new ESPPPlan()
            {
                AccountingChoice = ESPPPlanAccounting.GradedAmort,
                AllowPercentContrib = true,
                BlackScholesCalcType = ESPPPlanBlackScholesCalcType.TypeA,
                CompanyLimitPerPurchase = null,
                DiscountRate = 2,
                EffectiveDate = date,               
                ESPPPlanGrantDateDefiniton = ESPPPlanGrantDateDefinition.BeginningofOfferingPeriod,
                EsppPurchasePriceBasis = ESPPPurchasePriceBasis.LowerOfGrantDateFMVorPurchaseDateFMV,
                ExpirationDate = date.AddYears(20),
                FractionRefund = ESPPPlanPostPurchaseResidualHandling.Refund,
                MidcycleDecreases = ESPPPlanMidCycleDecrease.NoDecreasesAllowed,
                MidcycleIncreases = ESPPPlanMidCycleIncrease.NoIncreasesAllowed,
                OfferingPeriodDurationMonths = 6,
                OfferingPeriodUnits = "M",
                OfferingShareLimit = null,
                OverlimitRefund = ESPPPlanPostPurchaseResidualHandling.Refund,
                PercentContribMax = 2,
                PercentContribMin = 1,

                EnrollmentsRollForward = "N",
                EntryDate = DateTime.Now,
                HyperbolicForfeitureRate = false,
                IncludeIntExpense = false,
                LastModDateTime = DateTime.Now,
                LastModUserId = 0,
                LockoutPriortoPP = 0,
                MidcycleDecAlllowedTimes = 0,
                MidcycleIncAllowedTimes = 0,
                ParticipantSuspedText = string.Empty,
                ParticipantWdContribSuspendOption = ESPPPlanParticpantWdSuspendRefund.Withdraw,
                RollForwardOn = "P",
                ApplyMidcycleChangeTo = "O",

                PlanName = planName ?? StaticRandom.GetString(),
                PlanNumber = StaticRandom.GetInt(1, 9999999),
                PlanReserves = new List<ESPPPlanReserve>(),
                PurchaseDurationMonths = 6,
                PurchasesShareLimit = null,

                SingleContributionLimit = null,
                TerminationContribType = TerminationContributionTreatment.Refund,
                TotalCashContributionLimit = null,

                PlanFMVDefinitions = new List<ESPPPlanFMVDefinition>()
                {
                    new ESPPPlanFMVDefinition()
                    {
                        FMVBasis = ESPPPlanFMVBasis.Close,
                        FMVClosedMarketRule = ESPPPlanFMVClosedMarketRule.FirstBusinessDayPrior,
                        FMVDayRule = ESPPPlanFMVDayRule.TransactionDay,
                        FMVType = ESPPPlanFMVDef.GrantDateFMV,
                    },
                    new ESPPPlanFMVDefinition()
                    {
                        FMVBasis = ESPPPlanFMVBasis.Close,
                        FMVClosedMarketRule = ESPPPlanFMVClosedMarketRule.FirstBusinessDayPrior,
                        FMVDayRule = ESPPPlanFMVDayRule.TransactionDay,
                        FMVType = ESPPPlanFMVDef.PurchaseDateFMV,
                    },
                    new ESPPPlanFMVDefinition()
                    {
                        FMVBasis = ESPPPlanFMVBasis.Close,
                        FMVClosedMarketRule = ESPPPlanFMVClosedMarketRule.FirstBusinessDayPrior,
                        FMVDayRule = ESPPPlanFMVDayRule.TransactionDay,
                        FMVType = ESPPPlanFMVDef.BeginOPFMV,
                    },
                },

                Security = new BusinessLogic.Securities.Security() { Id = securityId },
            };

            plan.AddReserveShares(100000);

            return plan;
        }

        public static ESPPPlan AddReserveShares(this ESPPPlan plan, int reserveShares, DateTime? reserveDate = null)
        {
            DateTime date = reserveDate ?? plan.EffectiveDate ?? DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);

            var reserve = new ESPPPlanReserve()
            {
                PlanId = plan.Id,
                ReserveDate = date,
                ReserveShares = reserveShares,
            };

            plan.PlanReserves.Add(reserve);
            return plan;
        }

        public static ESPPOfferingPeriod CreateOfferingPeriod(ESPPPlan plan, string OfferingPeriodNumber = null)
        {
            var period = new ESPPOfferingPeriod();

            period.ActiveEnrollmentPeriod = "No";
            period.ActivePurchasePeriod = "No";
            period.BeginDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified).AddMonths(-8);
            if (plan.EffectiveDate != null && period.BeginDate.Value < plan.EffectiveDate)
                period.BeginDate = plan.EffectiveDate;
            period.EndDate = period.BeginDate.Value.AddMonths(9);
            period.EnrolledCount = 0;
            period.EsppPlanId = plan.Id;
            period.FairMarketValueAtGrant = 42;
            period.Id = 0;
            period.IsActivated = "N";
            period.OfferingPeriodDuration = plan.OfferingPeriodDurationMonths ?? 6;
            period.OfferingPeriodNumber = OfferingPeriodNumber ?? StaticRandom.GetString();
            period.OfferingPeriodUnits = plan.OfferingPeriodUnits ?? "M";
            period.RollForwardEnrollments = plan.EnrollmentsRollForward ?? "N";
            period.Status = ESPPOfferingPeriodStatus.Active;
            period.UseCertentForEligibility = plan.UseCertentforEligibility ?? false;
            period.PurchasePeriodDuration = plan.PurchaseDurationMonths ?? 6;
            period.RollForwardOn = "P";

            period.ElectionSettings = new ElectionSettings();
            period.ElectionSettings.AllowAmountBasedContributions = plan.AllowAmountContrib ?? false;
            period.ElectionSettings.AllowPercentBasedContributions = plan.AllowPercentContrib ?? true;
            period.ElectionSettings.AllowWithdrawals = plan.AllowWithdrawals ?? false;
            period.ElectionSettings.MaximumAmountBasedContribution = plan.AmountContribMax ?? 0;
            period.ElectionSettings.MaximumPercentBasedContribution = plan.PercentContribMax ?? 10;
            period.ElectionSettings.MinimumAmountBasedContribution = plan.AmountContribMin ?? 0;
            period.ElectionSettings.MinimumPercentBasedContribution = plan.PercentContribMin ?? 1;
            period.ElectionSettings.ParticipantWdContribSuspendOption = plan.ParticipantWdContribSuspendOption;
            period.ElectionSettings.SuspensionPortalInstruction = "";
            period.ElectionSettings.ShowIncAndDec = plan.ShowIncAndDec ?? "Y";
            period.ElectionSettings.MidcycleDecreases = plan.MidcycleDecreases;
            period.ElectionSettings.MidcycleIncreases = plan.MidcycleIncreases;
            period.ElectionSettings.MidcycleChanges = plan.MidcycleChanges;
            period.ElectionSettings.TotalIncreasesAllowed = plan.MidcycleIncAllowedTimes ?? 0;
            period.ElectionSettings.TotalDecreasesAllowed = plan.MidcycleDecAlllowedTimes ?? 0;
            period.ElectionSettings.TotalChangesAllowed = plan.MidcycleChangeAlllowedTimes ?? 0;
            period.ElectionSettings.ApplyMidcycleChangeTo = "O";

            period.Plan = new ESPPSimplePlan();
            period.Plan.EffectiveDate = plan.EffectiveDate;
            period.Plan.EsppPurchasePriceBasis = plan.EsppPurchasePriceBasis;
            period.Plan.ExpirationDate = plan.ExpirationDate;
            period.Plan.OfferingPeriodDurationMonths = plan.OfferingPeriodDurationMonths;
            period.Plan.OfferingPeriodUnits = plan.OfferingPeriodUnits;
            period.Plan.Id = plan.Id;
            period.Plan.PlanId = plan.Id;
            period.Plan.PlanName = plan.PlanName;
            period.Plan.PlanNumber = plan.PlanNumber;
            period.Plan.FractionRefund = plan.FractionRefund;
            period.Plan.OverlimitRefund = plan.OverlimitRefund;

            period.PurchasesAndContributions = new ESPPOfferingPeriodPurchaseContributions();
            period.PurchasesAndContributions.AggregateShareLimit = null;
            period.PurchasesAndContributions.DiscountRate = plan.DiscountRate ?? 2;
            period.PurchasesAndContributions.OfferingShareLimit = plan.OfferingShareLimit;
            period.PurchasesAndContributions.PurchaseShareLimit = plan.PurchasesShareLimit;
            period.PurchasesAndContributions.PurchaseTotalCashLimit = null;
            period.PurchasesAndContributions.SingleCashContributionLimit = null;
            period.PurchasesAndContributions.TerminationContributionTreatment = plan.TerminationContribType ?? TerminationContributionTreatment.Refund;

            return period;
        }

        public static ESPPEnrollmentPeriod CreateEnrollmentPeriod(ESPPOfferingPeriod offeringPeriod, string description = null, int? purchasePeriodId = null)
        {
            description = description ?? "description";

            return new ESPPEnrollmentPeriod()
            {
                BeginDate = offeringPeriod.BeginDate.Value,
                CloseDayCutOffTime = "00:00a",
                Description = description,
                EndDate = offeringPeriod.EndDate.Value,
                EnrollmentNumber = StaticRandom.GetInt(100000, 10000000),
                OfferingPeriodId = offeringPeriod.Id,
                Prefix = "1",
                PurchasePeriodId = purchasePeriodId,
            };
        }

        public static ESPPEligibility CreateEligibility(EquityHolder equityHolder, int offeringPeriodId, int enrollmentPeriodId, decimal enrollmentNumber)
        {
            return new ESPPEligibility()
            {
                AddressLine1 = equityHolder.ResidentialAddress.AddressLine1,
                AddressLine2 = equityHolder.ResidentialAddress.AddressLine2,
                AddressLine3 = equityHolder.ResidentialAddress.AddressLine3,
                BirthDate = equityHolder.DateOfBirth,
                City = equityHolder.ResidentialAddress.City,
                ContributionGroup = 1, // ?
                CountryCode = equityHolder.ResidentialAddress.Country, // ?
                DistrictOrRegion = equityHolder.ResidentialAddress.District,
                EligibilityDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified), // ?
                EligibilityStatus = ESPPEligibilityStatus.EligibleToEnroll,
                EmailAddress = equityHolder.EmailAddress,
                EnrollmentPeriod = new ESPPEnrollmentPeriod()
                {
                    EnrollmentNumber = enrollmentNumber,
                },
                EnrollmentPeriodId = enrollmentPeriodId,
                OfferingPeriodId = offeringPeriodId,
                Equityholdercode = equityHolder.EquityHolderCode,
                // ExerciseTaxTreatment = ESPPEligibilityExerciseTaxTreatment.Payment
                FirstName = equityHolder.FirstName,
                HireDate = equityHolder.AsOfDate,
                LastName = equityHolder.LastName,
                MiddleName = equityHolder.MiddleName,
                PostalCode = equityHolder.ResidentialAddress.PostalCode,
                RelationshiptoCompanyCode = ESPPEligibilityRelationshiptoCompany.E, // ?
                Section16Insider = equityHolder.EquityHolderCompanyInfo.IsSection16Insider ? "Y" : "N",
                StateorProvinceCode = equityHolder.ResidentialAddress.State,
                TaxId = equityHolder.TaxID,
            };
        }

        public static ESPPContribution CreateContribution(int purchasePeriodId, EquityHolder equityHolder, DateTime contributionDate, decimal? amount = 100)
        {
            return new ESPPContribution()
            {
                Amount = amount.Value,
                ContributionDate = contributionDate,
                EquityHolder = equityHolder,
                EquityHolderCode = equityHolder.EquityHolderCode,
                EsppContributionType = ESPPContributionType.LumpSum,
                PurchasePeriodId = purchasePeriodId,
                TransactionType = ESPPEmployeeTransactionType.EmployeeContribution,
            };
        }

        public static ESPPEnrollment CreateEnrollment(ESPPOfferingPeriod offeringPeriod, int enrollmentPeriodId, EquityHolder equityholder, DateTime? date = null)
        {
            date = date ?? offeringPeriod.BeginDate ?? DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);

            var enrollment = new ESPPEnrollment()
            {
                EnrollmentPeriodId = enrollmentPeriodId,
                Equityholder = equityholder,
                AsOfDate = date.Value,
                EnrollmentElectionDate = date.Value,
                FairMarketValueAtGrant = 0,
                FractionRefund = ESPPPlanPostPurchaseResidualHandling.Refund,
                OfferingPeriodId = offeringPeriod.Id,
                OverlimitRefund = ESPPPlanPostPurchaseResidualHandling.Refund,
                PlanId = offeringPeriod.Plan.Id,
                Status = ESPPEnrollmentStatus.Enrolled,
            };

            enrollment.PayrollElections.Add(new ESPPElection()
            {
                EsppContributionStatus = ESPPElectionStatus.None,
                ElectionAmount = offeringPeriod.ElectionSettings.MaximumPercentBasedContribution,
                ElectionContributionMethod = ElectionContributionMethod.Percentage,
                ElectionDate = date.Value,
                ElectionSource = ElectionSource.UserInterface,
                ElectionTypes = new List<EnrollmentElectionType>() { EnrollmentElectionType.PayrollChange },
                EnrollmentPeriodId = enrollmentPeriodId,
                EquityHolderId = equityholder.Id,
                OfferingPeriodId = offeringPeriod.Id,
            });

            return enrollment;
        }

        // TODO check DispositionDate
        public static ESPPDisposition CreateDisposition(EquityHolder equityHolder, decimal shares = 1, decimal dispositionPrice = 1)
        {
            var number = StaticRandom.GetIntAsString(100000, 999999);

            var disposition = new ESPPDisposition()
            {
                EquityHolder = equityHolder,
                DispositionType = ESPPDispositionType.Sale,
                DispositionDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified),
                Shares = shares,
                DispositionPrice = dispositionPrice,
                DispositionNumber = number,
            };

            return disposition;
        }

        public static ESPPEquityholderPayrollData CraeteESPPEquityholderPayrollData(EquityHolder EquityHolder, decimal annualSalary = 100000, ESPPEquityholderPayPeriod payPeriodFrequency = 0)
        {
            return new ESPPEquityholderPayrollData()
            {
                AnnualSalary = annualSalary,
                AsOfDate = EquityHolder.AsOfDate,
                EquityholderId = EquityHolder.Id,
                HdnEquityholderId = EquityHolder.Id,
                PayPeriodFrequency = payPeriodFrequency,
            };
        }

        public static ESPPForfeitureExpPercent CreateESPPForfeitureExpPercent(DateTime asOfDate, decimal forfeiturePct, int ExperienceGroupId = 0, decimal Ppmonths = 0)
        {
            return new ESPPForfeitureExpPercent()
            {
                Asofdate = asOfDate,
                ExperienceGroupId = ExperienceGroupId,
                ForfeiturePct = forfeiturePct,
                Ppmonths = Ppmonths,
                StrCombine = "0",
            };
        }

        public static ESPPVolatilityRate CreateEsppVolatilityRate(int securityId, DateTime volatilityDate, decimal volatilityRate)
        {
            return new ESPPVolatilityRate()
            {
                EsppPlanId = 0,
                OfferingPeriodId = 0,
                PurchasePeriodId = 0,
                SecurityId = securityId,
                StrCombine = "0",
                VolatilityDate = volatilityDate,
                VolatilityRate = volatilityRate,
            };
        }
    }
}
