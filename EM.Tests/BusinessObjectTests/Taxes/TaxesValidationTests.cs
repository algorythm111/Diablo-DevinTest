using System.Linq;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Taxes.Validation;
using Xunit;
using System;

namespace EM.Tests.BusinessObjectTests.Taxes
{
    public class TaxesValidationTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateTaxPaymentPassTest()
        {

            // setup
            var validator = new TaxPaymentConfigurationValidator();
            var tax = new TaxPaymentConfiguration();
            tax.DefaultTaxPaymentMethod = TaxPaymentMethod.CashCheck;
            tax.TaxEvent = "test";

            // test
            var validation = validator.Validate(tax);

            // assert
            Assert.Equal(true,validation.IsValid);
            Assert.Equal(0,validation.Errors.Count);
        }

        [Obsolete]
        [Fact(Skip = "validation no longer required")]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateTaxPaymentFailSTCTest()
        {

            // setup
            var validator = new TaxPaymentConfigurationValidator();
            var tax = new TaxPaymentConfiguration();
            tax.DefaultTaxPaymentMethod = TaxPaymentMethod.SellToCover;
            tax.TaxEvent = "test";

            // test
            var validation = validator.Validate(tax);

            // assert
            Assert.Equal(false, validation.IsValid);
            Assert.Equal(1, validation.Errors.Count);
            Assert.Equal(true, validation.Errors.Any(x => x.ErrorMessage == "Blackout tax payment default required when default tax payment is Sell to Cover"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateTaxPaymentFailBlackoutTest()
        {

            // setup
            var validator = new TaxPaymentConfigurationValidator();
            var tax = new TaxPaymentConfiguration();
            tax.DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Loan;
            tax.TaxEvent = "test";

            // test
            var validation = validator.Validate(tax);

            // assert
            Assert.Equal(false, validation.IsValid);
            Assert.Equal(1, validation.Errors.Count);
            Assert.Equal(true, validation.Errors.Any(x => x.ErrorMessage == "Blackout tax payment default is selected, and the non-blackout tax payment default is missing"));
        }

    }
}
