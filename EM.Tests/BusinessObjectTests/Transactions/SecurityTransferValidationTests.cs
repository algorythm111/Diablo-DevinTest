using System;
using System.Linq;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Validation;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Transactions
{
    public class SecurityTransferValidationTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidSecurityTransferTest()
        {
            var securityTransfer = new SecurityTransfer();
            var validator = new SecurityTransferValidator(TransactionRepository);
            securityTransfer.OriginalSecurityTransactionId = 2448885; // shares issued = 500
            securityTransfer.SharesTransferred = 1000;
            securityTransfer.TransferDate = DateTime.Now;
            securityTransfer.TargetEquityholderId = 100; // doesn't matter. we're not validating ids
            var validationResult = validator.Validate(securityTransfer);
            Assert.False(validationResult.IsValid);
            Assert.Contains(validationResult.Errors, x => x.ErrorMessage == "Shares to transfer cannot exceed shares issued.");
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void InValidSecurityTransferTest()
        {
            var securityTransfer = new SecurityTransfer();
            var validator = new SecurityTransferValidator(TransactionRepository);
            securityTransfer.OriginalSecurityTransactionId = 2448885; // shares issued = 500
            securityTransfer.SharesTransferred = 100;
            securityTransfer.TransferDate = DateTime.Now;
            securityTransfer.TargetEquityholderId = 100; // doesn't matter. we're not validating ids
            var validationResult = validator.Validate(securityTransfer);
            Assert.True(validationResult.IsValid);
        }
    }
}
