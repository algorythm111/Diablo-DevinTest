using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.Model.Diablo.SharedPages;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Accounting
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class CorporateTaxEntitiesTests : BaseDiabloTest
    {
        [Test]
        [Priority(4)]
        public void CorporateTaxFilterByName_TC18044()
        {
            var taxEntity = AccountingFactory.CreateTaxEntity();
            taxEntity.Id = TestTemporaryEntities.CreateTaxEntity(taxEntity);

            CorporateTaxEntities.Reload();
            CorporateTaxEntities.Grid.FilterClear();
            CorporateTaxEntities.Grid.FilterBy(CorporateTaxEntities.Column.TaxEntityCode, taxEntity.TaxEntityCode);
            Assert.That(CorporateTaxEntities.Grid, Has.Count.EqualTo(1));
        }

        [Test]
        [Priority(4)]
        public void CorporateTaxFilterByDescription_TC18044()
        {
            var taxEntity = AccountingFactory.CreateTaxEntity();
            taxEntity.Id = TestTemporaryEntities.CreateTaxEntity(taxEntity);

            CorporateTaxEntities.Reload();
            CorporateTaxEntities.Grid.FilterClear();
            CorporateTaxEntities.Grid.FilterBy(CorporateTaxEntities.Column.TaxEntityDescription, taxEntity.TaxEntityDescription);
            Assert.That(CorporateTaxEntities.Grid, Has.Count.EqualTo(1));
        }

        [Test]
        [Priority(4)]
        public void CorporateTaxEntitiesSearchTests()
        {
            var taxEntity = AccountingFactory.CreateTaxEntity(null, null, true);
            taxEntity.Id = TestTemporaryEntities.CreateTaxEntity(taxEntity);

            CorporateTaxEntities.Reload();
            CorporateTaxEntities.Grid.FilterReset(CorporateTaxEntities.Column.TaxEntityCode, taxEntity.TaxEntityCode);
            var actualCode = CorporateTaxEntities.Grid.GetEditableGridCellValue(0, CorporateTaxEntities.Column.TaxEntityCode);
            Assert.That(actualCode, Is.EqualTo(taxEntity.TaxEntityCode));

            CorporateTaxEntities.Grid.FilterReset(CorporateTaxEntities.Column.TaxEntityDescription, taxEntity.TaxEntityDescription);
            var actualDesc = CorporateTaxEntities.Grid.GetEditableGridCellValue(0, CorporateTaxEntities.Column.TaxEntityDescription);
            Assert.That(actualDesc, Is.EqualTo(taxEntity.TaxEntityDescription));

            CorporateTaxEntities.Grid.FilterReset(CorporateTaxEntities.Column.CorporateDefault, "Yes");
            Assert.True(CorporateTaxEntities.Grid.IsSelected(2, 0));
        }

        [Test]
        [Priority(4)]
        [Category(TestCategory.Bvt)]
        public void CorporateTaxEntityCreateNew_TC18045()
        {
            var code = StaticRandom.GetString().Substring(0, 10);
            var description = GetNextName();

            try
            {
                CorporateTaxEntities.Load();
                CorporateTaxEntities.AddNew(code, description, true);
                CorporateTaxEntities.Grid.FilterBy(CorporateTaxEntities.Column.TaxEntityCode, code);
                var row = CorporateTaxEntities.Grid.GetRow(0);
                Assert.That(row[CorporateTaxEntities.Column.TaxEntityCode], Is.EqualTo(code));
                Assert.That(row[CorporateTaxEntities.Column.TaxEntityDescription], Is.EqualTo(description));
            }
            finally
            {
                var taxEntities = ApiClient.GetTaxEntities().Where(x => x.TaxEntityCode == code);
                if (taxEntities.Any())
                {
                    ApiClient.DeleteTaxEntity(taxEntities.Single().Id).CheckSuccess();
                }
            }
        }

        [Test]
        [Priority(4)]
        public void CorporateTaxEntityCreateNew()
        {
            var code = GetNextName();
            var description = GetNextName();

            try
            {
                CorporateTaxEntities.Reload();
                CorporateTaxEntities.AddNew(code, description, true);
                var alert = new Alert(Driver).Load();
                Assert.That(alert.MessageText, Does.Contain("Saved"));
            }
            finally
            {
                CorporateTaxEntities.Reload();
                CorporateTaxEntities.Grid.FilterBy(CorporateTaxEntities.Column.TaxEntityCode, code);
                if (CorporateTaxEntities.Grid.SelectAllWhereEquals(CorporateTaxEntities.Column.TaxEntityCode, code) > 0)
                {
                    CorporateTaxEntities.DeleteSelectedAndConfirm();
                }
            }
        }

        [Test]
        [Priority(4)]
        public void CorporateTaxEntityCreateNewRate_TC18046()
        {
            var code = StaticRandom.GetString().Substring(0, 10);
            var description = GetNextName();

            try
            {
                CorporateTaxEntities.Load().AddNew(code, description);
                CorporateTaxEntities.Grid.FilterReset(CorporateTaxEntities.Column.TaxEntityCode, code);

                using (var modal = CorporateTaxEntities.OpenTaxRatesForRow(0))
                {
                    Assert.That(modal.Grid.Count, Is.EqualTo(0));
                    modal.AddNew(DateTime.Today, 10, true, true);
                    Assert.That(modal.Grid.Count, Is.EqualTo(1));
                    Assert.That(modal.Grid.GetRow(0)["StatutoryTaxRate"], Is.EqualTo("10"));
                }
            }
            finally
            {
                var taxEntities = ApiClient.GetTaxEntities().Where(x => x.TaxEntityCode == code);
                if (taxEntities.Any())
                {
                    ApiClient.DeleteTaxEntity(taxEntities.Single().Id).CheckSuccess();
                }
            }
        }

        [Test]
        [Priority(4)]
        public void CorporateTaxEntityCreateNewRate()
        {
            var code = StaticRandom.GetString().Substring(0, 8);
            var description = GetNextName();
            var date = new DateTime(2015, 1, 1);
            var rate = 11;
            var deduction = true;
            var nol = true;

            var taxEntity = AccountingFactory.CreateTaxEntity(code, description);
            taxEntity.Id = TestTemporaryEntities.CreateTaxEntity(taxEntity);

            var filter = new Dictionary<string, string[]>()
            {
                { CorporateTaxEntities.Column.TaxEntityCode, new [] {code } },
                { CorporateTaxEntities.Column.TaxEntityDescription, new [] {description } },
            };

            CorporateTaxEntities.Reload();
            CorporateTaxEntities.Grid.FilterReset(filter);
            using (var taxRates = CorporateTaxEntities.OpenTaxRatesForRow(0))
            {
                taxRates.AddNew(date, rate, deduction, nol);
                Assert.That(new Alert(Driver).MessageText, Does.Contain("Saved"));
            }
        }

        [Test]
        [Priority(4)]
        public void CorporateTaxEntityDelete_TC18132()
        {
            var code = StaticRandom.GetString().Substring(0, 8);
            var description = GetNextName();
            var date = new DateTime(2015, 1, 1);

            var taxEntity = AccountingFactory.CreateTaxEntity(code, description);
            taxEntity.Id = ApiClient.CreateTaxEntity(taxEntity).CheckSuccess().CreatedIds.Single();

            try
            {
                CorporateTaxEntities.Reload();
                CorporateTaxEntities.FilterByCode(code);
                Assert.That(CorporateTaxEntities.Grid.Count, Is.EqualTo(1));
                CorporateTaxEntities.SelectByCode(code);
                CorporateTaxEntities.DeleteSelectedAndConfirm();

                CorporateTaxEntities.Reload();
                CorporateTaxEntities.FilterByCode(code);
                Assert.That(CorporateTaxEntities.Grid.Count, Is.Zero);
            }
            finally
            {
                var taxEntities = ApiClient.GetTaxEntities().Where(x => x.TaxEntityCode == code);
                if (taxEntities.Any())
                {
                    ApiClient.DeleteTaxEntity(taxEntities.Single().Id).CheckSuccess();
                }
            }
        }
    }
}
