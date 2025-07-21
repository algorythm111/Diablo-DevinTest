using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.Entities;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Lookups;
using EM.Entities.Repositories;
using EM.Entities.Taxes;
using NSubstitute;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class TaxRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTaxWithholdingsTest()
        {
            int equityHolderId = 2485865; // hank aaron
            int companyId = 106371; // ABCC

            var withholdings = TaxRepository.GetTaxWithholdings(equityHolderId, companyId);
            Assert.NotEmpty(withholdings);
            Assert.Equal(Database.EMS_TAX_ITEM_WITHHOLDINGS.Count(x => x.EQUITYHOLDERID == equityHolderId && x.TAXYEAR == 2012), withholdings.Count(x => x.TaxYear == 2012));
            Assert.Equal(Database.EMS_TAX_ITEM_WITHHOLDINGS.Count(x => x.EQUITYHOLDERID == equityHolderId && x.TAXYEAR == 2013), withholdings.Count(x => x.TaxYear == 2013));
            Assert.Equal(Database.EMS_TAX_ITEM_WITHHOLDINGS.Count(x => x.EQUITYHOLDERID == equityHolderId && x.TAXYEAR == 2014), withholdings.Count(x => x.TaxYear == 2014));
            Assert.Equal(Database.EMS_TAX_ITEM_WITHHOLDINGS.Count(x => x.EQUITYHOLDERID == equityHolderId && x.TAXYEAR == 2015), withholdings.Count(x => x.TaxYear == 2015));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTaxItemsTest()
        {
            int companyId = 106371; // ABCC

            var items = TaxRepository.GetTaxItems(companyId);
            Assert.NotEmpty(items);
            Assert.Contains(items, x => x.Code == "FICMED");
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTaxEventsByAwardTest()
        {
            int companyId = 106371; // abcc
            int awardId = 4650024; // award num 830

            var taxEvents = TaxRepository.GetTaxEventsByAward(companyId, awardId);
            Assert.NotEmpty(taxEvents);

            var taxEvent1 = taxEvents.First(x => x.ProcessedEventDate == new DateTime(2009, 1, 15));
            var taxEvent2 = taxEvents.First(x => x.ProcessedEventDate == new DateTime(2010, 1, 15));
            var taxEvent3 = taxEvents.First(x => x.ProcessedEventDate == new DateTime(2011, 1, 15));

            Assert.Equal(TaxEventType.VestWithRelease, taxEvent1.TaxEventType);
            Assert.Equal(66, taxEvent1.SharesTaxed);
            Assert.Equal(0, taxEvent1.SharesSold);
            Assert.Equal(50, taxEvent1.FairMarketValueAtEvent);
            Assert.Equal(TaxPaymentMethod.SellToCover, taxEvent1.TaxPaymentMethod);
            Assert.Equal(3300, taxEvent1.TaxableGain);

            Assert.Equal(TaxEventType.VestWithRelease, taxEvent2.TaxEventType);
            Assert.Equal(67, taxEvent2.SharesTaxed);
            Assert.Equal(0, taxEvent2.SharesSold);
            Assert.Equal(65, taxEvent2.FairMarketValueAtEvent);
            Assert.Equal(TaxPaymentMethod.SellToCover, taxEvent2.TaxPaymentMethod);
            Assert.Equal(4355, taxEvent2.TaxableGain);

            Assert.Equal(TaxEventType.VestWithRelease, taxEvent3.TaxEventType);
            Assert.Equal(67, taxEvent3.SharesTaxed);
            Assert.Equal(0, taxEvent3.SharesSold);
            Assert.Equal(10, taxEvent3.FairMarketValueAtEvent);
            Assert.Equal(TaxPaymentMethod.SellToCover, taxEvent3.TaxPaymentMethod);
            Assert.Equal(670, taxEvent3.TaxableGain);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTaxItemTransactionTypesTest()
        {
            var taxItemTransactionTypes = TaxRepository.GetTaxItemTransactionTypes();
            Assert.Equal(17, taxItemTransactionTypes.Count); // There's currently 17 in the database and doesn't seem like there's a way through UI to change them
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTaxItemDetailsTest()
        {
            var companyId = 106371;
            var taxItemId = 97453; // AZ tax item name
            var taxItem = TaxRepository.GetTaxItem(companyId, taxItemId);
            Assert.Equal("AZ", taxItem.Name);
            Assert.Equal("AZ", taxItem.Code);
            Assert.Equal("United States", taxItem.Country);
            Assert.Equal("Arizona", taxItem.StateOrProvince);
            Assert.Equal(RoundingRule.Standard54, taxItem.RoundingRule);
            Assert.Equal(2, taxItem.Precision);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateTaxItemTest()
        {
            var taxItem = new TaxItem();
            var taxItemRate = new TaxItemRate();
            taxItemRate.Rate = 6m;
            taxItemRate.AnnualSalaryLimit = 10000m;
            taxItemRate.EffectiveDate = new DateTime(2016, 1, 1);
            ISaveResult result = null;
            taxItem.Name = "TEST";
            taxItem.Code = "CODE";
            taxItem.DefaultTaxItem = false;
            taxItem.DefaultTaxResidualItem = false;
            taxItem.IsFICAMedicare = false;
            taxItem.Country = "United States";
            taxItem.StateOrProvince = "California";
            taxItem.District = "Contra Costa County";
            taxItem.City = "Pleasanton";
            taxItem.ApplyTo = TaxAddressApplication.Residence;
            taxItem.RoundingRule = RoundingRule.Down;
            taxItem.Precision = 3;
            taxItem.TaxItemRates = new List<TaxItemRate>();
            taxItem.TaxItemRates.Add(taxItemRate);
            try
            {
                result = TaxRepository.SaveTaxItem(taxItem, 106371, 100);
                var createdTaxItem = TaxRepository.GetTaxItem(106371, result.CreatedIds[0]);
                Assert.Equal("TEST", createdTaxItem.Name);
                Assert.Equal("CODE", createdTaxItem.Code);
                Assert.False(createdTaxItem.DefaultTaxItem);
                Assert.False(createdTaxItem.DefaultTaxResidualItem);
                Assert.False(createdTaxItem.IsFICAMedicare);
                Assert.Equal("United States", createdTaxItem.Country);
                Assert.Equal("California", createdTaxItem.StateOrProvince);
                Assert.Equal("Pleasanton", createdTaxItem.City);
                Assert.Equal(TaxAddressApplication.Residence, createdTaxItem.ApplyTo);
                Assert.Equal(RoundingRule.Down, createdTaxItem.RoundingRule);
                Assert.Equal(3, createdTaxItem.Precision);
                Assert.Single(taxItem.TaxItemRates);
                Assert.Contains(taxItem.TaxItemRates, x => x.Rate == 6m);
                Assert.Contains(taxItem.TaxItemRates, x => x.AnnualSalaryLimit == 10000m);
            }
            finally
            {
                if (result != null) TaxRepository.DeleteTaxItem(result.CreatedIds[0], 106371, 100);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteTaxItemTest()
        {
            var taxItem = new TaxItem();
            ISaveResult result = null;
            ISaveResult deleteResult = null;
            taxItem.Name = "TEST";
            taxItem.Code = "CODE";
            taxItem.DefaultTaxItem = false;
            taxItem.DefaultTaxResidualItem = false;
            taxItem.IsFICAMedicare = false;
            taxItem.Country = "United States";
            taxItem.StateOrProvince = "California";
            taxItem.City = "Pleasanton";
            taxItem.ApplyTo = TaxAddressApplication.Residence;
            taxItem.RoundingRule = RoundingRule.Down;
            taxItem.Precision = 3;
            try
            {
                result = TaxRepository.SaveTaxItem(taxItem, 106371, 100);
                TaxRepository.GetTaxItem(106371, result.CreatedIds[0]);
                deleteResult = TaxRepository.DeleteTaxItem(result.CreatedIds[0], 106371, 100);
                Assert.Equal(1, deleteResult.RecordsChanged);
                Assert.Equal(0, deleteResult.Errors.Count);
                Assert.True(deleteResult.Successful);
            }
            finally
            {
                if (deleteResult == null && result != null) TaxRepository.DeleteTaxItem(result.CreatedIds[0], 106371, 100);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetTaxItemTransactionsTest()
        {
            var transactions = await TaxRepository.GetTaxItemTransactionsAsync(106371);
            Assert.Equal(17, transactions.Count);
            Assert.Contains(transactions.First(x => x.Description == "Cash Payout Time Based").TaxItems, y => y.Name.Contains("FICASS"));
            Assert.True(transactions.First(x => x.Description == "Cash Payout Performance Based").TaxItems.Count == 0);
            Assert.Contains(transactions.First(x => x.Description == "Deferred Release").TaxItems, y => y.Name.Contains("FICMED"));
            Assert.True(transactions.First(x => x.Description == "Dividend Payout - DIVI").TaxItems.Count == 0);
            Assert.Contains(transactions.First(x => x.Description == "Dividend Payout - OI").TaxItems, y => y.Name.Contains("MD State"));
            Assert.Contains(transactions.First(x => x.Description == "ISO Exercise - Disqualifying Disposition").TaxItems, y => y.Name.Contains("MD State"));
            Assert.Contains(transactions.First(x => x.Description == "ISO Exercise - Taxed as NQSO").TaxItems, y => y.Name.Contains("RI - Rhode Island"));
            Assert.Contains(transactions.First(x => x.Description == "Normal Vesting w/ Release").TaxItems, y => y.Name.Contains("RI - Rhode Island"));
            Assert.True(transactions.First(x => x.Description == "PSU Performance Payment").TaxItems.Count == 0);
            Assert.Contains(transactions.First(x => x.Description == "RSA, PSS, RSP 83(b) Election").TaxItems, y => y.Name.Contains("FICASS"));
            Assert.Contains(transactions.First(x => x.Description == "RSU/ DSU -  Retirement Eligibility Date").TaxItems, y => y.Name.Contains("FICMED"));
            Assert.True(transactions.First(x => x.Description == "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date").TaxItems.Count == 0);
            Assert.True(transactions.First(x => x.Description == "RSU/ DSU - Vest w/Release after Retirement Eligibility Date").TaxItems.Count == 0);
            Assert.Contains(transactions.First(x => x.Description == "Stock Option Exercise").TaxItems, y => y.Name.Contains("FICAMED2"));
            Assert.Contains(transactions.First(x => x.Description == "Stock Option Exercise - Same Day Sale").TaxItems, y => y.Name.Contains("FICAMED2"));
            Assert.True(transactions.First(x => x.Description == "Stock Option Grant").TaxItems.Count == 0);
            Assert.Contains(transactions.First(x => x.Description == "Vesting w/ Deferral").TaxItems, y => y.Name.Contains("FICMED"));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task SaveTaxItemTransactionTest()
        {
            const int companyId = 106371;
            const int userId = 100;
            const string transactionDesc = "Vesting w/ Deferral";
            
            ISaveResult taxItemResult = null;
            var taxItem = new TaxItem
            {
                Name = "TEST",
                Code = "CODE",
                DefaultTaxItem = false,
                DefaultTaxResidualItem = false,
                IsFICAMedicare = false,
                Country = "United States",
                StateOrProvince = "California",
                District = "Contra Costa County",
                City = "Pleasanton",
                ApplyTo = TaxAddressApplication.Residence,
                RoundingRule = RoundingRule.Down,
                Precision = 3,
            };
           
            try
            {
                taxItemResult = TaxRepository.SaveTaxItem(taxItem, companyId, userId);
                taxItem.Id = taxItemResult.CreatedIds[0];
                var transactions = await TaxRepository.GetTaxItemTransactionsAsync(companyId);
                var vestWDeferralTransaction = transactions.First(x => x.Description == transactionDesc);
                vestWDeferralTransaction.TaxItems.Add(taxItem);
                var transactionsResult = await TaxRepository.SaveTaxItemTransactions(transactions, companyId, userId);
                //Assert.Equal(1, result.RecordsChanged);
                Assert.True(transactionsResult.Successful);
                Assert.Empty(transactionsResult.Errors);
                transactions = await TaxRepository.GetTaxItemTransactionsAsync(companyId);
                Assert.Contains(transactions.First(x => x.Description == transactionDesc).TaxItems, y => y.Name.Contains("TEST"));
            }
            finally
            {
                if (taxItemResult != null) TaxRepository.DeleteTaxItem(taxItemResult.CreatedIds[0], companyId, userId);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        [Trait("Category", "EdgeCase")]
        [Trait("Scenario", "CEM-66180 Tax Group allowing more than one default tax residual when adding a tax group to already existing residual tax item.")]
        public void AddTaxGroupToAResidualTaxItemTest() 
        {
        //Arrange
            int companyId = 106371;
            int userId = 100;
            // Create mock repository and context            
            // Mock the existing tax item with residual for TG2
            var mockTaxItems = new List<EMS_TAX_ITEM>();
            var existingTaxItem = new EMS_TAX_ITEM
            {
                TAXITEMID = 54321, // Different from our tax item ID
                COMPANYID = companyId,
                DEFAULTTAXITEMRESIDUALFLAG = "Y",
                APPLYTO = "TXGP",
                TaxGroups = new List<EMS_TAX_ITEM_GROUP>
                {
                    new EMS_TAX_ITEM_GROUP
                    {
                        BS__LOOKUP_VALUE = new BS__LOOKUP_VALUE { VALUE = "TG2" }
                    }
                }
            };
            // Mock the tax item that we are trying to edit
            var taxItemForEdit = new EMS_TAX_ITEM
            {
                TAXITEMID = 12345, // Different from our tax item ID
                COMPANYID = companyId,
                DEFAULTTAXITEMRESIDUALFLAG = "Y",
                APPLYTO = "TXGP",
                TaxGroups = new List<EMS_TAX_ITEM_GROUP>
                {
                    new EMS_TAX_ITEM_GROUP
                    {
                        BS__LOOKUP_VALUE = new BS__LOOKUP_VALUE { VALUE = "TG1" }
                    }
                }
            };
            mockTaxItems.Add(existingTaxItem);
            mockTaxItems.Add(taxItemForEdit);
            var mockContext = Substitute.For<IOracleContext>()
                                .WithMockData<EMS_TAX_ITEM>(x=>x.EMS_TAX_ITEMS, mockTaxItems);
            var mockLsQuery = Substitute.For<ILongSharesQueryFactory>();
            var mockFeatureRepository = Substitute.For<IFeatureRepository>();
            // Create tax repository with mocked dependencies
            var mockTaxRepository = new TaxRepository(mockContext, mockLsQuery, mockFeatureRepository);            
            mockTaxItems.Add(existingTaxItem);
            mockTaxItems.Add(taxItemForEdit);
            var taxItemError = new TaxItem
            {
                Id = 12345, // Assuming this is an existing residual tax item
                Name = "Test Residual Tax Item",
                Code = "TRTI",
                DefaultTaxItem = false,
                DefaultTaxResidualItem = true,
                IsFICAMedicare = false,
                TaxType ="Federal",
                TaxGroups = new List<LookupValueDomain>
                {
                    new LookupValueDomain
                    {
                        Value = "TG1",
                        Description = "Test Tax Group"
                    },
                    new LookupValueDomain
                    {
                        Value = "TG2",
                        Description = "Another Test Tax Group"
                    }
                },
                ApplyTo = TaxAddressApplication.TaxGroup,
                RoundingRule = RoundingRule.Down,
                Precision = 3
            };
            var taxItemValid = new TaxItem
            {
                Id = 12345, // Assuming this is an existing residual tax item
                Name = "Test Residual Tax Item",
                Code = "TRTI",
                DefaultTaxItem = false,
                DefaultTaxResidualItem = true,
                IsFICAMedicare = false,
                TaxType = "Federal",
                TaxGroups = new List<LookupValueDomain>
                {
                    new LookupValueDomain
                    {
                        Value = "TG1",
                        Description = "Test Tax Group"
                    },
                    new LookupValueDomain
                    {
                        Value = "TG3",
                        Description = "Another Test Tax Group without a residual tax group."
                    }
                },
                ApplyTo = TaxAddressApplication.TaxGroup,
                RoundingRule = RoundingRule.Down,
                Precision = 3
            };           
            //Act
            var resultError = mockTaxRepository.IsValidDefaultTaxResidualItem(taxItemError, companyId);
            var resultValid = mockTaxRepository.IsValidDefaultTaxResidualItem(taxItemValid, companyId);
            // Assert
            Assert.False(resultError);
            Assert.True(resultValid);
        }

        public void GetTaxItemsForExerciseTest()
        {
            throw new NotImplementedException();
        }

    }
}
