using System;
using System.Linq;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Validation;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Transactions
{
    public class RepurchaseValidationTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RepurchaseFailValidationTest()
        {
            var repurchaseDetails = new Repurchase();
            var validator = new RepurchaseValidator(TransactionRepository);
            repurchaseDetails.OriginalSecurityTransactionId = 2448885; // shares issued = 500
            repurchaseDetails.RepurchaseDate = DateTime.Now;
            repurchaseDetails.RepurchasePrice = 10m;
            repurchaseDetails.SharesToRepurchase = 5000;
            var validationResult = validator.Validate(repurchaseDetails);
            Assert.False(validationResult.IsValid);
            Assert.Contains(validationResult.Errors, x => x.ErrorMessage == "Repurchase shares cannnot be greater than shares issued.");
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RepurchasePassValidationTest()
        {
            var repurchaseDetails = new Repurchase();
            var validator = new RepurchaseValidator(TransactionRepository);
            repurchaseDetails.OriginalSecurityTransactionId = 2448885; // shares issued = 500
            repurchaseDetails.RepurchaseDate = DateTime.Now;
            repurchaseDetails.RepurchasePrice = 10m;
            repurchaseDetails.SharesToRepurchase = 50;
            var validationResult = validator.Validate(repurchaseDetails);
            Assert.True(validationResult.IsValid);
        }
    }
}
