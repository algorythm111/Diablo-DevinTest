using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Merge;
using EM.Utilities.Extensions;
using Syncfusion.DocIO.DLS;
using System;
using System.IO;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Merge
{
    [Trait("TestCategory", "IntegrationTest")]
    public class MergeIntegrationTests : BaseTest
    {
        private const int companyId = 106371; // ABCC Sample Company -Certent
        private const int planId = 72665; //  ABCC LTIP 2016-AAA
        private const int partnerId = 10;

        [Theory]
        [InlineData("[[FirstName]]", "John")]
        [InlineData("[[FullName]]", "Smith, John")]
        [InlineData("[[FirstName]] [[LastName]], [[AddressLine1]] [[AddressLine2]]", "John Smith, 12, Main avenue Fake city, MH")]
        public void MergeEquityHolderTag(string i, string e)
        {
            // Arrange
            var equityHolder = CreateEquityHolder();
            AssertSuccess(EquityHolderRepository.CreateEquityHolder(equityHolder, companyId, 0));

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
        [InlineData(
            "[[FullName]] got [[SharesGranted]] ([[SharesGrantedWords]]) shares for [[MarketPriceAtAward]] ([[MarketPriceAtAwardWords]]) on [[GrantDate]] ([[GrantDateWords]])",
            "Smith, John got 1,324.0123 (one thousand three hundred and twenty-four and one hundred and twenty-three ten thousandth) shares for $100.00 (one hundred) on 04/01/2020 (first of April two thousand and twenty)")]
        public void MergeAwardTag(string i, string e)
        {
            // Arrange
            var equityHolder = CreateEquityHolder();
            AssertSuccess(EquityHolderRepository.CreateEquityHolder(equityHolder, companyId, 0));

            var award = CreateRsa(equityHolder.Id, planId);
            AssertSuccess(AwardRepository.CreateRestrictedAward(companyId, 0, award));

            var mergeContext = MergeService.CreateMergeContext()
                .WithCompanyId(companyId)
                .WithRsAwardId(award.Id);

            var merge = new Merger(mergeContext);

            // Act
            var output = merge.Text(i);

            // Assert
            Assert.Equal(e, output);
        }

        [Fact(Skip = "Dev Test")]
        public void MergeDocumentPackageTags()
        {
            // Arrange
            const int companyId = 113651; // QA-Test 3
            const int packageId = 1000090;
            const int envelopeId = 1000083;

            // Get package details
            var package = Database.DOCUMENT_PACKAGES
                .Where(x => x.DOCUMENTPACKAGEID == packageId)
                .Select(x => new { x.NAME, x.DESCRIPTION })
                .Single();

            // Get envelope recipients
            var recipients = Database.DOCUMENT_ENVELOPE_RECIPIENTS
                .Where(x => x.DOCUMENTENVELOPEID == envelopeId)
                .Select(x => new { x.DOCUMENTENVELOPERECIPIENTID, x.RecipientRole })
                .ToList();
            Assert.NotEmpty(recipients);

            // Get envelope
            var envelope = DocumentManagementService.GetEnvelopeDetail(companyId, envelopeId);

            var mergeContext = MergeService.CreateMergeContext()
                .WithCompanyId(companyId)
                .WithDocumentPackageId(packageId)
                .WithDocumentEnvelopeId(envelopeId);

            foreach (var recipient in recipients)
            {
                var recipientId = (int?)recipient.DOCUMENTENVELOPERECIPIENTID;
                mergeContext.WithDocumentEnvelopeRecipientId(recipientId);
                var merge = new Merger(mergeContext);

                // Act
                const string input = "Package: [[PACKAGENAME]], Desc: [[PACKAGEDESCRIPTION]], Code: [[ENVELOPECODE]], Role: [[RECIPIENTROLE]]";
                var output = merge.Text(input);

                // Assert
                var expected = $"Package: {package.NAME}, Desc: {package.DESCRIPTION}, Code: {envelope.EnvelopeCode}, Role: {recipient.RecipientRole}";
                Assert.Equal(expected, output);
            }
        }

        [Theory]
        [InlineData("[[Partner:HtmlSpsDoNotReply]]", "This is an automated email, and we won't receive your message if you reply. To contact us, please call 800-665-5221, option 1.")]
        [InlineData("[[Partner:LS_Quotes]]", "/v2/marketdata/quotes")]
        [InlineData("[[Partner:XXXXX|MyValue]]", "MyValue")]
        [InlineData("[[Partner:XXXXX|555-55-55]]", "555-55-55")]
        [InlineData("[[Partner:XXXXX|Phone 555-55-55]]", "Phone 555-55-55")]
        [InlineData("[[Partner:PhoneNumberStockPlanServicesTeam|555-55-55]]", "800-598-2635")]
        [InlineData("[[Partner:PHONENUMBERSTOCKPLANSERVICESTEAM|555-55-55]]", "800-598-2635")]
        public void MergePartnerTag(string i, string e)
        {
            // Arrange
            var mergeContext = MergeService.CreateMergeContext().WithPartnerId(partnerId);
            var merge = new Merger(mergeContext);

            // Act
            var output = merge.Text(i);

            // Assert
            Assert.Equal(e, output);
        }

        [Theory]
        [InlineData("[[Partner:UrlOnboarding-XXX|https://www.tdameritrade.com/stockplanservices/sol?uuid=]][[HexToken:64|#]]",
            "https://www.tdameritrade.com/stockplanservices/sol?uuid=")]
        public void MergePartnerTagDefaults(string i, string c)
        {
            // Arrange
            var mergeContext = MergeService.CreateMergeContext().WithPartnerId(partnerId);
            var merge = new Merger(mergeContext);

            // Act
            var output = merge.Text(i);

            // Assert
            Assert.Contains(c, output);
        }

        [Theory]
        [InlineData("[[HexToken:64|#]]", 64)]
        [InlineData("[[DigitToken:6|#]]", 6)]
        public void MergeCacheTag(string i, int l)
        {
            // Arrange
            var notificationQueueId = Database.NOTIFICATION_QUEUE.OrderByDescending(x => x.QUEUEID).First().QUEUEID.ToInt();
            var mergeContext = MergeService.CreateMergeContext()
                .WithNotificationQueueId(notificationQueueId);
            var merger = new Merger(mergeContext);

            // Act
            var output1 = merger.Text(i);
            var output2 = merger.Text(i);

            Assert.NotNull(output1);
            Assert.Equal(output1, output2);
            Assert.Equal(l, output1.Length);
        }

        [Fact]
        public void MergeWordDocument()
        {
            var path = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Directory.GetCurrentDirectory())), @"Files\MergeTags.docx");
            var outputFileName = Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path) + "-merged" + Path.GetExtension(path));

            var mergeContext = MergeService.CreateMergeContext().WithCompanyId(companyId);

            var exercise = TransactionRepository.GetExercises(companyId, 1, 1).FirstOrDefault();
            if (exercise != null)
            {
                mergeContext.WithExerciseId(exercise.Id);
            }

            var securityIssuance = TransactionRepository.GetSecurityTransactions(companyId, 1, 1).FirstOrDefault();
            if (securityIssuance != null)
            {
                mergeContext.WithSecurityTransactionId(securityIssuance.Id);
            }

            var merge = new Merger(mergeContext);

            var doc = new WordDocument(path, Syncfusion.DocIO.FormatType.Automatic);
            merge.WordDocument(doc);

            doc.Save(outputFileName);
            doc.Close();
        }

        [Fact]
        public void MergeHtml()
        {
            var input = "[[FirstName]] [[LastName]]";
            var expectedText = "<span>John</span> </html>Smith";
            var expectedHtml = "&lt;span&gt;John&lt;/span&gt; &lt;/html&gt;Smith";

            // Arrange
            var equityHolder = CreateEquityHolder();
            equityHolder.FirstName = "<span>John</span>";
            equityHolder.LastName = "</html>Smith";
            var result = EquityHolderRepository.CreateEquityHolder(equityHolder, companyId, 0);
            Assert.True(result.Successful, string.Join("; ", result.Errors));

            var mergeContext = MergeService.CreateMergeContext()
                .WithCompanyId(companyId)
                .WithEquityHolderId(equityHolder.Id);

            // Act
            var merge = new Merger(mergeContext);
            var outputText = merge.Text(input);
            var outputHtml = merge.Html(input);

            // Assert
            Assert.Equal(expectedText, outputText);
            Assert.Equal(expectedHtml, outputHtml);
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

            equityHolder.EmailAddress = "equityHolder@examle.com";
            return equityHolder;
        }

        private RSA CreateRsa(int equityHolderId, int planId)
        {
            DateTime date = new DateTime(2020, 4, 1);
            var vestingTemplateId = 0;

            var award = new RSA();

            award.AwardNumber = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 25);
            award.GrantDate = date;
            award.VestingStartDate = date;
            award.AccountingCreateDate = date;
            award.EquityHolder = new EquityHolder()
            {
                Id = equityHolderId
            };
            award.PlanId = planId;
            award.VestingTemplateId = vestingTemplateId;

            award.SharesGranted = 1324.01230m;
            award.MarketPriceAtAward = 100;
            award.GrantActionSetup = BusinessLogic.Plans.Enums.GrantActionSetup.AcceptanceRequired;

            return award;
        }

        private static void AssertSuccess(ISaveResult res)
        {
            Assert.True(res.Successful, string.Join("; ", res.Errors));
        }
    }
}
