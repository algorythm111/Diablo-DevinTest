using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Entities.Repositories;
using EM.Tests.BusinessObjectTests.Securities.Mocks;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Xunit;

#pragma warning disable IDE0059
// ReSharper disable NotAccessedVariable
// ReSharper disable RedundantAssignment

namespace EM.Tests.RepositoryTests
{
    public sealed class SeedCapitalRepositoryTests : BaseTest
    {
        private readonly CancellationTokenSource _tokenSource = new CancellationTokenSource();

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CanQuerySeedCapitalRepository()
        {
            // Arrange
            const int companyId = -1;
            const int securityId = -1;

            SeedCapital seed1 = null;
            SeedCapital seed2 = null;
            var repository = GetRepositoryInstance();

            // Act
            seed1 = repository.GetSeedCapital(securityId, companyId);
            seed2 = repository.GetSeedCapitalAsync(securityId, companyId, _tokenSource.Token).Result;

            // Assert
            // expecting the specified convertible debt to not exist and therefore, be null
            Assert.Null(seed1);
            Assert.Null(seed2);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CanSaveValidSeedCapitalToRepository()
        {
            // Arrange
            const bool commitTransaction = false;
            const int companyId = 153774;           // abcc
            const int conversionSecurityId = 67759; // common stock - B
            const int equityHolderId = 123;
            const int roleId = 22;
            const int userId = 0;

            var messageBuilder = new StringBuilder();
            var seed = CreateValidSeedCapital(SecurityType.ConvertibleDebt);
            seed.CompanyId = companyId;
            seed.ConversionSecurityId = conversionSecurityId;

            var repository = GetRepositoryInstance() as SeedCapitalRepository;
            Assert.NotNull(repository);     // just in case
            ISaveResult result = null;

            // Act
            result = repository.SaveSeedCapitalEntityAsync(seed, userId, roleId, equityHolderId,
                _tokenSource.Token, commitTransaction).Result;

            result.Messages.ForEach(s => messageBuilder.Append($"{s}{Environment.NewLine}"));

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Successful, messageBuilder.ToString());
            Assert.True(result.RecordsChanged > 0);
            Assert.NotEmpty(result.CreatedIds);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Theory]
        [InlineData(SecurityType.ConvertibleDebt)]
        [InlineData(SecurityType.Safe)]
        public void ConvertProposedSeedCapital(SecurityType securityType)
        {
            var companyName = "AAA Demo Company";
            var loginId = "ENGR";
            var roleId = (int)RoleEnum.Stock_Option_Admin;

            var companyId = Database.BS__EMS_COMPANIES.Single(x => x.COMPANYNAME == companyName).COMPANYID.ToInt();
            var userId = Database.BS__EMS_USERS.Single(x => x.LOGINID == loginId).USERID.ToInt();
            var conversionSecurityId = SecuritiesRepository.GetSecurityList(companyId).First().Id.ToInt();
            var equityHolderId = 0;

            // Create seed capital
            var seed = CreateValidSeedCapital(securityType);
            seed.CompanyId = companyId;
            seed.ConversionSecurityId = conversionSecurityId;
            seed.IsProposed = true;
            var createResult = SeedCapitalRepository.SaveSeedCapital(seed, userId, roleId, equityHolderId);
            Assert.True(createResult.Successful);
            seed.Id = createResult.CreatedIds.Single();

            // Convert seed capital
            var convertResult = SeedCapitalRepository.ConvertProposedSeedCapital(companyId, seed.Id, userId, roleId, equityHolderId);
            Assert.True(convertResult.Successful);
            var convertedId = convertResult.CreatedIds.Single();
            Assert.Equal(seed.Id, convertResult.ProposedSeriesId);

            // Assert
            var convertedSeedCapital = SeedCapitalRepository.GetSeedCapital(convertedId, companyId);
            Assert.Equal(seed.SecurityName, convertedSeedCapital.SecurityName);
            Assert.False(convertedSeedCapital.IsProposed);

            var list = SeedCapitalRepository.GetSeedCapital(companyId);
            Assert.DoesNotContain(list, x => x.Id == seed.Id);

            // Remove the converted seed capital
            var entity = Database.SeedCapital.Single(x => x.Id == convertedSeedCapital.Id);
            Database.SeedCapital.Remove(entity);
            Database.SaveChanges();
        }

        #region test helpers

        private static SeedCapital CreateValidSeedCapital(SecurityType securityType)
        {
            var seedCapitalStartingId = new Random().Next();
            var interestRateVariesOverTime = true;

            var model = new SeedCapital
            {
                AccrualDays = AccrualDaysType.ThreeSixtyFive,
                AdditionalConversionCost = null,
                BoardApprovalDate = DateTime.Now,
                CompanyId = 5,
                ConvertAccruedInterest = true,
                ConversionPrice = 1m,
                ConversionSecurityId = 1,
                DebtMaturityDate = DateTime.Now.AddYears(1),
                DiscountPercentage = 1m,
                FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                InterestCalculationFrequency = InterestCalculationFrequencyType.Monthly,
                InterestCompounding = true,
                InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                InterestRate = 2.5m,
                InterestRateVariesOverTime = interestRateVariesOverTime,
                MaxAuthorizedPrincipal = 5m,
                SecurityName = Guid.NewGuid().ToString(),
                SecurityType = securityType,
                SecurityTypeId = MockSeedCapitalRepository.GetSecurityTypeIdFromSecurityType(securityType),
                SeedCapitalStartingNumber = seedCapitalStartingId,
                ValuationCap = 0m
            };

            if (interestRateVariesOverTime)
            {
                model.InterestRates.AddRange(CreateValidVariableInterestRates(model.Id));
            }

            return model;
        }

        private static IEnumerable<InterestRate> CreateValidVariableInterestRates(int seedCapitalId)
        {
            var baseFromDate = DateTime.Now.Date;
            return new[]
                   {
                       CreateVariableInterestRate(seedCapitalId, baseFromDate, baseFromDate.AddDays(6)),
                       CreateVariableInterestRate(seedCapitalId, baseFromDate.AddDays(7), baseFromDate.AddDays(13)),
                       CreateVariableInterestRate(seedCapitalId, baseFromDate.AddDays(14), baseFromDate.AddDays(20))
                   };
        }

        private static InterestRate CreateVariableInterestRate(int seedCapitalId, DateTime from,
            DateTime to)
        {
            return new InterestRate
            {
                From = from.Date,
                Id = NextVariableInterestRateId,
                Rate = 3.25m,
                SecurityId = seedCapitalId,
                To = to.Date
            };
        }

        private ISeedCapitalRepository GetRepositoryInstance()
        {
            try
            {
                return SeedCapitalRepository;
            }
            catch
            {
                return null;
            }
        }

        private static int _variableInterestRateId;

        private static int NextVariableInterestRateId
        {
            get { return ++_variableInterestRateId; }
        }

        #endregion
    }
}