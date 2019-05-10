using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    public class TaxControllerTest : BaseWebDriverTest
    {
        public TaxControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void Api_TaxController_GetTaxItems()
        {
            var taxItems = ApiClient.GetTaxItems();
            Assert.That(taxItems.Select(x => x.Id), Is.All.GreaterThan(0));
        }

        [Test]
        public void Api_TaxController_GetTaxItemDetail()
        {
            var taxItem = TaxItemFactory.CreateTaxItem();
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);

            var receivedTaxItem = ApiClient.GetTaxItem(taxItem.Id);
            Assert.That(receivedTaxItem.Id, Is.EqualTo(taxItem.Id));
            Assert.That(receivedTaxItem.Name, Is.EqualTo(taxItem.Name));
        }

        [Test]
        public void Api_TaxController_CreateTaxItem()
        {
            var taxItem = TaxItemFactory.CreateTaxItem();

            try
            {
                var result = ApiClient.CreateTaxItem(taxItem).CheckSuccess();
                taxItem.Id = result.CreatedIds.Single();
            }
            finally
            {
                if (taxItem != null && taxItem.Id > 0)
                {
                    ApiClient.DeleteTaxItem(taxItem.Id).CheckSuccess();
                }
            }
        }


        [Test]
        public void Api_TaxController_SaveTaxItem()
        {
            var taxItem = TaxItemFactory.CreateTaxItem();
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);

            var editedTaxItem = ApiClient.GetTaxItem(taxItem.Id);
            editedTaxItem.Name = StaticRandom.GetString();

            ApiClient.SaveTaxItem(editedTaxItem).CheckSuccess();

            var receivedTaxItem = ApiClient.GetTaxItem(editedTaxItem.Id);
            Assert.That(receivedTaxItem.Name, Is.EqualTo(editedTaxItem.Name));
        }

        [Test]
        public void Api_TaxController_DeleteTaxItem()
        {
            var taxItem = TaxItemFactory.CreateTaxItem();
            taxItem.Id = ApiClient.CreateTaxItem(taxItem).CheckSuccess().CreatedIds.Single();

            ApiClient.DeleteTaxItem(taxItem.Id).CheckSuccess();

            var taxItems = ApiClient.GetTaxItems();
            Assert.That(taxItems.Select(x => x.Id), Does.Not.Contain(taxItem.Id));
        }

        [Test]
        public void Api_TaxController_GetTaxItemTransactions()
        {
            ApiClient.GetTaxItemTransactions();
        }

        [Test]
        public void Api_TaxController_SaveTaxItemTransactions()
        {
            var taxItem = TaxItemFactory.CreateTaxItem();

            try
            {
                taxItem.Id = ApiClient.CreateTaxItem(taxItem).CheckSuccess().CreatedIds.Single();

                var transactions = ApiClient.GetTaxItemTransactions();
                transactions.ForEach(t => t.TaxItems.Add(taxItem));
                ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

                var receivedTransactions = ApiClient.GetTaxItemTransactions();

                foreach (var transaction in receivedTransactions)
                {
                    Assert.That(transaction.TaxItems.Select(x => x.Id), Does.Contain(taxItem.Id));
                }
            }
            finally
            {
                if (taxItem != null && taxItem.Id > 0)
                {
                    ApiClient.DeleteTaxItem(taxItem.Id).CheckSuccess();
                }
            }
        }

        [Test]
        public void Api_TaxController_CreateAndDeleteTaxItem()
        {
            string taxName = "TestApiClient" + StaticRandom.GetString();
            int taxRate = 5;

            var taxItem = new TaxItem
            {
                Name = taxName,
                Code = "APITEST",
                DefaultTaxItem = false,
                IsFICAMedicare = false,
                Country = TestData.Country.UnitedStates,
                StateOrProvince = TestData.State.California,
                ApplyTo = TaxAddressApplication.Residence,
                RoundingRule = RoundingRule.Down,
                Precision = 0,
                TaxItemRates = new List<TaxItemRate>()
            };
            taxItem.TaxItemRates.Add(new TaxItemRate()
            {
                EffectiveDate = new DateTime(2010, 1, 1),
                RateOrAmountCode = TaxItemType.Rate,
                Rate = taxRate,
            });
            var creationResult = ApiClient.CreateTaxItem(taxItem);
            creationResult.CheckSuccess();
            var taxItemId = creationResult.CreatedIds.Single();

            taxItem = ApiClient.GetTaxItem(taxItemId);
            Assert.That(taxItem.Name, Is.EqualTo(taxName));
            Assert.That(taxItem.TaxItemRates, Has.Exactly(1).Items);
            Assert.That(taxItem.TaxItemRates.Single().Rate, Is.EqualTo(taxRate));

            var newTaxRate = 15;
            taxItem.TaxItemRates.Single().Rate = newTaxRate;
            var saveResult = ApiClient.SaveTaxItem(taxItem);
            saveResult.CheckSuccess();

            var allTaxItems = ApiClient.GetTaxItems();
            Assert.That(allTaxItems.Select(item => item.Id), Does.Contain(taxItemId));

            taxItem = ApiClient.GetTaxItem(taxItemId);
            Assert.That(taxItem.TaxItemRates, Has.Exactly(1).Items);
            Assert.That(taxItem.TaxItemRates.Single().Rate, Is.EqualTo(newTaxRate));

            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));
            var transactionsResult = ApiClient.SaveTaxItemTransactions(transactions);
            transactionsResult.CheckSuccess();

            transactions = ApiClient.GetTaxItemTransactions();

            Assert.That(transactions, Has.Some.Matches<TaxItemTransaction>(t => t.TaxItems.Any(item => item.Id == taxItemId)));

            var deletionResult = ApiClient.DeleteTaxItem(taxItemId);
            deletionResult.CheckSuccess();

            allTaxItems = ApiClient.GetTaxItems();
            Assert.That(allTaxItems.Select(x => x.Id), Does.Not.Contain(taxItemId));

            transactions = ApiClient.GetTaxItemTransactions();

            Assert.That(transactions, Has.None.Matches<TaxItemTransaction>(t => t.TaxItems.Any(item => item.Id == taxItemId)));
        }
    }
}
