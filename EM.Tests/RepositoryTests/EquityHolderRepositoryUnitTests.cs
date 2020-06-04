using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Entities;
using EM.Entities.Equityholders;
using EM.Entities.Repositories;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class EquityHolderRepositoryUnitTests
    {
        public class GetTaxDistributionsMethod
        {
            [Fact(DisplayName = "Returns empty list when profit interest feature is not enabled")]
            [Trait("TestCategory", "UnitTest")]
            public void GetsEmptyListWhenFeatureNotEnabled()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<int>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: false, false, null));

                EquityHolderRepository uut = CreateEquityHolderRepository(featureRepo: featureRepo);

                // Act
                List<TaxDistributionEntry> result = uut.GetTaxDistributions(42, 500);

                // Assert
                Assert.NotNull(result);
                Assert.Empty(result);
            }

            [Fact(DisplayName = "Returns correct tax distributions")]
            [Trait("TestCategory", "UnitTest")]
            public void GetsCorrectTaxDistributionRecords()
            {
                // Arrange
                int companyId = 400;
                int participantId = 42;

                var participant = new EMS_EQUITYHOLDER()
                {
                    EQUITYHOLDERID = participantId,
                    COMPANYID = companyId
                };

                var wrongParticipant = new EMS_EQUITYHOLDER()
                {
                    EQUITYHOLDERID = participantId + 10,
                    COMPANYID = companyId
                };

                var taxDistributions = new List<EMS_EQH_TAX_DISTRIBUTION>()
                {
                    ArrangeTaxDistribution(participant, 1, 10000, new DateTime(2020, 1, 1)),
                    ArrangeTaxDistribution(participant, 2, 20000, new DateTime(2020, 2, 2)),
                    ArrangeTaxDistribution(participant, 3, 30000, new DateTime(2020, 3, 3)),
                    ArrangeTaxDistribution(wrongParticipant, 4, 10000, new DateTime(2019, 1, 1))
                };

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, taxDistributions);

                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, companyId)
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                EquityHolderRepository uut = CreateEquityHolderRepository(
                    db: db,
                    featureRepo: featureRepo);

                // Act
                List<TaxDistributionEntry> result = uut.GetTaxDistributions(participantId, companyId);

                // Assert
                Assert.NotNull(result);
                Assert.NotEmpty(result);
                Assert.Equal(3, result.Count);
            }
        }

        public class CreateTaxDistributionMethod
        {
            [Fact(DisplayName = "Returns error if profit interest feature is not enabled")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsErrorIfFeatureNotEnabled()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<int>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: false, false, null));

                EquityHolderRepository uut = CreateEquityHolderRepository(featureRepo: featureRepo);

                // Act
                ISaveResult result = uut.CreateTaxDistribution(10, 20, null, 30);

                // Assert
                Assert.False(result.Successful);
                Assert.Contains(result.Errors, err => err == "Profit interest features are not enabled");
            }

            [Fact(DisplayName = "Returns error if a duplicate tax distribution already exists")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsErrorForDuplicateTaxDistribution()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<int>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                int participantId = 50;
                int companyId = 600;
                decimal distAmount = 45000;
                DateTime distDate = new DateTime(2015, 2, 9);

                var existingTransaction = new EMS_EQH_TAX_DISTRIBUTION()
                {
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                    {
                        EQUITYHOLDERID = participantId,
                        COMPANYID = companyId
                    },
                    DISTRIBUTIONAMOUNT = distAmount,
                    DISTRIBUTIONDATE = distDate
                };

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, existingTransaction);

                EquityHolderRepository uut = CreateEquityHolderRepository(db: db, featureRepo: featureRepo);

                var newTaxDistribution = new TaxDistributionEntry()
                {
                    DistributionAmount = distAmount,
                    DistributionDate = distDate
                };

                // Act
                ISaveResult result = uut.CreateTaxDistribution(participantId, companyId, newTaxDistribution, 0);

                // Assert
                Assert.NotNull(result);
                Assert.False(result.Successful);
                Assert.Contains(result.Errors, err => err == "A distribution with this date and amount already exists");
            }

            [Fact(DisplayName = "Returns error if a duplicate tax distribution already exists")]
            [Trait("TestCategory", "UnitTest")]
            public void X()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<int>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, new List<EMS_EQH_TAX_DISTRIBUTION>());

                // Act


                // Assert

            }
        }

        protected static EMS_EQH_TAX_DISTRIBUTION ArrangeTaxDistribution(
                EMS_EQUITYHOLDER participant,
                int id,
                decimal distributionAmount,
                DateTime distributionDate)
        {
            return new EMS_EQH_TAX_DISTRIBUTION()
            {
                ID = id,
                DISTRIBUTIONAMOUNT = distributionAmount,
                DISTRIBUTIONDATE = distributionDate,
                EMS_EQUITYHOLDER = participant,
                EQUITYHOLDERID = participant.EQUITYHOLDERID
            };
        }

        protected static EquityHolderRepository CreateEquityHolderRepository(
            IOracleContext db = null,
            IEquityHolderValidationRepository validationRepo = null,
            IBrokerRepository brokerRepo = null,
            IFeatureRepository featureRepo = null)
        {
            return new EquityHolderRepository(
                databaseContext: db,
                equityHolderValidationRepo: validationRepo,
                brokerRepository: brokerRepo,
                featureRepo: featureRepo);
        }
    }
}
