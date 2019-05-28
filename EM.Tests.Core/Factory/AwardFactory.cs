using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;

namespace EM.Tests.Core.Factory
{
    public static class AwardFactory
    {
        public static ISO CreateISO(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new ISO
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                SharesGranted = 200,
                GrantPrice = 100,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.Cliff,
                OptionExpirationDate = date.AddYears(10)
            };
        }

        public static NQSO CreateNQSO(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new NQSO
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                SharesGranted = 200,
                GrantPrice = 100,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.Cliff,
                OptionExpirationDate = date.AddYears(10),
            };
        }

        public static SSAR CreateSSAR(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new SSAR
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.Cliff,
                SharesGranted = 100,
                MarketPriceAtAward = 100,
                GrantPrice = 100,
            };
        }

        public static CSAR CreateCSAR(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new CSAR()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.Cliff,
                SharesGranted = 100,
                MarketPriceAtAward = 100,
                GrantPrice = 100,
            };
        }

        public static PNQ CreatePNQ(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, int? performanceCycleId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new PNQ
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                SharesGranted = 200,
                GrantPrice = 100,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceScheduleId = performanceCycleId ?? TestData.PerformanceCycleId.OneMonthCycle,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.OneMonth,
            };
        }

        public static RSU CreateRSU(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new RSU
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.Cliff,
                SharesGranted = 100,
                MarketPriceAtAward = 100,
                DividendEquivalentType = DividendEquivalentType.EitherCashOrStock, // added 3/1/2018
            };
        }

        public static RSP CreateRSP(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new RSP
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.Cliff,
                SharesGranted = 100,
                MarketPriceAtAward = 100,
            };
        }

        public static RSA CreateRSA(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new RSA
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.Cliff,
                SharesGranted = 100,
                MarketPriceAtAward = 100,
            };
        }

        public static CRSU CreateCRSU(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new CRSU()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.Cliff,
                SharesGranted = 100,
                MarketPriceAtAward = 100,
            };
        }

        public static CPSUB CreateCPSUB(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, int? performanceCycleId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new CPSUB()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.OneMonth,
                SharesGranted = 100,
                MarketPriceAtAward = 100,

                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Banking,
                PerformanceScheduleId = performanceCycleId ?? TestData.PerformanceCycleId.OneMonthCycle,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 150,
            };
        }

        public static CPSUM CreateCPSUM(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new CPSUM()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.OneMonth,
                SharesGranted = 100,
                MarketPriceAtAward = 100,

                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Multiplier,
                // PerformanceScheduleId = performanceCycleId ?? AdministrationTestData.AutomationGoalId,
                MetricName = "MetricName",
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 150,
            };
        }

        public static PSSB CreatePSSB(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, int? performanceCycleId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new PSSB
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.OneMonth,
                SharesGranted = 100,
                MarketPriceAtAward = 100,

                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Banking,
                PerformanceScheduleId = performanceCycleId ?? TestData.PerformanceCycleId.OneMonthCycle,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 150,
            };
        }

        public static PSSM CreatePSSM(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new PSSM
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.Cliff,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Multiplier,
                MetricName = "Metric",
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 150,
                SharesGranted = 100,
                MarketPriceAtAward = 100
            };
        }

        public static PSUB CreatePSUB(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, int? performanceCycleId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new PSUB
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.OneMonth,
                SharesGranted = 100,
                MarketPriceAtAward = 100,

                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Banking,
                PerformanceScheduleId = performanceCycleId ?? TestData.PerformanceCycleId.OneMonthCycle,
            };
        }

        public static PSUM CreatePSUM(int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, DateTime? awardDate = null)
        {
            DateTime date = awardDate ?? DateTime.Today;
            return new PSUM()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = new EquityHolder()
                {
                    Id = equityHolderId ?? TestData.EquityHolderId.Aveers
                },
                PlanId = planId ?? TestData.PlanId.OptionPlan,
                VestingTemplateId = vestingTemplateId ?? TestData.VestingTemplateId.OneMonth,
                SharesGranted = 100,
                MarketPriceAtAward = 100,

                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Multiplier,
                // PerformanceScheduleId = performanceCycleId ?? AdministrationTestData.AutomationGoalId,
                MetricName = "MetricName",
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 150,
            };
        }

        public static IAward CreateAward(AwardType awardType, int? equityHolderId = null, int? planId = null, int? vestingTemplateId = null, int? performanceCycleId = null, DateTime? awardDate = null)
        {
            switch (awardType)
            {
                case AwardType.ISO:
                    return CreateISO(equityHolderId, planId, vestingTemplateId, awardDate);
                case AwardType.NQSO:
                    return CreateNQSO(equityHolderId, planId, vestingTemplateId, awardDate);
                case AwardType.SSAR:
                    return CreateSSAR(equityHolderId, planId, vestingTemplateId, awardDate);
                case AwardType.CSAR:
                    return CreateCSAR(equityHolderId, planId, vestingTemplateId, awardDate);
                case AwardType.PNQ:
                    return CreatePNQ(equityHolderId, planId, vestingTemplateId, performanceCycleId, awardDate);
                case AwardType.RSU:
                    return CreateRSU(equityHolderId, planId, vestingTemplateId, awardDate);
                case AwardType.RSP:
                    return CreateRSP(equityHolderId, planId, vestingTemplateId, awardDate);
                case AwardType.RSA:
                    return CreateRSA(equityHolderId, planId, vestingTemplateId, awardDate);
                case AwardType.CRSU:
                    return CreateCRSU(equityHolderId, planId, vestingTemplateId, awardDate);
                case AwardType.CPSUB:
                    return CreateCPSUB(equityHolderId, planId, vestingTemplateId, performanceCycleId, awardDate);
                case AwardType.CPSUM:
                    return CreateCPSUM(equityHolderId, planId, vestingTemplateId, awardDate);
                case AwardType.PSSB:
                    return CreatePSSB(equityHolderId, planId, vestingTemplateId, performanceCycleId, awardDate);
                case AwardType.PSSM:
                    return CreatePSSM(equityHolderId, planId, vestingTemplateId, awardDate);
                case AwardType.PSUB:
                    return CreatePSUB(equityHolderId, planId, vestingTemplateId, performanceCycleId, awardDate);
                case AwardType.PSUM:
                    return CreatePSUM(equityHolderId, planId, vestingTemplateId, awardDate);
                default:
                    throw new ArgumentException("Unsupported award type: " + awardType.GetDescription());
            }
        }

        public static void SetAwardProcessingDefault(this IRestrictedAward award, TransactionType transactionType, ElectionMethod electionMethod, AwardPaymentMethod awardPaymentMethod, ShareElectionMethod shareElectionMethod)
        {
            var election = award.AwardProcessingDefaults.SingleOrDefault(d => d.TaxEvent == transactionType);
            if (election == null)
            {
                election = new AwardProcessingDefault();
                award.AwardProcessingDefaults.Add(election);
            }
            election.ElectionMethod = electionMethod;
            election.TaxPaymentMethod = awardPaymentMethod;
            election.ShareElection = shareElectionMethod;
        }

        public static void SetSharesGranted(this IAward award, decimal sharesGranted)
        {
            if (award is IStockOption)
            {
                ((IStockOption)award).SharesGranted = sharesGranted;
            }
            else if (award is IRestrictedAward)
            {
                ((IRestrictedAward)award).SharesGranted = sharesGranted;
            }
            else
            {
                throw new ArgumentException();
            }
        }

        public static decimal GetSharesGranted(this IAward award)
        {
            if (award is IStockOption)
            {
                return ((IStockOption)award).SharesGranted;
            }
            else if (award is IRestrictedAward)
            {
                return ((IRestrictedAward)award).SharesGranted;
            }
            else
            {
                throw new ArgumentException();
            }
        }

        public static void SetPrice(this IAward award, decimal price)
        {
            if (award is IStockOption)
            {
                ((IStockOption)award).GrantPrice = price;
            }
            else if (award is IRestrictedAward)
            {
                ((IRestrictedAward)award).MarketPriceAtAward = price;
            }
            else
            {
                throw new ArgumentException();
            }
        }

        public static IReadOnlyList<BaseCancellation> BaseCancellations(this IAward award)
        {
            return award.AwardType.IsOptionGrant()
                ? ((IStockOption)award).Cancellations.OfType<BaseCancellation>().ToArray()
                : ((IRestrictedAward)award).Cancellations.OfType<BaseCancellation>().ToArray();
        }
    }
}
