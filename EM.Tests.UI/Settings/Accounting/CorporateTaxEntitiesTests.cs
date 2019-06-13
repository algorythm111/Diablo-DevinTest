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
using EM.Tests.Core.Db;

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

            CorporateTaxEntities.Load();
            CorporateTaxEntities.AddNew(code, description, true);

            var taxEntityId = ApiClient.GetTaxEntities().Single(x => x.TaxEntityCode == code).Id;
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteTaxEntity(taxEntityId));

            CorporateTaxEntities.Grid.FilterBy(CorporateTaxEntities.Column.TaxEntityCode, code);
            var row = CorporateTaxEntities.Grid.GetRow(0);
            Assert.That(row[CorporateTaxEntities.Column.TaxEntityCode], Is.EqualTo(code));
            Assert.That(row[CorporateTaxEntities.Column.TaxEntityDescription], Is.EqualTo(description));
        }

        [Test]
        [Priority(4)]
        public void CorporateTaxEntityCreateNew()
        {
            var code = StaticRandom.GetString().Substring(0, 10);
            var description = GetNextName();

            CorporateTaxEntities.Reload();
            CorporateTaxEntities.AddNew(code, description, true);

            var taxEntityId = ApiClient.GetTaxEntities().Single(x => x.TaxEntityCode == code).Id;
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteTaxEntity(taxEntityId));

            var alert = new Alert(Driver).ExpectingSuccess().Load();
            Assert.That(alert.MessageText, Does.Contain("Saved"));
        }

        [Test]
        [Priority(4)]
        public void CorporateTaxEntityCreateNewRate_TC18046()
        {
            var code = StaticRandom.GetString().Substring(0, 10);
            var description = GetNextName();

            CorporateTaxEntities.Load().AddNew(code, description);

            var taxEntityId = ApiClient.GetTaxEntities().Single(x => x.TaxEntityCode == code).Id;
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteTaxEntity(taxEntityId));

            CorporateTaxEntities.Grid.FilterReset(CorporateTaxEntities.Column.TaxEntityCode, code);
            using (var modal = CorporateTaxEntities.OpenTaxRatesForRow(0))
            {
                Assert.That(modal.Grid.Count, Is.EqualTo(0));
                modal.AddNew(DateTime.Today, 10, true, true);
                Assert.That(modal.Grid.Count, Is.EqualTo(1));
                Assert.That(modal.Grid.GetRow(0)["StatutoryTaxRate"], Is.EqualTo("10"));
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

            CorporateTaxEntities.Reload();
            CorporateTaxEntities.FilterByCode(code);
            Assert.That(CorporateTaxEntities.Grid.Count, Is.EqualTo(1));
            CorporateTaxEntities.SelectByCode(code);
            CorporateTaxEntities.DeleteSelectedAndConfirm();

            CorporateTaxEntities.Reload();
            CorporateTaxEntities.FilterByCode(code);
            Assert.That(CorporateTaxEntities.Grid.Count, Is.Zero);
        }

        [Test]
        [Priority(2)]
        public void CorporateTaxEntityRename_TC40721()
        {
            var code1 = StaticRandom.GetString().Substring(0, 8);
            var code2 = StaticRandom.GetString().Substring(0, 8);
            var description = GetNextName();

            CorporateTaxEntities.Load().AddNew(code1, description);
            Assert.That(ApiClient.GetTaxEntities().Select(x => x.TaxEntityCode), Does.Contain(code1));

            //int rowIndex;
            //do
            //{
            //    rowIndex = CorporateTaxEntities.Grid.IndexOf(CorporateTaxEntities.Column.TaxEntityCode, code1);
            //    if (rowIndex >= 0)
            //        break;
            //}
            //while (CorporateTaxEntities.Grid.ScrollDown());

            CorporateTaxEntities.Grid.FilterReset(CorporateTaxEntities.Column.TaxEntityDescription, description);
            Assert.That(CorporateTaxEntities.Grid.Count, Is.EqualTo(1));

            var colIndex = CorporateTaxEntities.Grid.ColumnIndex(CorporateTaxEntities.Column.TaxEntityCode);
            CorporateTaxEntities.Grid.Set(colIndex, 0, code2);

            Assert.That(ApiClient.GetTaxEntities().Select(x => x.TaxEntityCode), Does.Contain(code2).And.Not.Contain(code1));
        }

        [Test]
        [Priority(2)]
        public void CorporateTaxEntityAddAndChangeRate_TC40722()
        {
            var code = StaticRandom.GetString().Substring(0, 8);
            var rate1 = 20;
            var rate2 = 10;

            CorporateTaxEntities.Load().AddNew(code, GetNextName());

            var taxEntity = Db.Database.EMS_TAX_ENTITIES.FirstOrDefault(x => x.COMPANYID == CompanyId && x.TAXENTITYCODE == code);
            Assert.That(taxEntity, Is.Not.Null);

            CorporateTaxEntities.FilterByCode(code);
            Assert.That(CorporateTaxEntities.Grid.Count, Is.EqualTo(1));
            using (var taxRatesDialog = CorporateTaxEntities.OpenTaxRatesForRow(0))
            {
                taxRatesDialog.AddNew(DateTime.Today, rate1, true, true);
            }

            var taxEntityRates = Db.Database.EMS_TAX_ENTITY_RATES.Where(x => x.TAXENTITYID == taxEntity.TAXENTITYID);
            Assert.That(taxEntityRates, Has.One.Items);
            Assert.That(taxEntityRates.Single().EFFECTIVETAXRATE, Is.EqualTo(rate1));
            Assert.That(taxEntityRates.Single().LASTMODDATETIME, Is.EqualTo(Db.SysDate()).Within(TimeSpan.FromMinutes(1)));

            using (var taxRatesDialog = CorporateTaxEntities.OpenTaxRatesForRow(0))
            {
                taxRatesDialog.Grid.Set(taxRatesDialog.Grid.ColumnIndex(TaxEntityRateDetails.Column.StatutoryTaxRate), 0, rate2.ToString());
            }

            taxEntityRates = Db.Database.EMS_TAX_ENTITY_RATES.Where(x => x.TAXENTITYID == taxEntity.TAXENTITYID);
            Assert.That(taxEntityRates, Has.One.Items);
            Db.Database.Entry(taxEntityRates.Single()).Reload();
            Assert.That(taxEntityRates.Single().EFFECTIVETAXRATE, Is.EqualTo(rate2));
            Assert.That(taxEntityRates.Single().LASTMODDATETIME, Is.EqualTo(Db.SysDate()).Within(TimeSpan.FromMinutes(1)));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        [Priority(2)]
        public void CorporateTaxEntityAddZeroRate_TC40926(bool deduction, bool nol)
        {
            var code = StaticRandom.GetString().Substring(0, 8);

            CorporateTaxEntities.Load().AddNew(code, GetNextName());

            CorporateTaxEntities.FilterByCode(code);
            Assert.That(CorporateTaxEntities.Grid.Count, Is.EqualTo(1));
            using (var taxRatesDialog = CorporateTaxEntities.OpenTaxRatesForRow(0))
            {
                taxRatesDialog.AddNew(DateTime.Today, 0, deduction, nol);
            }

            CorporateTaxEntities.Reload();
            CorporateTaxEntities.FilterByCode(code);
            Assert.That(CorporateTaxEntities.Grid.Count, Is.EqualTo(1));
            using (var taxRatesDialog = CorporateTaxEntities.OpenTaxRatesForRow(0))
            {
                Assert.That(taxRatesDialog.Grid.GetColumnOfDecimals(TaxEntityRateDetails.Column.StatutoryTaxRate).Single(), Is.EqualTo(0));
                Assert.That(taxRatesDialog.Grid.GetColumnOfBools(TaxEntityRateDetails.Column.TaxDeductionAllowed).Single(), Is.EqualTo(deduction));
                Assert.That(taxRatesDialog.Grid.GetColumnOfBools(TaxEntityRateDetails.Column.NolPosition).Single(), Is.EqualTo(nol));
            }
        }
    }
}
