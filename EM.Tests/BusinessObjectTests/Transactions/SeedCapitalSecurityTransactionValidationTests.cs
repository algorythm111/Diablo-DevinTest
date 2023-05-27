using System.Linq;
using EM.BusinessLogic.Transactions;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Transactions
{
    public class SeedCapitalSecurityTransactionValidationTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DistinctCertNumberTest()
        {
            var companyId = 154526; // CapCo test company

            var certNumber = TransactionRepository.GetSeedCapitalSecurityTransactions(companyId,1,1).FirstOrDefault()?.CertificateNumber;

            var newTrans = new SeedCapitalSecurityTransaction();
            newTrans.CertificateNumber = certNumber.ToInt();
            newTrans.CompanyId = companyId;

            var result = newTrans.Validate(TransactionValidationRepository);
            Assert.False(result.IsValid);
            if (newTrans.CertificateNumber > 0)
            {
                Assert.Contains(result.Errors, x => x.ErrorMessage == "Certificate numbers must be unique");
            }
            // case where no SeedCapital records exist yet
            else
            {
                Assert.Contains(result.Errors, x => x.ErrorMessage == "'Certificate Number' must be greater than '0'.");
                Assert.Contains(result.Errors, x => x.ErrorMessage == "'Debt Issued' must be greater than '0'.");
                Assert.Contains(result.Errors, x => x.ErrorMessage == "'Equity Holder Id' must be greater than '0'.");
            }
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void NoCertNumberTest()
        {
            var companyId = 106371; // abcc

            var newTrans = new SeedCapitalSecurityTransaction();
            newTrans.CompanyId = companyId;

            var result = newTrans.Validate(TransactionValidationRepository);
            Assert.False(result.IsValid);
        }
    }
}
