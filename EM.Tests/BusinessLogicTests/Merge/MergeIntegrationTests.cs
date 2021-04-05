using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Merge;
using EM.Utilities.Extensions;
using System;
using System.IO;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Merge
{
    [Trait("TestCategory", "IntegrationTest")]
    public class MergeIntegrationTests : BaseTest
    {
        [Theory]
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

            var mergeContext = MergeService.CreateMergeContext()
                .WithCompanyId(companyId)
                .WithEquityHolderId(equityHolder.Id);

            var merge = new Merger(mergeContext);

            // Act
            var output = merge.Text(i);

            // Assert
            Assert.Equal(e, output);
        }

        [Theory]
        [InlineData("[[Partner:HtmlSpsDoNotReply]]", "This is an automated email, and we won't receive your message if you reply. To contact us, please call 800-665-5221, option 1.")]
        [InlineData("[[Partner:LS_Quotes]]", "/v2/marketdata/quotes")]
        [InlineData("[[Partner:XXXXX|MyValue]]", "MyValue")]
        [InlineData("[[Partner:XXXXX|555-55-55]]", "555-55-55")]
        [InlineData("[[Partner:PhoneNumberStockPlanServicesTeam|555-55-55]]", "800-598-2635")]
        [InlineData("[[Partner:PHONENUMBERSTOCKPLANSERVICESTEAM|555-55-55]]", "800-598-2635")]
        public void MergePartnerTag(string i, string e)
        {
            // Arrange
            var mergeContext = MergeService.CreateMergeContext().WithPartnerId(10);
            var merge = new Merger(mergeContext);

            // Act
            var output = merge.Text(i);

            // Assert
            Assert.Equal(e, output);
        }

        [Theory]
        [InlineData("[[HexToken:64|#]]", 64)]
        [InlineData("[[DigitToken:6|#]]", 6)]
        public void MergeCacheTag(string i, int l)
        {
            // Arrange
            var mergeContextParams = new MergeContextParams()
            {
                NotificationQueueId = Database.NOTIFICATION_QUEUE.OrderByDescending(x => x.QUEUEID).First().QUEUEID.ToInt(),
            };
            var mergeContext = MergeService.CreateMergeContext(mergeContextParams);
            var merger = new Merger(mergeContext);

            // Act
            var output1 = merger.Text(i);
            var output2 = merger.Text(i);

            Assert.NotNull(output1);
            Assert.Equal(output1, output2);
            Assert.Equal(l, output1.Length);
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
