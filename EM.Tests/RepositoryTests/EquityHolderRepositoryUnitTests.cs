using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Entities;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Equityholders;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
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
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: false, false, null));

                EquityHolderRepository uut = CreateEquityHolderRepository(featureRepo: featureRepo);

                // Act
                List<TaxDistributionEntry> result = uut.GetTaxDistributions(42, 500);

                // Assert
                result.Should().NotBeNull();
                result.Should().BeEmpty();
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
                    .WithMockData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, taxDistributions);

                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, companyId)
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                EquityHolderRepository uut = CreateEquityHolderRepository(
                    db: db,
                    featureRepo: featureRepo);

                // Act
                List<TaxDistributionEntry> result = uut.GetTaxDistributions(participantId, companyId);

                // Assert
                result.Should().NotBeNull();
                result.Should().NotBeEmpty();
                result.Should().HaveCount(3);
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
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: false, false, null));

                EquityHolderRepository uut = CreateEquityHolderRepository(featureRepo: featureRepo);

                // Act
                ISaveResult result = uut.CreateTaxDistribution(10, 20, null, 30);

                // Assert
                result.Successful.Should().BeFalse();
                result.Errors.Should().Contain(err => err == "Profit interest features are not enabled");
            }

            [Fact(DisplayName = "Returns error if a duplicate tax distribution already exists")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsErrorForDuplicateTaxDistribution()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                int participantId = 50;
                int companyId = 600;
                decimal distAmount = 45000;
                DateTime distDate = new DateTime(2015, 2, 9);

                var participant = new EMS_EQUITYHOLDER()
                {
                    EQUITYHOLDERID = participantId,
                    COMPANYID = companyId
                };

                EMS_EQH_TAX_DISTRIBUTION existingTransaction = ArrangeTaxDistribution(participant, 1, distAmount, distDate);

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithMockData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, existingTransaction);

                EquityHolderRepository uut = CreateEquityHolderRepository(db: db, featureRepo: featureRepo);

                var newTaxDistribution = new TaxDistributionEntry()
                {
                    DistributionAmount = distAmount,
                    DistributionDate = distDate
                };

                // Act
                ISaveResult result = uut.CreateTaxDistribution(participantId, companyId, newTaxDistribution, 0);

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeFalse();
                result.Errors.Should().Contain(err => err == "A distribution with this date and amount already exists");
            }

            [Fact(DisplayName = "Returns an error if a database error occurs")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsErrorIfDatabaseErrorOrccurs()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithMockSequence("SEQ_EMS_EQH_TAX_DIST")
                    .WithMockData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, new List<EMS_EQH_TAX_DISTRIBUTION>());
                db.SaveChanges().Returns(_ => throw new Exception("Testing exception"));

                EquityHolderRepository uut = CreateEquityHolderRepository(
                    db: db,
                    featureRepo: featureRepo);

                var newTaxDist = new TaxDistributionEntry()
                {
                    DistributionAmount = 10000,
                    DistributionDate = new DateTime(2020, 1, 1)
                };

                // Act
                ISaveResult result = uut.CreateTaxDistribution(100, 450, newTaxDist, 0);

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeFalse();
                result.Errors.Should().Contain(err => err == "Database error during save operation.");
            }

            [Fact(DisplayName = "Result is correct when save is successful")]
            [Trait("TestCategory", "UnitTest")]
            public void ResultIsCorrectWhenSaveWorks()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithMockSequence("SEQ_EMS_EQH_TAX_DIST")
                    .WithMockData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, new List<EMS_EQH_TAX_DISTRIBUTION>());

                EquityHolderRepository uut = CreateEquityHolderRepository(
                    db: db,
                    featureRepo: featureRepo);

                var newTaxDist = new TaxDistributionEntry()
                {
                    DistributionAmount = 10000,
                    DistributionDate = new DateTime(2020, 1, 1)
                };

                // Act
                ISaveResult result = uut.CreateTaxDistribution(100, 450, newTaxDist, 0);

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeTrue();
                result.RecordsChanged.Should().Be(1);
                result.CreatedIds.Should().HaveCount(1);
            }
        }

        public class UpdateTaxDistributionMethod
        {
            [Fact(DisplayName = "Returns error if profit interest feature is not enabled")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsErrorIfFeatureNotEnabled()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: false, false, null));

                EquityHolderRepository uut = CreateEquityHolderRepository(featureRepo: featureRepo);

                // Act
                ISaveResult result = uut.UpdateTaxDistribution(10, 200, null, 0);

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeFalse();
                result.Errors.Should().Contain(err => err == "Profit interest features are not enabled");
            }

            [Fact(DisplayName = "Returns error if update would be a duplicate of another tax distribution")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsErrorIfDuplicateTaxDIstribution()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                int participantId = 45;
                int companyId = 500;
                decimal distAmount = 10000;
                DateTime distDate = new DateTime(2018, 6, 24);
                EMS_EQUITYHOLDER participant = new EMS_EQUITYHOLDER()
                {
                    EQUITYHOLDERID = participantId,
                    COMPANYID = companyId
                };

                List<EMS_EQH_TAX_DISTRIBUTION> existingDistributions = new List<EMS_EQH_TAX_DISTRIBUTION>()
                {
                    ArrangeTaxDistribution(participant, 10, distAmount, distDate),
                    // We'll attempt to update this record so it's a duplicate with the one above
                    ArrangeTaxDistribution(participant, 20, distAmount + 1000, distDate.AddMinutes(1))
                };

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithMockData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, existingDistributions);

                EquityHolderRepository uut = CreateEquityHolderRepository(
                    db: db,
                    featureRepo: featureRepo);

                TaxDistributionEntry updatedTaxDist = new TaxDistributionEntry()
                {
                    Id = 20,
                    DistributionAmount = distAmount,
                    DistributionDate = distDate
                };

                // Act
                ISaveResult result = uut.UpdateTaxDistribution(participantId, companyId, updatedTaxDist, 0);

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeFalse();
                result.Errors.Should().Contain(err => err == "A distribution with this date and amount already exists");
            }

            [Fact(DisplayName = "Returns error if target distribution does not exist")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsErrorIfDistributionDoesNotExist()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithMockData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, new List<EMS_EQH_TAX_DISTRIBUTION>());

                EquityHolderRepository uut = CreateEquityHolderRepository(
                    db: db,
                    featureRepo: featureRepo);

                TaxDistributionEntry updatedDist = new TaxDistributionEntry()
                {
                    Id = 10,
                    DistributionAmount = 10000,
                    DistributionDate = new DateTime(2020, 1, 8)
                };

                // Act
                ISaveResult result = uut.UpdateTaxDistribution(20, 500, updatedDist, 0);

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeFalse();
                result.Errors.Should().Contain(err => err == "Tax distribution record no longer exists");
            }

            [Fact(DisplayName = "Returns error when a database error occurs")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsErrorForDatabaseError()
            {
                // Arrange
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                int participantId = 40;
                int companyId = 800;
                EMS_EQUITYHOLDER participant = new EMS_EQUITYHOLDER()
                {
                    EQUITYHOLDERID = participantId,
                    COMPANYID = companyId
                };
                var existingDistributions = new List<EMS_EQH_TAX_DISTRIBUTION>()
                {
                    ArrangeTaxDistribution(participant, 11, 10000, new DateTime(2015, 6, 16))
                };

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithMockData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, existingDistributions);
                db.SaveChanges().Returns(_ => throw new Exception("Testing exception"));

                EquityHolderRepository uut = CreateEquityHolderRepository(
                    db: db,
                    featureRepo: featureRepo);

                TaxDistributionEntry updatedDist = new TaxDistributionEntry()
                {
                    Id = 11,
                    DistributionAmount = 20000,
                    DistributionDate = new DateTime(2015, 6, 16)
                };

                // Act
                ISaveResult result = uut.UpdateTaxDistribution(participantId, companyId, updatedDist, 0);

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeFalse();
                result.Errors.Should().Contain(err => err == "Database error during save operation.");
            }

            [Fact(DisplayName = "Result is correct when update is successful")]
            [Trait("TestCategory", "UnitTest")]
            public void ResultIsCorrectAfterSuccessfulUpdate()
            {
                IFeatureRepository featureRepo = Substitute.For<IFeatureRepository>();
                featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                int participantId = 40;
                int companyId = 800;
                decimal newDistAmount = 50000;

                EMS_EQUITYHOLDER participant = new EMS_EQUITYHOLDER()
                {
                    EQUITYHOLDERID = participantId,
                    COMPANYID = companyId
                };
                var existingDistributions = new List<EMS_EQH_TAX_DISTRIBUTION>()
                {
                    ArrangeTaxDistribution(participant, 10, 10000, new DateTime(2015, 5, 16)),
                    ArrangeTaxDistribution(participant, 11, 10000, new DateTime(2015, 6, 16))
                };

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithMockData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, existingDistributions);

                EquityHolderRepository uut = CreateEquityHolderRepository(
                    db: db,
                    featureRepo: featureRepo);

                TaxDistributionEntry updatedDist = new TaxDistributionEntry()
                {
                    Id = 11,
                    DistributionAmount = newDistAmount,
                    DistributionDate = new DateTime(2015, 6, 16)
                };

                // Act
                ISaveResult result = uut.UpdateTaxDistribution(participantId, companyId, updatedDist, 0);

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeTrue();
                result.RecordsChanged.Should().Be(1);
            }
        }

        public class DeleteTaxDistributionsMethod
        {
            private readonly IOracleContext _db;
            private readonly IFeatureRepository _featureRepo;

            public DeleteTaxDistributionsMethod()
            {
                _db = Substitute.For<IOracleContext>();
                _featureRepo = Substitute.For<IFeatureRepository>();
            }

            [Fact(DisplayName = "Returns error if profit interest feature is not enabled")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsErrorIfFeatureIsNotEnabled()
            {
                // Arrange
                _featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: false, false, null));

                EquityHolderRepository uut = CreateEquityHolderRepository(featureRepo: _featureRepo);

                // Act
                ISaveResult result = uut.DeleteTaxDistributions(10, 200, null);

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeFalse();
                result.Errors.Should().Contain(err => err == "Profit interest features are not enabled");
            }

            [Fact(DisplayName = "Returns error when database error occurs")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsErrorWhenDatabaseErrorOccurs()
            {
                // Arrange
                _featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                int participantId = 80;
                int companyId = 600;
                var participant = new EMS_EQUITYHOLDER()
                {
                    EQUITYHOLDERID = participantId,
                    COMPANYID = companyId
                };

                var taxDistributions = new List<EMS_EQH_TAX_DISTRIBUTION>()
                {
                    ArrangeTaxDistribution(participant, 10, 10000, new DateTime(2018, 1, 1)),
                    ArrangeTaxDistribution(participant, 11, 20000, new DateTime(2018, 2, 1)),
                    ArrangeTaxDistribution(participant, 12, 30000, new DateTime(2018, 3, 1)),
                    ArrangeTaxDistribution(participant, 13, 40000, new DateTime(2018, 4, 1)),
                    ArrangeTaxDistribution(participant, 14, 50000, new DateTime(2018, 5, 1))
                };

                _db.WithMockData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, taxDistributions);
                _db.SaveChanges().Returns(_ => throw new Exception("Testing exception"));

                EquityHolderRepository uut = CreateEquityHolderRepository(
                    db: _db,
                    featureRepo: _featureRepo);

                // Act
                ISaveResult result = uut.DeleteTaxDistributions(participantId, companyId, new decimal[] { 11, 12, 14 });

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeFalse();
                result.Errors.Should().Contain(err => err == "Database error during delete operation.");
            }

            [Fact(DisplayName = "Returns correct result when delete operation works")]
            [Trait("TestCategory", "UnitTest")]
            public void ReturnsCorrectResultAfterSuccessfulDeletion()
            {
                // Arrange
                _featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, Arg.Any<decimal>())
                    .Returns(new IsFeatureEnabledResult(null, enabled: true, false, null));

                int participantId = 80;
                int companyId = 600;
                var participant = new EMS_EQUITYHOLDER()
                {
                    EQUITYHOLDERID = participantId,
                    COMPANYID = companyId
                };

                var taxDistributions = new List<EMS_EQH_TAX_DISTRIBUTION>()
                {
                    ArrangeTaxDistribution(participant, 10, 10000, new DateTime(2018, 1, 1)),
                    ArrangeTaxDistribution(participant, 11, 20000, new DateTime(2018, 2, 1)),
                    ArrangeTaxDistribution(participant, 12, 30000, new DateTime(2018, 3, 1)),
                    ArrangeTaxDistribution(participant, 13, 40000, new DateTime(2018, 4, 1)),
                    ArrangeTaxDistribution(participant, 14, 50000, new DateTime(2018, 5, 1))
                };

                _db.WithMockData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, taxDistributions);

                EquityHolderRepository uut = CreateEquityHolderRepository(
                    db: _db,
                    featureRepo: _featureRepo);

                // Act
                ISaveResult result = uut.DeleteTaxDistributions(participantId, companyId, new decimal[] { 11, 12, 14 });

                // Assert
                result.Should().NotBeNull();
                result.Successful.Should().BeTrue();
                result.RecordsChanged.Should().BeGreaterThan(0);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class GetLatestAsOf10b51
        {
            [Theory]
            [InlineData(1999, true, false)]     // no match b/c too far in the past - return 'N'
            [InlineData(1999, false, false)]    // no match b/c too far in the past - return 'N'
            [InlineData(2015, true, false)]     // match previous 'N' b/c not latest
            [InlineData(2015, false, false)]    // match previous 'N' b/c not latest
            [InlineData(2020, true, true)]      // match latest 'Y'
            [InlineData(2020, false, false)]    // match latest 'N'
            [InlineData(2030, true, true)]      // match latest 'Y' in the future
            [InlineData(2030, false, false)]    // match latest 'N' in the future
            public void HandleAsOfDates(int asOfYear, bool latestValue, bool expected)
            {
                DateTime asOfDate = new DateTime(asOfYear, 1, 1);
                int eqHolderId = 1;
                int companyId = 2;

                EMS_EQUITYHOLDER eqHolder = new EMS_EQUITYHOLDER
                {
                    COMPANYID = companyId,
                    EQUITYHOLDERID = eqHolderId
                };
                var mockedData = new[]
                {
                    new EMS_EQUITYHOLDER_DATA
                    {
                        ASOFDATE = new DateTime(2000, 1, 1),
                        FLAG10B51 = "N",
                        EMS_EQUITYHOLDER = eqHolder
                    },
                    new EMS_EQUITYHOLDER_DATA
                    {
                        ASOFDATE = new DateTime(2010, 1, 1),
                        FLAG10B51 = "N",
                        EMS_EQUITYHOLDER = eqHolder
                    },
                    new EMS_EQUITYHOLDER_DATA
                    {
                        ASOFDATE = new DateTime(2020, 1, 1),
                        FLAG10B51 = latestValue ? "Y" : "N",
                        EMS_EQUITYHOLDER = eqHolder
                    }
                };
                var ctxSub = Substitute.For<IOracleContext>();
                ctxSub.WithMockData(ctx => ctx.EMS_EQUITYHOLDER_DATA, mockedData);

                var uut = CreateEquityHolderRepository(db: ctxSub);
                var actual = uut.GetLatestAsOf10b51(eqHolderId, companyId, asOfDate);

                Assert.Equal(expected, actual.Value);
                Assert.True(actual.AsOfDate <= asOfDate);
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
            IFeatureRepository featureRepo = null,
            IUserManagementRepository usermanagementRepo = null,
            ILongSharesQueryFactory longSharesQuery = null)
        {
            return new EquityHolderRepository(
                databaseContext: db,
                equityHolderValidationRepo: validationRepo,
                brokerRepository: brokerRepo,
                userManagementRepository: usermanagementRepo,
                featureRepo: featureRepo,
                longSharesQuery: longSharesQuery);
        }
    }
}
