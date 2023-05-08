using System.Linq;
using EM.BusinessLogic.Transactions;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Transactions
{
    public class SecurityTransactionValidationTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DistinctCertNumberTest()
        {
            var companyId = 106371; // abcc

            var certNumber = TransactionRepository.GetSecurityTransactions(companyId,1,1).FirstOrDefault()?.CertificateNumber;

            var newTrans = new SecurityTransaction();
            newTrans.CertificateNumber = certNumber.ToInt();
            newTrans.SharesIssued = 1;
            newTrans.CompanyId = companyId;

            var result = newTrans.Validate(TransactionValidationRepository);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x =>x.ErrorMessage == "Certificate numbers must be unique");
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SharesIssuedNotZeroTest()
        {
            var companyId = 106371; // abcc

            var newTrans = new SecurityTransaction();
            newTrans.CertificateNumber = 99999999;
            newTrans.SharesIssued = 0;
            newTrans.CompanyId = companyId;

            var result = newTrans.Validate(TransactionValidationRepository);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Shares Issued' must be greater than or equal to '1'.");
        }

    }
}
