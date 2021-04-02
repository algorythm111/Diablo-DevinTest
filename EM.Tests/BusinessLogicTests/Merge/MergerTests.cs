using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Merge;
using System;
using System.IO;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Merge
{
    public class MergerTests : BaseTest
    {
        [Theory]
        [Trait("TestCategory", "IntegrationTest")]
        [InlineData("[[FirstName]]", "John")]
        [InlineData("[[FullName]]", "Smith, John")]
        [InlineData("[[FirstName]] [[LastName]], [[AddressLine1]] [[AddressLine2]]", "John Smith, 12, Main avenue Fake city, MH")]
        public void MergeEquityHolderTag(string i, string e)
        {
            // Arrange
            int companyId = 106371; // ABCC

            var equityHolder = CreateEquityHolder();
            var result = EquityHolderRepository.CreateEquityHolder(equityHolder, companyId, 0);
            Assert.True(result.Successful, string.Join("; ", result.Errors));

            var p = new MergeContextParams()
            {
                CompanyId = companyId,
                EquityHolderId = equityHolder.Id,
            };

            // Act
            var output = Merger.Replace(i, p, MergeContextFactory);

            // Assert
            Assert.Equal(e, output);
        }

        [Theory]
        [Trait("TestCategory", "IntegrationTest")]
        [InlineData("[[Partner:HtmlSpsDoNotReply]]", "This is an automated email, and we won't receive your message if you reply. To contact us, please call 800-665-5221, option 1.")]
        [InlineData("[[Partner:LS_Quotes]]", "/v2/marketdata/quotes")]
        [InlineData("[[Partner:XXXXX|MyValue]]", "MyValue")]
        [InlineData("[[Partner:XXXXX|555-55-55]]", "555-55-55")]
        [InlineData("[[Partner:PhoneNumberStockPlanServicesTeam|555-55-55]]", "800-598-2635")]
        // [[HexToken:64:2:444|#]]
        // [[DigitToken:6|#]]
        public void MergePartnerTag(string i, string e)
        {
            // Arrange
            var mergeParams = new MergeContextParams()
            {
                PartnerId = 10,
            };

            // Act
            var output = Merger.Replace(i, mergeParams, MergeContextFactory);

            // Assert
            Assert.Equal(e, output);
        }

        private EquityHolder CreateEquityHolder()
        {
            var date = new DateTime(2001, 1, 1);

            var equityHolder = new EquityHolder()
            {
                FirstName = "John",
                LastName = "Smith",
                DateOfBirth = new DateTime(1900, 1, 1),
                EquityHolderCode = Path.GetRandomFileName().Replace(".", ""),
                AccActivationSetting = "requireOneShare",
                AsOfDate = date,
            };

            equityHolder.EquityHolderCompanyInfo.HireDate = date;

            equityHolder.ResidentialAddress.Phone = "555-55-55";
            equityHolder.ResidentialAddress.AddressLine1 = "12, Main avenue";
            equityHolder.ResidentialAddress.AddressLine2 = "Fake city, MH";
            equityHolder.ResidentialAddress.AsOfDate = date;


            return equityHolder;
        }

    }
}
