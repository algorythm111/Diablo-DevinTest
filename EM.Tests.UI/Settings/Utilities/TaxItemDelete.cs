using EM.BusinessLogic.Taxes;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    public class TaxItemDelete : BaseDiabloTest
    {
        TaxItem taxItem;

        [SetUp]
        public void SetUp()
        {
            taxItem = TaxItemFactory.CreateTaxItem();
            taxItem.Id = ApiClient.CreateTaxItem(taxItem).CheckSuccess().CreatedIds.Single();
        }

        /// <summary>
        /// Tax item delete from List Page
        /// 
        /// Pick a tax item you need to delete	 should be able to delete selected tax items
        /// Check select box
        /// Click actions
        /// No delete ability
        /// </summary>
        [Test]
        [Priority(2)]
        public void TaxItemDeleteFromDetailPage_TC24327()
        {
            new TaxItemDetail(Driver, taxItem.Id, SecuredPage).Load();
            var list = TaxItemDetailsActions.DeleteAndConfirm();
            list.FilterByTaxName(taxItem.Name);
            Assert.That(list.Grid.Count, Is.Zero);
            // Assert.DoesNotContain(TaxItemsListActions.Load().Items, i => i.IndexOf("delete", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        [Test]
        [Priority(2)]
        public void TaxItemDeleteFromListPage_TC31560()
        {
            TaxItemsList.Reload();
            TaxItemsList.Grid.FilterReset(TaxItemsList.Column.TaxItemName, taxItem.Name);
            var selected = TaxItemsList.Grid.SelectAllWhereEquals(TaxItemsList.Column.TaxItemName, taxItem.Name);
            Assert.That(selected, Is.EqualTo(1));
            TaxItemsListActions.DeleteSelectedAndConfirm();

            TaxItemsList.Reload();
            TaxItemsList.Grid.FilterReset(TaxItemsList.Column.TaxItemName, taxItem.Name);
            Assert.That(TaxItemsList.Grid.Count, Is.Zero);
        }

        [Test]
        [Priority(100)]
        public void TaxItemDeleteMultipleFromListPage()
        {
            var number = 3;
            var baseName = GetNextName();
            var country = TestData.Country.UnitedStates;
            var state = TestData.State.Utah;
            var filter = new Dictionary<string, string[]>()
            {
                { TaxItemsList.Column.TaxItemName, new[] { baseName } },
                { TaxItemsList.Column.Country, new[] { country } },
                { TaxItemsList.Column.State, new[] { state } },
            };

            var taxItems = Enumerable.Range(0, number)
                .Select(i => TaxItemFactory.CreateTaxItem(country, state, baseName + "-" + i));
            foreach (var taxItem in taxItems)
            {
                taxItem.Id = ApiClient.CreateTaxItem(taxItem).CheckSuccess().CreatedIds.Single();
            }

            try
            {
                TaxItemsList.Reload();
                TaxItemsList.Grid.FilterReset(filter);
                var selected = TaxItemsList.Grid.SelectAllWhere(TaxItemsList.Column.TaxItemName, baseName);
                Assert.That(selected, Is.EqualTo(number));
                TaxItemsListActions.DeleteSelectedAndConfirm();

                TaxItemsList.Reload();
                TaxItemsList.Grid.FilterReset(filter);
                Assert.That(TaxItemsList.Grid, Has.Count.Zero);
            }
            finally
            {
                var list = ApiClient.GetTaxItems().Where(x => x.Name.StartsWith(baseName) && x.Country == country && x.StateOrProvince == state);
                foreach (var item in list)
                {
                    ApiClient.DeleteTaxItem(item.Id).CheckSuccess();
                }
            }
        }
    }
}
