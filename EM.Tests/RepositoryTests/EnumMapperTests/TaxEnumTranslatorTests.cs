using EM.BusinessLogic.Taxes.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class TaxEnumTranslatorTests
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTaxPaymentMethodToEnum()
        {
            var translator = new TaxEnumTranslator();

            var code = TaxPaymentMethod.CashCheck;
            var result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal("CASH", result);

            code = TaxPaymentMethod.FromAccount;
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal("ACCOUNT", result);

            code = TaxPaymentMethod.Loan;
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal("LOAN", result);

            code = TaxPaymentMethod.PayrollWithholding;
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal("PAYROLL", result);

            code = TaxPaymentMethod.SellAll;
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal("PROCEEDS", result);

            code = TaxPaymentMethod.SellToCover;
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal("STC", result);

            code = TaxPaymentMethod.StockSwap;
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal("STOCKSWAP", result);

            code = TaxPaymentMethod.WithholdToCover;
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal("WHTC", result);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTaxPaymentMethodFromEnum()
        {
            var translator = new TaxEnumTranslator();

            var code = "CASH";
            var result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal(TaxPaymentMethod.CashCheck, result);

            code = "ACCOUNT";
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal(TaxPaymentMethod.FromAccount, result);

            code = "LOAN";
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal(TaxPaymentMethod.Loan, result);

            code = "PAYROLL";
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal(TaxPaymentMethod.PayrollWithholding, result);

            code = "PROCEEDS";
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal(TaxPaymentMethod.SellAll, result);

            code = "STC";
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal(TaxPaymentMethod.SellToCover, result);

            code = "STOCKSWAP";
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal(TaxPaymentMethod.StockSwap, result);

            code = "WHTC";
            result = translator.TranslateTaxPaymentMethod(code);
            Assert.Equal(TaxPaymentMethod.WithholdToCover, result);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTaxEventTypeToEnumTest()
        {
            var translator = new TaxEnumTranslator();

            var code = TaxEventType.VestWithRelease;
            var result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("NV", result);

            code = TaxEventType.VestWithDeferral;
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("DV", result);

            code = TaxEventType.CRSUPayoutWithRelease;
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("CRSUPayout", result);

            code = TaxEventType.DeferredRelease;
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("DR", result);

            code = TaxEventType._83b;
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("83b", result);

            code = TaxEventType.RSURetirementEligibilityDate;
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("RSUREDate", result);

            code = TaxEventType.RSUVestWithReleaseAfterRetirementEligibility;
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("RSUREVestWRel", result);

            code = TaxEventType.RSUVestWithDeferralAfterRetirementEligibility;
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("RSUREVestWDef", result);
            
            code = TaxEventType.RSARetirementEligibilityDate;
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("RSAREDate", result);

            code = TaxEventType.RSAVestWithReleaseAfterRetirementEligibility;
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("RSAREVestWRel", result);

            code = TaxEventType.RSAVestWithDeferralAfterRetirementEligibility;
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal("RSAREVestWDef", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateTaxEventTypeFromEnumTest()
        {
            var translator = new TaxEnumTranslator();

            var code = "NV";
            var result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType.VestWithRelease, result);

            code = "DV";
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType.VestWithDeferral, result);

            code = "CRSUPayout";
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType.CRSUPayoutWithRelease, result);

            code = "DR";
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType.DeferredRelease, result);

            code = "83b";
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType._83b, result);

            code = "RSUREDate";
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType.RSURetirementEligibilityDate, result);

            code = "RSUREVestWRel";
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType.RSUVestWithReleaseAfterRetirementEligibility, result);

            code = "RSUREVestWDef";
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType.RSUVestWithDeferralAfterRetirementEligibility, result);
            
            code = "RSAREDate";
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType.RSARetirementEligibilityDate, result);

            code = "RSAREVestWRel";
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType.RSAVestWithReleaseAfterRetirementEligibility, result);

            code = "RSAREVestWDef";
            result = translator.TranslateRSTaxEventType(code);
            Assert.Equal(TaxEventType.RSAVestWithDeferralAfterRetirementEligibility, result);
        }
    }
}
