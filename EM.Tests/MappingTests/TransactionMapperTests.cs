using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using EM.Tests.Fixtures;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class TransactionMapperTests
    {
        public TransactionMapperTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void AwardToDTOMappingTest()
        {

            var award = new InterimAward
            {
                Id = 12345,
                AwardNumber = "111222333",
                EquityholderId = 12346,
                Name="Krishna, Vinay",
                AwardType = "RSA",
                RestrictedStockTypeCode = "A",
                AwardDate = new DateTime(2016, 11, 15),
                SharesGranted = 500,
                VestDate = new DateTime(2016, 11, 16),
                SuspensionReleaseDate = new DateTime(2016, 11, 17),
                GrantAcceptanceReleaseDate = new DateTime(2016, 11, 18),
                DeferredDate = new DateTime(2016, 11, 19),
                RetirementEligibilityDate = null,
                StockOptionPlanName = "tesla motors stock option plan",
                Relationship = "Non Employee",
                EquityholderStatus = "Active",
                Country= "United States",
                Subsidiary= "New Subsidiary",
                Branch = "Pleasonton Branch",
                Labels = "Label1, Label2, Label3"
            };

            var dto = Mapper.Map<InterimAwardDTO>(award);
            Assert.NotNull(award);
            Assert.Equal(award.Id, dto.Id);
            Assert.Equal(award.AwardNumber, dto.AwardNumber);
            Assert.Equal(award.EquityholderId, dto.EquityholderId);
            Assert.Equal(award.Name, dto.Name);
            Assert.Equal(award.AwardType, dto.AwardType);
            Assert.Equal(award.RestrictedStockTypeCode, dto.RestrictedStockTypeCode);
            Assert.Equal(award.AwardDate, dto.AwardDate);
            Assert.Equal(award.SharesGranted, dto.SharesGranted);
            Assert.Equal(award.VestDate, dto.VestDate);
            Assert.Equal(award.SuspensionReleaseDate, dto.SuspensionReleaseDate);
            Assert.Equal(award.GrantAcceptanceReleaseDate, dto.GrantAcceptanceReleaseDate);
            Assert.Equal(award.DeferredDate, dto.DeferredDate);
            Assert.Null(dto.RetirementEligibilityDate);
            Assert.Equal(award.RetirementEligibilityDate, dto.RetirementEligibilityDate);
            Assert.Equal(award.StockOptionPlanName, dto.StockOptionPlanName);
            Assert.Equal(award.Relationship, dto.Relationship);
            Assert.Equal(award.EquityholderStatus, dto.EquityholderStatus);
            Assert.Equal(award.Country, dto.Country);
            Assert.Equal(award.Subsidiary, dto.Subsidiary);
            Assert.Equal(award.Branch, dto.Branch);
            Assert.Equal(award.Labels, dto.Labels);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void AwardTempTaxableEventDTOMappingTest()
        {
            var awardTaxableEvent = new AwardTempTaxableEvent
            {
                RsTaxableEventId = 12345,
                RsAwardId = 12346,
                RsuDeferralId = 12347,
                EventDate = new DateTime(2016, 11, 15),
                RsTaxEventTypeCode = "A",
                SharesTaxed = 500,
                SharesWithHeldForTaxes = 50,
                SecurityIssueId = 12348,
                DeSharesTaxed = 100
            };

            var dto = Mapper.Map<AwardTempTaxableEventDTO>(awardTaxableEvent);
            Assert.NotNull(dto);
            Assert.Equal(awardTaxableEvent.RsTaxableEventId, dto.RsTaxableEventId);
            Assert.Equal(awardTaxableEvent.RsAwardId, dto.RsAwardId);
            Assert.Equal(awardTaxableEvent.RsuDeferralId, dto.RsuDeferralId);
            Assert.Equal(awardTaxableEvent.EventDate, dto.EventDate);
            Assert.Equal(awardTaxableEvent.RsTaxEventTypeCode, dto.RsTaxEventTypeCode);
            Assert.Equal(awardTaxableEvent.SharesTaxed, dto.SharesTaxed);
            Assert.Equal(awardTaxableEvent.SharesWithHeldForTaxes, dto.SharesWithHeldForTaxes);
            Assert.Equal(awardTaxableEvent.SecurityIssueId, dto.SecurityIssueId);
            Assert.Equal(awardTaxableEvent.DeSharesTaxed, dto.DeSharesTaxed);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void AwardTempSecurityIssueDTOMappingTest()
        {
            var awardSecurity = new AwardTempSecurityIssue
            {
                RsAwardId = 12345,
                EquityholderId = 12346,
                NumberOfShares = 500,
                IssueDate = new DateTime(2016, 11, 15),
                SecurityIssueId = null
            };

            var dto = Mapper.Map<AwardTempSecurityIssueDTO>(awardSecurity);
            Assert.NotNull(dto);
            Assert.Equal(awardSecurity.RsAwardId, dto.RsAwardId);
            Assert.Equal(awardSecurity.EquityholderId, dto.EquityholderId);
            Assert.Equal(awardSecurity.NumberOfShares, dto.NumberOfShares);
            Assert.Equal(awardSecurity.IssueDate, dto.IssueDate);
            Assert.Null(dto.SecurityIssueId);
            Assert.Equal(awardSecurity.SecurityIssueId, dto.SecurityIssueId);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void AwardTempRsuDeferralDTOMappingTest()
        {
            var awardRsuDeferral = new AwardTempRsuDeferral
            {
                RsuDeferralId = 12345,
                RsAwardId = 12346,
                DateCreated = new DateTime(2016, 11, 15),
                SharesDeferred = 100,
                DeferredDate = null,
                SecurityIssueId = null,
                DesharesDeferred = 50
            };

            var dto = Mapper.Map<AwardTempRsuDeferralDTO>(awardRsuDeferral);
            Assert.NotNull(dto);
            Assert.Equal(awardRsuDeferral.RsuDeferralId, dto.RsuDeferralId);
            Assert.Equal(awardRsuDeferral.RsAwardId, dto.RsAwardId);
            Assert.Equal(awardRsuDeferral.DateCreated, dto.DateCreated);
            Assert.Equal(awardRsuDeferral.SharesDeferred, dto.SharesDeferred);
            Assert.Null(dto.DeferredDate);
            Assert.Equal(awardRsuDeferral.DeferredDate, dto.DeferredDate);
            Assert.Null(dto.SecurityIssueId);
            Assert.Equal(awardRsuDeferral.SecurityIssueId, dto.SecurityIssueId);
            Assert.Equal(awardRsuDeferral.DesharesDeferred, dto.DesharesDeferred);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void AwardTempDataDTOMappingTest()
        {
            var awardTaxableEvent = new AwardTempTaxableEvent
            {
                RsTaxableEventId = 12345,
                RsAwardId = 12346,
                RsuDeferralId = 12347,
                EventDate = new DateTime(2016, 11, 15),
                RsTaxEventTypeCode = "A",
                SharesTaxed = 500,
                SharesWithHeldForTaxes = 50,
                SecurityIssueId = 12348,
                DeSharesTaxed = 100
            };

            var awardSecurity = new AwardTempSecurityIssue
            {
                RsAwardId = 12345,
                EquityholderId = 12346,
                NumberOfShares = 500,
                IssueDate = new DateTime(2016, 11, 15),
                SecurityIssueId = null
            };

            var awardRsuDeferral = new AwardTempRsuDeferral
            {
                RsuDeferralId = 12345,
                RsAwardId = 12346,
                DateCreated = new DateTime(2016, 11, 15),
                SharesDeferred = 100,
                DeferredDate = null,
                SecurityIssueId = null,
                DesharesDeferred = 50
            };

            var awardData = new AwardTempData
            {
                AwardTempTaxableEvents = new List<AwardTempTaxableEvent> { awardTaxableEvent},
                AwardTempSecurityIssues = new List<AwardTempSecurityIssue> { awardSecurity},
                AwardTempRsuDeferrals = new List<AwardTempRsuDeferral> { awardRsuDeferral}
            };

            var mainDto = Mapper.Map<AwardTempDataDTO>(awardData);
            Assert.NotNull(mainDto);
            Assert.NotNull(mainDto.AwardTempTaxableEvents);
            Assert.NotNull(mainDto.AwardTempSecurityIssues);
            Assert.NotNull(mainDto.AwardTempRsuDeferrals);
            Assert.True(mainDto.AwardTempTaxableEvents.Any());
            Assert.True(mainDto.AwardTempSecurityIssues.Any());
            Assert.True(mainDto.AwardTempRsuDeferrals.Any());

            mainDto.AwardTempTaxableEvents.ForEach(dto =>
            {
                Assert.NotNull(dto);
                Assert.Equal(awardTaxableEvent.RsTaxableEventId, dto.RsTaxableEventId);
                Assert.Equal(awardTaxableEvent.RsAwardId, dto.RsAwardId);
                Assert.Equal(awardTaxableEvent.RsuDeferralId, dto.RsuDeferralId);
                Assert.Equal(awardTaxableEvent.EventDate, dto.EventDate);
                Assert.Equal(awardTaxableEvent.RsTaxEventTypeCode, dto.RsTaxEventTypeCode);
                Assert.Equal(awardTaxableEvent.SharesTaxed, dto.SharesTaxed);
                Assert.Equal(awardTaxableEvent.SharesWithHeldForTaxes, dto.SharesWithHeldForTaxes);
                Assert.Equal(awardTaxableEvent.SecurityIssueId, dto.SecurityIssueId);
                Assert.Equal(awardTaxableEvent.DeSharesTaxed, dto.DeSharesTaxed);
            });

            mainDto.AwardTempSecurityIssues.ForEach(dto =>
            {
                Assert.NotNull(dto);
                Assert.Equal(awardSecurity.RsAwardId, dto.RsAwardId);
                Assert.Equal(awardSecurity.EquityholderId, dto.EquityholderId);
                Assert.Equal(awardSecurity.NumberOfShares, dto.NumberOfShares);
                Assert.Equal(awardSecurity.IssueDate, dto.IssueDate);
                Assert.Null(dto.SecurityIssueId);
                Assert.Equal(awardSecurity.SecurityIssueId, dto.SecurityIssueId);
            });

            mainDto.AwardTempRsuDeferrals.ForEach(dto =>
            {
                Assert.NotNull(dto);
                Assert.Equal(awardRsuDeferral.RsuDeferralId, dto.RsuDeferralId);
                Assert.Equal(awardRsuDeferral.RsAwardId, dto.RsAwardId);
                Assert.Equal(awardRsuDeferral.DateCreated, dto.DateCreated);
                Assert.Equal(awardRsuDeferral.SharesDeferred, dto.SharesDeferred);
                Assert.Null(dto.DeferredDate);
                Assert.Equal(awardRsuDeferral.DeferredDate, dto.DeferredDate);
                Assert.Null(dto.SecurityIssueId);
                Assert.Equal(awardRsuDeferral.SecurityIssueId, dto.SecurityIssueId);
                Assert.Equal(awardRsuDeferral.DesharesDeferred, dto.DesharesDeferred);
            });

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ProcessAwardDTOMappingWithMarkepPriceMessageTrueAndPlanWithoutFmvRecordMessageFalseTest()
        {
            var award = new InterimAward
            {
                Id = 12345,
                AwardNumber = "111222333",
                EquityholderId = 12346,
                Name = "Krishna, Vinay",
                AwardType = "RSA",
                RestrictedStockTypeCode = "A",
                AwardDate = new DateTime(2016, 11, 15),
                SharesGranted = 500,
                VestDate = new DateTime(2016, 11, 16),
                SuspensionReleaseDate = new DateTime(2016, 11, 17),
                GrantAcceptanceReleaseDate = new DateTime(2016, 11, 18),
                DeferredDate = new DateTime(2016, 11, 19),
                RetirementEligibilityDate = null,
                StockOptionPlanName = "tesla motors stock option plan",
                Relationship = "Non Employee",
                EquityholderStatus = "Active",
                Country = "United States",
                Subsidiary = "New Subsidiary",
                Branch = "Pleasonton Branch",
                Labels = "Label1, Label2, Label3"
            };

            var awardTaxableEvent = new AwardTempTaxableEvent
            {
                RsTaxableEventId = 12345,
                RsAwardId = 12346,
                RsuDeferralId = 12347,
                EventDate = new DateTime(2016, 11, 15),
                RsTaxEventTypeCode = "A",
                SharesTaxed = 500,
                SharesWithHeldForTaxes = 50,
                SecurityIssueId = 12348,
                DeSharesTaxed = 100
            };

            var awardSecurity = new AwardTempSecurityIssue
            {
                RsAwardId = 12345,
                EquityholderId = 12346,
                NumberOfShares = 500,
                IssueDate = new DateTime(2016, 11, 15),
                SecurityIssueId = null
            };

            var awardRsuDeferral = new AwardTempRsuDeferral
            {
                RsuDeferralId = 12345,
                RsAwardId = 12346,
                DateCreated = new DateTime(2016, 11, 15),
                SharesDeferred = 100,
                DeferredDate = null,
                SecurityIssueId = null,
                DesharesDeferred = 50
            };

            var awardData = new AwardTempData
            {
                AwardTempTaxableEvents = new List<AwardTempTaxableEvent> { awardTaxableEvent },
                AwardTempSecurityIssues = new List<AwardTempSecurityIssue> { awardSecurity },
                AwardTempRsuDeferrals = new List<AwardTempRsuDeferral> { awardRsuDeferral }
            };

            var marketPriceZeroes = new List<DateTime> {new DateTime(2015, 11, 10), new DateTime(2015, 11, 20)};


            var processAward = new ProcessInterimAward
            {
                Awards = new List<InterimAward> { award },
                //AwardTempData = awardData,
                MarketPriceZeros = marketPriceZeroes,
                IsPlansWithoutFmvRecords = false,
                OverrideEventDate = new DateTime(2015,11, 01),
                OverrideTaxCompensationFmv = 100,
                OverrideWhtcFmv = 200,
                RsTaxEventTypeCode = "NV"
            };

            var mainDto = Mapper.Map<ProcessInterimAwardDTO>(processAward);
            Assert.NotNull(mainDto);
            Assert.NotNull(mainDto.Awards);
            //Assert.NotNull(mainDto.AwardTempData);
            Assert.NotNull(mainDto.MarketPriceZeros);
            Assert.True(mainDto.Awards.Any());
            Assert.True(mainDto.MarketPriceZeros.Any());
            //Assert.NotNull(mainDto.AwardTempData.AwardTempTaxableEvents);
            //Assert.NotNull(mainDto.AwardTempData.AwardTempSecurityIssues);
            //Assert.NotNull(mainDto.AwardTempData.AwardTempRsuDeferrals);
            //Assert.True(mainDto.AwardTempData.AwardTempTaxableEvents.Any());
            //Assert.True(mainDto.AwardTempData.AwardTempSecurityIssues.Any());
            //Assert.True(mainDto.AwardTempData.AwardTempRsuDeferrals.Any());
            //Assert.True(!string.IsNullOrEmpty(mainDto.MarketpriceZeroMessage));
            Assert.Equal(@"No Market Price exist for the following date(s).  Processing cannot occur until a Market Price has been entered for the following date(s):", mainDto.MarketpriceZeroMessage);
            Assert.Equal(processAward.IsPlansWithoutFmvRecords, mainDto.IsPlansWithoutFmvRecords);
            Assert.True(string.IsNullOrEmpty(mainDto.PlansWithoutFmvRecordsMessage));

            Assert.NotNull(mainDto.OverrideEventDate);
            Assert.NotNull(mainDto.OverrideTaxCompensationFmv);
            Assert.NotNull(mainDto.OverrideWhtcFmv);

            Assert.Equal(processAward.OverrideEventDate, mainDto.OverrideEventDate);
            Assert.Equal(processAward.OverrideTaxCompensationFmv, mainDto.OverrideTaxCompensationFmv);
            Assert.Equal(processAward.OverrideWhtcFmv, mainDto.OverrideWhtcFmv);

            Assert.Equal(processAward.RsTaxEventTypeCode, mainDto.RsTaxEventTypeCode);

            mainDto.Awards.ForEach(dto =>
            {
                Assert.NotNull(award);
                Assert.Equal(award.Id, dto.Id);
                Assert.Equal(award.AwardNumber, dto.AwardNumber);
                Assert.Equal(award.EquityholderId, dto.EquityholderId);
                Assert.Equal(award.Name, dto.Name);
                Assert.Equal(award.AwardType, dto.AwardType);
                Assert.Equal(award.RestrictedStockTypeCode, dto.RestrictedStockTypeCode);
                Assert.Equal(award.AwardDate, dto.AwardDate);
                Assert.Equal(award.SharesGranted, dto.SharesGranted);
                Assert.Equal(award.VestDate, dto.VestDate);
                Assert.Equal(award.SuspensionReleaseDate, dto.SuspensionReleaseDate);
                Assert.Equal(award.GrantAcceptanceReleaseDate, dto.GrantAcceptanceReleaseDate);
                Assert.Equal(award.DeferredDate, dto.DeferredDate);
                Assert.Null(dto.RetirementEligibilityDate);
                Assert.Equal(award.RetirementEligibilityDate, dto.RetirementEligibilityDate);
                Assert.Equal(award.StockOptionPlanName, dto.StockOptionPlanName);
                Assert.Equal(award.Relationship, dto.Relationship);
                Assert.Equal(award.EquityholderStatus, dto.EquityholderStatus);
                Assert.Equal(award.Country, dto.Country);
                Assert.Equal(award.Subsidiary, dto.Subsidiary);
                Assert.Equal(award.Branch, dto.Branch);
                Assert.Equal(award.Labels, dto.Labels);
            });

            Assert.True(mainDto.MarketPriceZeros.Count == 2);
            Assert.Equal(mainDto.MarketPriceZeros.ElementAt(0), new DateTime(2015, 11, 10));
            Assert.Equal(mainDto.MarketPriceZeros.ElementAt(1), new DateTime(2015, 11, 20));

            //mainDto.AwardTempData.AwardTempTaxableEvents.ForEach(dto =>
            //{
            //    Assert.NotNull(dto);
            //    Assert.Equal(awardTaxableEvent.RsTaxableEventId, dto.RsTaxableEventId);
            //    Assert.Equal(awardTaxableEvent.RsAwardId, dto.RsAwardId);
            //    Assert.Equal(awardTaxableEvent.RsuDeferralId, dto.RsuDeferralId);
            //    Assert.Equal(awardTaxableEvent.EventDate, dto.EventDate);
            //    Assert.Equal(awardTaxableEvent.RsTaxEventTypeCode, dto.RsTaxEventTypeCode);
            //    Assert.Equal(awardTaxableEvent.SharesTaxed, dto.SharesTaxed);
            //    Assert.Equal(awardTaxableEvent.SharesWithHeldForTaxes, dto.SharesWithHeldForTaxes);
            //    Assert.Equal(awardTaxableEvent.SecurityIssueId, dto.SecurityIssueId);
            //    Assert.Equal(awardTaxableEvent.DeSharesTaxed, dto.DeSharesTaxed);
            //});

            //mainDto.AwardTempData.AwardTempSecurityIssues.ForEach(dto =>
            //{
            //    Assert.NotNull(dto);
            //    Assert.Equal(awardSecurity.RsAwardId, dto.RsAwardId);
            //    Assert.Equal(awardSecurity.EquityholderId, dto.EquityholderId);
            //    Assert.Equal(awardSecurity.NumberOfShares, dto.NumberOfShares);
            //    Assert.Equal(awardSecurity.IssueDate, dto.IssueDate);
            //    Assert.Null(dto.SecurityIssueId);
            //    Assert.Equal(awardSecurity.SecurityIssueId, dto.SecurityIssueId);
            //});

            //mainDto.AwardTempData.AwardTempRsuDeferrals.ForEach(dto =>
            //{
            //    Assert.NotNull(dto);
            //    Assert.Equal(awardRsuDeferral.RsuDeferralId, dto.RsuDeferralId);
            //    Assert.Equal(awardRsuDeferral.RsAwardId, dto.RsAwardId);
            //    Assert.Equal(awardRsuDeferral.DateCreated, dto.DateCreated);
            //    Assert.Equal(awardRsuDeferral.SharesDeferred, dto.SharesDeferred);
            //    Assert.Null(dto.DeferredDate);
            //    Assert.Equal(awardRsuDeferral.DeferredDate, dto.DeferredDate);
            //    Assert.Null(dto.SecurityIssueId);
            //    Assert.Equal(awardRsuDeferral.SecurityIssueId, dto.SecurityIssueId);
            //    Assert.Equal(awardRsuDeferral.DesharesDeferred, dto.DesharesDeferred);
            //});


        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ProcessAwardDTOMappingWithMarkepPriceMessageFalseAndPlanWithoutFmvRecordMessageTrueTest()
        {
            var award = new InterimAward
            {
                Id = 12345,
                AwardNumber = "111222333",
                EquityholderId = 12346,
                Name = "Krishna, Vinay",
                AwardType = "RSA",
                RestrictedStockTypeCode = "A",
                AwardDate = new DateTime(2016, 11, 15),
                SharesGranted = 500,
                VestDate = new DateTime(2016, 11, 16),
                SuspensionReleaseDate = new DateTime(2016, 11, 17),
                GrantAcceptanceReleaseDate = new DateTime(2016, 11, 18),
                DeferredDate = new DateTime(2016, 11, 19),
                RetirementEligibilityDate = null,
                StockOptionPlanName = "tesla motors stock option plan",
                Relationship = "Non Employee",
                EquityholderStatus = "Active",
                Country = "United States",
                Subsidiary = "New Subsidiary",
                Branch = "Pleasonton Branch",
                Labels = "Label1, Label2, Label3"
            };

            var awardTaxableEvent = new AwardTempTaxableEvent
            {
                RsTaxableEventId = 12345,
                RsAwardId = 12346,
                RsuDeferralId = 12347,
                EventDate = new DateTime(2016, 11, 15),
                RsTaxEventTypeCode = "A",
                SharesTaxed = 500,
                SharesWithHeldForTaxes = 50,
                SecurityIssueId = 12348,
                DeSharesTaxed = 100
            };

            var awardSecurity = new AwardTempSecurityIssue
            {
                RsAwardId = 12345,
                EquityholderId = 12346,
                NumberOfShares = 500,
                IssueDate = new DateTime(2016, 11, 15),
                SecurityIssueId = null
            };

            var awardRsuDeferral = new AwardTempRsuDeferral
            {
                RsuDeferralId = 12345,
                RsAwardId = 12346,
                DateCreated = new DateTime(2016, 11, 15),
                SharesDeferred = 100,
                DeferredDate = null,
                SecurityIssueId = null,
                DesharesDeferred = 50
            };

            var awardData = new AwardTempData
            {
                AwardTempTaxableEvents = new List<AwardTempTaxableEvent> { awardTaxableEvent },
                AwardTempSecurityIssues = new List<AwardTempSecurityIssue> { awardSecurity },
                AwardTempRsuDeferrals = new List<AwardTempRsuDeferral> { awardRsuDeferral }
            };



            var processAward = new ProcessInterimAward
            {
                Awards = new List<InterimAward> { award },
                //AwardTempData = awardData,
                IsPlansWithoutFmvRecords = true,
                OverrideEventDate = null,
                OverrideTaxCompensationFmv = null,
                OverrideWhtcFmv = null
            };

            var mainDto = Mapper.Map<ProcessInterimAwardDTO>(processAward);
            Assert.NotNull(mainDto);
            Assert.NotNull(mainDto.Awards);
            //Assert.NotNull(mainDto.AwardTempData);
            Assert.NotNull(mainDto.MarketPriceZeros);
            Assert.True(mainDto.Awards.Any());
            Assert.False(mainDto.MarketPriceZeros.Any());
            //Assert.NotNull(mainDto.AwardTempData.AwardTempTaxableEvents);
            //Assert.NotNull(mainDto.AwardTempData.AwardTempSecurityIssues);
            //Assert.NotNull(mainDto.AwardTempData.AwardTempRsuDeferrals);
            //Assert.True(mainDto.AwardTempData.AwardTempTaxableEvents.Any());
            //Assert.True(mainDto.AwardTempData.AwardTempSecurityIssues.Any());
            //Assert.True(mainDto.AwardTempData.AwardTempRsuDeferrals.Any());
            Assert.True(string.IsNullOrEmpty(mainDto.MarketpriceZeroMessage));
            Assert.Equal(processAward.IsPlansWithoutFmvRecords, mainDto.IsPlansWithoutFmvRecords);
            Assert.True(!string.IsNullOrEmpty(mainDto.PlansWithoutFmvRecordsMessage));
            Assert.Equal(@"Process Vesting cannot continue until ALL PLANS have FMV definitions set up at the plan level.  Please first go to Maintenance->Stock Incentive Plans and complete the FMV section for all plans.", mainDto.PlansWithoutFmvRecordsMessage);

            Assert.Null(mainDto.OverrideEventDate);
            Assert.Null(mainDto.OverrideTaxCompensationFmv);
            Assert.Null(mainDto.OverrideWhtcFmv);

            Assert.Equal(processAward.OverrideEventDate, mainDto.OverrideEventDate);
            Assert.Equal(processAward.OverrideTaxCompensationFmv, mainDto.OverrideTaxCompensationFmv);
            Assert.Equal(processAward.OverrideWhtcFmv, mainDto.OverrideWhtcFmv);

            mainDto.Awards.ForEach(dto =>
            {
                Assert.NotNull(award);
                Assert.Equal(award.Id, dto.Id);
                Assert.Equal(award.AwardNumber, dto.AwardNumber);
                Assert.Equal(award.EquityholderId, dto.EquityholderId);
                Assert.Equal(award.Name, dto.Name);
                Assert.Equal(award.AwardType, dto.AwardType);
                Assert.Equal(award.RestrictedStockTypeCode, dto.RestrictedStockTypeCode);
                Assert.Equal(award.AwardDate, dto.AwardDate);
                Assert.Equal(award.SharesGranted, dto.SharesGranted);
                Assert.Equal(award.VestDate, dto.VestDate);
                Assert.Equal(award.SuspensionReleaseDate, dto.SuspensionReleaseDate);
                Assert.Equal(award.GrantAcceptanceReleaseDate, dto.GrantAcceptanceReleaseDate);
                Assert.Equal(award.DeferredDate, dto.DeferredDate);
                Assert.Null(dto.RetirementEligibilityDate);
                Assert.Equal(award.RetirementEligibilityDate, dto.RetirementEligibilityDate);
                Assert.Equal(award.StockOptionPlanName, dto.StockOptionPlanName);
                Assert.Equal(award.Relationship, dto.Relationship);
                Assert.Equal(award.EquityholderStatus, dto.EquityholderStatus);
                Assert.Equal(award.Country, dto.Country);
                Assert.Equal(award.Subsidiary, dto.Subsidiary);
                Assert.Equal(award.Branch, dto.Branch);
                Assert.Equal(award.Labels, dto.Labels);
            });


            //mainDto.AwardTempData.AwardTempTaxableEvents.ForEach(dto =>
            //{
            //    Assert.NotNull(dto);
            //    Assert.Equal(awardTaxableEvent.RsTaxableEventId, dto.RsTaxableEventId);
            //    Assert.Equal(awardTaxableEvent.RsAwardId, dto.RsAwardId);
            //    Assert.Equal(awardTaxableEvent.RsuDeferralId, dto.RsuDeferralId);
            //    Assert.Equal(awardTaxableEvent.EventDate, dto.EventDate);
            //    Assert.Equal(awardTaxableEvent.RsTaxEventTypeCode, dto.RsTaxEventTypeCode);
            //    Assert.Equal(awardTaxableEvent.SharesTaxed, dto.SharesTaxed);
            //    Assert.Equal(awardTaxableEvent.SharesWithHeldForTaxes, dto.SharesWithHeldForTaxes);
            //    Assert.Equal(awardTaxableEvent.SecurityIssueId, dto.SecurityIssueId);
            //    Assert.Equal(awardTaxableEvent.DeSharesTaxed, dto.DeSharesTaxed);
            //});

            //mainDto.AwardTempData.AwardTempSecurityIssues.ForEach(dto =>
            //{
            //    Assert.NotNull(dto);
            //    Assert.Equal(awardSecurity.RsAwardId, dto.RsAwardId);
            //    Assert.Equal(awardSecurity.EquityholderId, dto.EquityholderId);
            //    Assert.Equal(awardSecurity.NumberOfShares, dto.NumberOfShares);
            //    Assert.Equal(awardSecurity.IssueDate, dto.IssueDate);
            //    Assert.Null(dto.SecurityIssueId);
            //    Assert.Equal(awardSecurity.SecurityIssueId, dto.SecurityIssueId);
            //});

            //mainDto.AwardTempData.AwardTempRsuDeferrals.ForEach(dto =>
            //{
            //    Assert.NotNull(dto);
            //    Assert.Equal(awardRsuDeferral.RsuDeferralId, dto.RsuDeferralId);
            //    Assert.Equal(awardRsuDeferral.RsAwardId, dto.RsAwardId);
            //    Assert.Equal(awardRsuDeferral.DateCreated, dto.DateCreated);
            //    Assert.Equal(awardRsuDeferral.SharesDeferred, dto.SharesDeferred);
            //    Assert.Null(dto.DeferredDate);
            //    Assert.Equal(awardRsuDeferral.DeferredDate, dto.DeferredDate);
            //    Assert.Null(dto.SecurityIssueId);
            //    Assert.Equal(awardRsuDeferral.SecurityIssueId, dto.SecurityIssueId);
            //    Assert.Equal(awardRsuDeferral.DesharesDeferred, dto.DesharesDeferred);
            //});


        }

    }
}