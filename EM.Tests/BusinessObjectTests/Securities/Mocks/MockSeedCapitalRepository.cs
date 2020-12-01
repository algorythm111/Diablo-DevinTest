using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Enums.Extensions;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Tests.Fixtures;
using EM.Utilities.Extensions;

namespace EM.Tests.BusinessObjectTests.Securities.Mocks
{
    /// <summary>
    /// Mock implementation of the <see cref="ISeedCapitalRepository"/> interface mainly used to
    /// test the <see cref="SeedCapital"/> business object.
    /// </summary>
    internal class MockSeedCapitalRepository : ISeedCapitalRepository
    {
        #region static property backing fields

        private static readonly ConcurrentDictionary<int, int> _companySequenceNumbers = new ConcurrentDictionary<int, int>();
        private static int _seedCapitalId;

        #endregion

        #region mock data stores

        private static readonly List<EmsSeedCapital> _entities;
        private static readonly SeedCapitalOptions _options =
            new SeedCapitalOptions
            {
                ConversionSecurities = new Dictionary<int, string>(
                    new Dictionary<int, string>
                    {
                        {1, "Common Stock"},
                        {2, "Preferred Stock A"},
                        {3, "Preferred Stock B"}
                    }
                ),
                EquityHolders = new Dictionary<int, string>(
                    new Dictionary<int, string>
                    {
                        {1, "Smith, A12345"},
                        {2, "Smith, B12345"},
                        {3, "Smith, C12345"}
                    }),
                GrantPackageCodes = new Dictionary<int, string>(
                    new Dictionary<int, string>
                    {
                        {1, "US Demo"},
                        {2, "Bootcamp"},
                        {3, "Private Market"}
                    })
            };
        private static readonly List<SeedCapital> _store =
            new List<SeedCapital>
            {
                new SeedCapital
                {
                    AccrualDays = AccrualDaysType.ThreeSixtyFive,
                    AdditionalConversionCost = null,
                    BoardApprovalDate = DateTime.Now.AddDays(-15),
                    CompanyId = 5,
                    ConversionPrice = 1m,
                    ConversionSecurityId = 1,
                    DebtMaturityDate = DateTime.Now.AddYears(1),
                    DiscountPercentage = 1m,
                    FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                    Id = 1,
                    InterestCalculationFrequency = InterestCalculationFrequencyType.Monthly,
                    InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                    InterestRate = 2.5m,
                    MaxAuthorizedPrincipal = 5m,
                    PreMoneyValuation = null,
                    PostMoneyValuation = null,
                    SecurityName = "Test 1",
                    SecurityType = SecurityType.ConvertibleDebt,
                    SecurityTypeId = (int)SecurityType.ConvertibleDebt,
                    SeedCapitalStartingNumber = 5,
                    SequenceNumber = GetNextSequenceNumber(5),
                    ValuationCap = 0m
                },
                new SeedCapital
                {
                    AccrualDays = AccrualDaysType.ThreeSixty,
                    AdditionalConversionCost = 1.5m,
                    BoardApprovalDate = DateTime.Now.AddDays(-60),
                    CompanyId = 154526,
                    ConversionPrice = 1m,
                    ConversionSecurityId = 1,
                    DebtMaturityDate = DateTime.Now.AddYears(2),
                    DiscountPercentage = 5m,
                    FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                    Id = 2,
                    InterestCalculationFrequency = InterestCalculationFrequencyType.Quarterly,
                    InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                    InterestRate = 5.2m,
                    MaxAuthorizedPrincipal = 10000000m,
                    PreMoneyValuation = null,
                    PostMoneyValuation = null,
                    SecurityName = "Test 2",
                    SecurityType = SecurityType.ConvertibleDebt,
                    SecurityTypeId = (int)SecurityType.ConvertibleDebt,
                    SeedCapitalStartingNumber = 4,
                    SequenceNumber = GetNextSequenceNumber(6),
                    ValuationCap = 6m
                },
                new SeedCapital
                {
                    AccrualDays = AccrualDaysType.ThreeSixty,
                    AdditionalConversionCost = 1.5m,
                    BoardApprovalDate = DateTime.Now.AddDays(-60),
                    CompanyId = 6,
                    ConversionPrice = 1m,
                    ConversionSecurityId = 1,
                    DebtMaturityDate = DateTime.Now.AddYears(2),
                    DiscountPercentage = 5m,
                    FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                    Id = NextSeedCapitalId,
                    InterestCalculationFrequency = InterestCalculationFrequencyType.Quarterly,
                    InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                    InterestRate = 5.2m,
                    MaxAuthorizedPrincipal = 10000000m,
                    PreMoneyValuation = null,
                    PostMoneyValuation = null,
                    SecurityName = "Test 2",
                    SecurityType = SecurityType.ConvertibleDebt,
                    SecurityTypeId = (int)SecurityType.ConvertibleDebt,
                    SeedCapitalStartingNumber = 50,
                    SequenceNumber = GetNextSequenceNumber(6),
                    ValuationCap = 6m
                },
                new SeedCapital
                {
                    AccrualDays = AccrualDaysType.ThreeSixtyFive,
                    AdditionalConversionCost = 2.2m,
                    BoardApprovalDate = DateTime.Now.AddDays(-2),
                    CompanyId = 5,
                    ConversionPrice = 1m,
                    ConversionSecurityId = 1,
                    DebtMaturityDate = DateTime.Now.AddYears(3),
                    DiscountPercentage = 3.65m,
                    FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                    Id = NextSeedCapitalId,
                    InterestCalculationFrequency = InterestCalculationFrequencyType.SemiAnnually,
                    InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                    InterestRate = 4.777m,
                    MaxAuthorizedPrincipal = 100000m,
                    PreMoneyValuation = null,
                    PostMoneyValuation = null,
                    SecurityName = "Test 3",
                    SecurityType = SecurityType.ConvertibleDebt,
                    SecurityTypeId = (int)SecurityType.ConvertibleDebt,
                    SeedCapitalStartingNumber = 10,
                    SequenceNumber = GetNextSequenceNumber(5),
                    ValuationCap = 3412.21m
                },
                new SeedCapital
                {
                    AccrualDays = AccrualDaysType.ThreeSixtyFive,
                    AdditionalConversionCost = 1.5m,
                    BoardApprovalDate = DateTime.Now.AddDays(-6),
                    CompanyId = 2,
                    ConversionPrice = 87.2m,
                    ConversionSecurityId = 1,
                    DebtMaturityDate = DateTime.Now.AddMonths(19),
                    DiscountPercentage = 3.65m,
                    FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                    Id = NextSeedCapitalId,
                    InterestCalculationFrequency = InterestCalculationFrequencyType.SemiAnnually,
                    InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                    InterestRate = 3.5m,
                    MaxAuthorizedPrincipal = 10980m,
                    PreMoneyValuation = null,
                    PostMoneyValuation = null,
                    SecurityName = "Test 4",
                    SecurityType = SecurityType.ConvertibleDebt,
                    SecurityTypeId = (int)SecurityType.ConvertibleDebt,
                    SeedCapitalStartingNumber = 20,
                    SequenceNumber = GetNextSequenceNumber(2),
                    ValuationCap = 342.26m
                },
                new SeedCapital
                {
                    AccrualDays = AccrualDaysType.ThreeSixty,
                    AdditionalConversionCost = 0.5m,
                    BoardApprovalDate = DateTime.Now.AddDays(-2),
                    CompanyId = 6,
                    ConversionPrice = 7.2m,
                    ConversionSecurityId = 1,
                    DebtMaturityDate = DateTime.Now.AddMonths(21),
                    DiscountPercentage = 1.2m,
                    FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                    Id = NextSeedCapitalId,
                    InterestCalculationFrequency = InterestCalculationFrequencyType.SemiAnnually,
                    InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                    InterestRate = 1.75m,
                    MaxAuthorizedPrincipal = 980m,
                    PreMoneyValuation = null,
                    PostMoneyValuation = null,
                    SecurityName = "Test 5",
                    SecurityType = SecurityType.ConvertibleDebt,
                    SecurityTypeId = (int)SecurityType.ConvertibleDebt,
                    SeedCapitalStartingNumber = 30,
                    SequenceNumber = GetNextSequenceNumber(6),
                    ValuationCap = 2.36m
                },
                new SeedCapital
                {
                    AccrualDays = AccrualDaysType.ThreeSixtyFive,
                    AdditionalConversionCost = 1.5m,
                    BoardApprovalDate = DateTime.Now.AddDays(-45),
                    CompanyId = 2,
                    ConversionPrice = 87.2m,
                    ConversionSecurityId = 1,
                    DebtMaturityDate = DateTime.Now.AddMonths(20),
                    DiscountPercentage = 3.65m,
                    FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                    Id = NextSeedCapitalId,
                    InterestCalculationFrequency = InterestCalculationFrequencyType.Annually,
                    InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                    InterestRate = 3.5m,
                    MaxAuthorizedPrincipal = 10980m,
                    PreMoneyValuation = 1200000m,
                    PostMoneyValuation = 2000000m,
                    SecurityName = "Test 6",
                    SecurityType = SecurityType.ConvertibleDebt,
                    SecurityTypeId = (int)SecurityType.ConvertibleDebt,
                    SeedCapitalStartingNumber = 40,
                    SequenceNumber = GetNextSequenceNumber(2),
                    ValuationCap = 342.26m
                },
                new SeedCapital
                {
                    AccrualDays = AccrualDaysType.ThreeSixtyFive,
                    AdditionalConversionCost = 1.5m,
                    BoardApprovalDate = DateTime.Now.AddDays(-45),
                    CompanyId = 1,
                    ConversionPrice = 87.2m,
                    ConversionSecurityId = 1,
                    DebtMaturityDate = DateTime.Now.AddMonths(20),
                    DiscountPercentage = 3.65m,
                    FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                    Id = NextSeedCapitalId,
                    InterestCalculationFrequency = InterestCalculationFrequencyType.Annually,
                    InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                    InterestRate = 3.5m,
                    MaxAuthorizedPrincipal = 10980m,
                    PreMoneyValuation = null,
                    PostMoneyValuation = null,
                    SecurityName = "Test 7",
                    SecurityType = SecurityType.ConvertibleDebt,
                    SecurityTypeId = (int)SecurityType.ConvertibleDebt,
                    SeedCapitalStartingNumber = 1,
                    SequenceNumber = GetNextSequenceNumber(1),
                    ValuationCap = 342.26m
                }
            };

        #endregion

        static MockSeedCapitalRepository()
        {
            _seedCapitalId = 2;
            _entities = new List<EmsSeedCapital>(_store.Select(CreateEntityFromBusinessObject));
            _options.SeedCapitalSecurities = _store.Where(s => s.CompanyId == 1).ToList();
        }

        public MockSeedCapitalRepository()
        {
            AutomapperFixture.Initialize();
        }

        #region private properties

        private static int NextSeedCapitalId
        {
            get { return ++_seedCapitalId; }
        }

        #endregion

        #region public methods

        public List<int> GetCompanyIds()
        {
            return _store.Select(d => d.CompanyId).Distinct().ToList();
        }

        public List<SeedCapital> GetSeedCapital(int companyId)
        {
            return _store.Where(d => d.CompanyId == companyId).ToList();
        }

        public Task<List<SeedCapital>> GetSeedCapitalAsync(int companyId, CancellationToken token)
        {
            return Task.Run(() => GetSeedCapital(companyId), token);
        }

        public Task<List<SeedCapital>> GetProposedSeedCapitalAsync(int companyId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public SeedCapital GetSeedCapital(int securityId, int companyId)
        {
            return _store.FirstOrDefault(d => d.Id == securityId && d.CompanyId == companyId);
        }

        public Task<SeedCapital> GetSeedCapitalAsync(int securityId, int companyId, CancellationToken token)
        {
            return Task.Run(() => GetSeedCapital(securityId, companyId), token);
        }

        public Task<SeedCapitalConversion> GetSeedCapitalConversionAsync(int id, int companyId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public SeedCapitalOptions GetSeedCapitalOptions(int companyId)
        {
            return _options;
        }

        public async Task<SeedCapitalOptions> GetSeedCapitalOptionsAsync(int companyId, CancellationToken token)
        {
            return await Task.Run(() => _options, token);
        }

        public Task<ISaveResult> ReverseSeedCapitalConversionAsync(int seedCapitalIssuanceId, int companyId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public ISaveResult SaveSeedCapital(SeedCapital seedCapital, int userId, int roleId, int equityHolderId)
        {
            var result = new SaveResult();

            var seedCapitalStartingIdValid = ValidateCompanySeedCapitalStartingId(seedCapital.CompanyId,
                seedCapital.SeedCapitalStartingNumber);

            if (!seedCapitalStartingIdValid) {
                result.Errors.Add($"Seed Capital Starting ID '{seedCapital.SeedCapitalStartingNumber}' is in use; " +
                                  "select another unique starting number.");
                return result;
            }

            var entity = _entities.FirstOrDefault(d => d.Id == seedCapital.Id && d.CompanyId == seedCapital.CompanyId);

            if (entity == null) {
                var newKey = _entities.Max(d => d.Id) + 1m;
                entity = new EmsSeedCapital
                         {
                             CompanyId = seedCapital.CompanyId,
                             Id = newKey
                         };

                result.CreatedIds.Add(newKey.ToInt());
                seedCapital.Id = newKey.ToInt();
            }

            entity.AccrualDays = seedCapital.AccrualDays.ToDbString();
            entity.AdditionalConversionCost = seedCapital.AdditionalConversionCost;
            entity.BoardApprovalDate = seedCapital.BoardApprovalDate;
            entity.ConversionPrice = seedCapital.ConversionPrice;
            entity.ConvertAccruedInterest = seedCapital.ConvertAccruedInterest.ToDbString();
            entity.ConversionSecurityId = seedCapital.ConversionSecurityId;
            entity.DebtMaturityDate = seedCapital.DebtMaturityDate;
            entity.DiscountPercentage = seedCapital.DiscountPercentage;
            entity.FractionalSharePayoutMethod = seedCapital.FractionalSharePayoutMethod.ToDbString();
            entity.InterestCalculationFrequency = seedCapital.InterestCalculationFrequency.ToDbString();
            entity.InterestCompounding = seedCapital.InterestCompounding.ToDbString();
            entity.InterestPaymentMethod = seedCapital.InterestPaymentMethod.ToDbString();
            entity.InterestRate = seedCapital.InterestRate;
            entity.InterestRateVariesOverTime = seedCapital.InterestRateVariesOverTime.ToDbString();
            entity.MaxAuthorizedPrincipal = seedCapital.MaxAuthorizedPrincipal;
            entity.SecurityName = seedCapital.SecurityName;
            entity.SecurityTypeId = seedCapital.SecurityTypeId;
            entity.SeedCapitalStartingNumber = seedCapital.SeedCapitalStartingNumber;
            entity.ValuationCap = seedCapital.ValuationCap;

            entity.LastModfiedCompanyId = 0;
            entity.LastModifiedDateTime = DateTime.Now;
            entity.LastModifiedSalesRepId = userId;
            entity.LastModifiedRoleId = roleId;
            entity.LastModifiedUserId = userId;

            _entities.Add(entity);
            RefreshBusinessObjectStore();

            result.RecordsChanged++;

            return result;
        }

        public Task<ISaveResult> SaveSeedCapitalAsync(SeedCapital seedCapital, int userId, int roleId, int equityHolderId,
            CancellationToken token)
        {
            return Task.Run(() => SaveSeedCapital(seedCapital, userId, roleId, equityHolderId), token);
        }

        public Task<ISaveResult> SaveSeedCapitalConversionAsync(SeedCapitalConversion conversion, int userId,
            int roleId, int companyId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        #endregion

        internal static SecurityType GetSecurityTypeFromSecurityTypeId(int securityTypeId)
        {
            switch (securityTypeId) {
                case 184: {
                    return SecurityType.ConvertibleDebt;
                }
                case 185: {
                    return SecurityType.Safe;
                }
                default: {
                    throw new InvalidOperationException($"Unable to convert '{securityTypeId}' to " +
                                                        "one of the SecurityType enumeration values.");
                }
            }
        }

        internal static int GetSecurityTypeIdFromSecurityType(SecurityType securityType)
        {
            switch (securityType) {
                case SecurityType.ConvertibleDebt: {
                    return 184;
                }
                case SecurityType.Safe: {
                    return 185;
                }
                default: {
                    throw new InvalidOperationException("Unable to convert security type " +
                                                        $"'{securityType}' to ID");
                }
            }
        }

        private static SeedCapital CreateBusinessObjectFromEntity(EmsSeedCapital security)
        {
            return new SeedCapital
                   {
                       AccrualDays = security.AccrualDays.ToAccrualDaysType(),
                       AdditionalConversionCost = security.AdditionalConversionCost,
                       BoardApprovalDate = security.BoardApprovalDate,
                       CompanyId = security.CompanyId.ToInt(),
                       ConversionPrice = security.ConversionPrice,
                       ConversionSecurityId = security.ConversionSecurityId.ToInt(),
                       ConvertAccruedInterest = security.ConvertAccruedInterest.ToBoolean(),
                       DebtMaturityDate = security.DebtMaturityDate,
                       DiscountPercentage = security.DiscountPercentage,
                       FractionalSharePayoutMethod = security.FractionalSharePayoutMethod.ToFractionalPayoutMethodType(),
                       Id = security.Id.ToInt(),
                       InterestCalculationFrequency = security.InterestCalculationFrequency.ToInterestCalculationFrequencyType(),
                       InterestCompounding = security.InterestCompounding.ToBoolean(),
                       InterestPaymentMethod = security.InterestPaymentMethod.ToInterestPaymentMethodType(),
                       InterestRate = security.InterestRate,
                       InterestRateVariesOverTime = security.InterestRateVariesOverTime.ToBoolean(),
                       MaxAuthorizedPrincipal = security.MaxAuthorizedPrincipal,
                       SecurityName = security.SecurityName,
                       SecurityType = GetSecurityTypeFromSecurityTypeId(security.SecurityTypeId.ToInt()),
                       SecurityTypeId = security.SecurityTypeId.ToInt(),
                       SeedCapitalStartingNumber = security.SeedCapitalStartingNumber,
                       ValuationCap = security.ValuationCap
                   };
        }

        private static EmsSeedCapital CreateEntityFromBusinessObject(SeedCapital security)
        {
            return new EmsSeedCapital
                   {
                       AccrualDays = security.AccrualDays.ToDbString(),
                       AdditionalConversionCost = security.AdditionalConversionCost,
                       BoardApprovalDate = security.BoardApprovalDate,
                       CompanyId = security.CompanyId,
                       ConversionPrice = security.ConversionPrice,
                       ConversionSecurityId = security.ConversionSecurityId,
                       ConvertAccruedInterest = security.ConvertAccruedInterest.ToDbString(),
                       DebtMaturityDate = security.DebtMaturityDate,
                       DiscountPercentage = security.DiscountPercentage,
                       FractionalSharePayoutMethod = security.FractionalSharePayoutMethod.ToDbString(),
                       Id = security.Id,
                       InterestCalculationFrequency = security.InterestCalculationFrequency.ToDbString(),
                       InterestCompounding = security.InterestCompounding.ToDbString(),
                       InterestPaymentMethod = security.InterestPaymentMethod.ToDbString(),
                       InterestRate = security.InterestRate,
                       InterestRateVariesOverTime = security.InterestRateVariesOverTime.ToDbString(),
                       LastModfiedCompanyId = security.CompanyId,
                       LastModifiedDateTime = null,
                       LastModifiedRoleId = null,
                       LastModifiedUserId = null,
                       LastModifiedSalesRepId = null,
                       MaxAuthorizedPrincipal = security.MaxAuthorizedPrincipal,
                       SecurityName = security.SecurityName,
                       SecurityTypeId = security.SecurityTypeId,
                       SeedCapitalStartingNumber = security.SeedCapitalStartingNumber,
                       ValuationCap = security.ValuationCap
                   };
        }

        private static int GetNextSequenceNumber(int companyId)
        {
            int sequenceNumber;

            if (_companySequenceNumbers.ContainsKey(companyId)) {
                sequenceNumber = ++_companySequenceNumbers[companyId];
                _companySequenceNumbers[companyId] = sequenceNumber;
            } else {
                sequenceNumber = 1;
                _companySequenceNumbers.TryAdd(companyId, sequenceNumber);
            }

            return sequenceNumber;
        }

        public SeedCapitalConversion GetSeedCapitalConversion(int id, int companyId)
        {
            throw new NotImplementedException();
        }

        private static void RefreshBusinessObjectStore()
        {
            foreach (var entity in _entities) {
                if (_store.Any(d => d.Id == entity.Id.ToInt())) {
                    continue;
                }

                _store.Add(CreateBusinessObjectFromEntity(entity));
            }
        }

        private static bool ValidateCompanySeedCapitalStartingId(int companyId, int seedCapitalStartingId)
        {
            return !_entities.Where(e => e.CompanyId == companyId && e.SeedCapitalStartingNumber == seedCapitalStartingId)
                .Select(e => e.SeedCapitalStartingNumber)
                .Any();
        }

        public ISaveResult ResetSeedCapitalStatus(int companyId, int userId, int seedCapitalId)
        {
            throw new NotImplementedException();
        }

        public Task<SeedCapital> GetProposedSeedCapitalAsync(int securityId, int companyId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public Task<ISaveResult> DeleteProposedSeedCapitalAsync(int companyID, int id)
        {
            throw new NotImplementedException();
        }

        public ISaveResult DeleteProposedSeedCapital(int companyId, int seedCapitalId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult ConvertProposedSeedCapital(int companyId, int securityId, int userId, int roleId, int equityHolderId, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }

        public Task<ISaveResult> ConvertProposedSeedCapitalAsync(int companyId, int securityId, int userId, int roleId, int equityHolderId, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }
    }
}