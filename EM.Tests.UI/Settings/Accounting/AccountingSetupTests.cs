using EM.BusinessLogic.Accounting.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.Model.Legacy;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Accounting
{
    public class AccountingSetupTests : BaseDiabloTempCompanyTest
    {
        [Test]
        [Priority(4)]
        public void AccountingSetupTabTest_TC18040()
        {
            try
            {
                AccountingSetup.Reload();
                AccountingSetup.EnterEffectiveDate("10/12/2016");
                AccountingSetup.SelectPre123Rmethod(Pre123RForfeitureMethod.Estimated);
                AccountingSetup.SelectTransitionMethod(TransitionMethod.ModifiedRetrospectiveApplication);
                AccountingSetup.SelectAPICPoolCalculationMethod(APICPoolCalculationMethod.Alternative);
                AccountingSetup.SelectDTAReversalCalculation(DTAReversalCalculation.TaxRateAsOfTransactionDate);
                AccountingSetup.UseSalePriceOnProxyExerciseReporting.Select();
                AccountingSetup.SaveChanges();
            }
            finally
            {
                AccountingSetup.Reload();
                AccountingSetup.EnterEffectiveDate("11/11/2015");
                AccountingSetup.SelectPre123Rmethod(Pre123RForfeitureMethod.Actual);
                AccountingSetup.SelectTransitionMethod(TransitionMethod.ModifiedProspectiveApplication);
                AccountingSetup.SelectAPICPoolCalculationMethod(APICPoolCalculationMethod.Regular);
                AccountingSetup.SelectDTAReversalCalculation(DTAReversalCalculation.TaxRateAsOfPeriodEndDate);
                AccountingSetup.UseSalePriceOnProxyExerciseReporting.Deselect();
                AccountingSetup.SaveChanges();
            }
        }

        [Test]
        [Priority(2)]
        public void AccountingSetupEditTaxRate_TC39005()
        {
            const decimal taxRate1 = 23.75m;
            const decimal taxRate2 = 39.24m;

            AccountingSetup.Reload();
            AccountingSetup.EnterEffectiveDate(DateTime.Today);
            AccountingSetup.EnterDefaultEffectiveTaxRate(taxRate1);
            AccountingSetup.SaveChanges();
            AccountingSetup.Reload();
            Assert.That(AccountingSetup.DefaultEffectiveTaxRate, Is.EqualTo(taxRate1));

            var legacySecured = new LegacySecured(Driver2, Username, Password, (int)LoginRole.SystemAdministrator);
            var companyDetail = new LegacyCompanyDetail(Driver2, CompanyId, legacySecured).Reload();
            companyDetail.EnterEffectiveTaxRate(taxRate2);
            companyDetail.SaveAndExit();

            AccountingSetup.Reload();
            Assert.That(AccountingSetup.DefaultEffectiveTaxRate, Is.EqualTo(taxRate2));
        }
    }
}
