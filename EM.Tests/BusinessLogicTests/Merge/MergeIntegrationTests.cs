using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Merge;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.Entities.Enums;
using EM.Utilities.Extensions;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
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
        [InlineData(
            "[[FullName]] got [[SharesGranted]] ([[SharesGrantedWords]]) shares for [[MarketPriceAtAward]] ([[MarketPriceAtAwardWords]]) on [[GrantDate]] ([[GrantDateWords]])",
            "Smith, John got 1,324.0123 (one thousand three hundred and twenty-four and one hundred and twenty-three ten thousandth) shares for $100.00 (one hundred) on 04/01/2020 (first of April two thousand and twenty)")]
        public void MergeAwardTag(string i, string e)
        {
            // Arrange
            var equityHolder = CreateEquityHolder();
            var equityHolderResult = EquityHolderRepository.CreateEquityHolder(equityHolder, companyId, 0);
            Assert.True(equityHolderResult.Successful, string.Join("; ", equityHolderResult.Errors));

            var award = CreateRsa(equityHolder.Id, planId);
            var result = AwardRepository.CreateRestrictedAward(companyId, 0, award);
            Assert.True(result.Successful, string.Join("; ", result.Errors));

            var mergeContext = MergeService.CreateMergeContext()
                .WithCompanyId(companyId)
                .WithRsAwardId(award.Id);

            var merge = new Merger(mergeContext);

            // Act
            var output = merge.Text(i);

            // Assert
            Assert.Equal(e, output);
        }

        [Fact]
        public void MergeDocManagementTag()
        {
            // Arrange
            var companyId = 157670; // 157670 Production QA Automation Document Management
            var planId = 95695; // 95695 Doc Management 2010 Test Plan
            var userId = 0; // don't care about the user
            var roleId = 22; // SOA

            FeatureRepository.EnableFeatureForCompany(FeatureCode.DocumentManagement, companyId);

            // Create an equity holder
            var equityHolder = CreateEquityHolder();
            var equityHolderResult = EquityHolderRepository.CreateEquityHolder(equityHolder, companyId, userId);
            AssertSuccess(equityHolderResult);

            // Create grant package code
            var grantPackageCode = CreateGrantPackageCode();
            var grantPackageCodeResult = LookupRepository.SaveLookup(grantPackageCode, companyId, userId, roleId);
            AssertSuccess(grantPackageCodeResult);
            var grantPackageCodeId = grantPackageCodeResult.CreatedIds.Single();

            // Create award
            var award = CreateRsa(equityHolder.Id, planId);
            award.GrantPackageCode = grantPackageCode.Value;
            AwardRepository.CreateRestrictedAward(companyId, userId, award);
            AwardRepository.ActivatePendingRS(award.Id, companyId, userId);

            // Create package
            var package = CreateGrantAcceptancePackage(companyId, grantPackageCodeId);
            package.Name = grantPackageCode.Value; // ???
            var packageResult = DocumentManagementService.CreatePackage(package, userId, companyId);
            AssertSuccess(packageResult);

            // Release package
            var a = new List<LinkedGrantPackageCodeEnvelopeDTO>() { new LinkedGrantPackageCodeEnvelopeDTO()
                {
                    DisplayName = equityHolder.DisplayName,
                    EntityId = award.Id,
                    EquityHolderCode = equityHolder.EquityHolderCode,
                    FirstName = equityHolder.FirstName,
                    GrantDate = award.GrantDate,
                    GrantNumber=  award.AwardNumber,
                    GrantPackageCode = award.GrantPackageCode,
                     GrantStatus = "Inactive",
                     GrantType = award.AwardType.ToString(),
                     LastName = equityHolder.LastName,
                     LinkType = RecipientLinkType.RsAward,
                     PlanId = planId,
                     PlanName = award.PlanName,
                     PlanSequenceNumber = 1,
                     Status = EnvelopeStatus.Pending,
                     StatusDate = null,
                }
            };

            var res = DocumentManagementService.ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, (int)package.Id, a).Result;
            AssertSuccess(res);

            // DocumentManagementService.GetEnvelopeRecipients(companyId, (int)envs.pageData.First().EnvelopeId);
            // var envs = DocumentManagementService.GetLinkedGrantPackageCodeEnvelopes(companyId, (int)package.Id, 1, 1, null, null);

            // Create merger
            var mergeContext = MergeService.CreateMergeContext()
                .WithCompanyId(companyId)
                .WithDocumentPackageId((int)package.Id);
            var merge = new Merger(mergeContext);

            // Act
            var i = "[[PACKAGENAME]] [[PACKAGEDESCRIPTION]] [[ENVELOPECODE]] [[RECIPIENTROLE]]";
            var e = $"{package.Name} {package.Description} ENV-1 SIGNER";
            var output = merge.Text(i);

            // Assert
            Assert.Equal(e, output);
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

        private GrantAcceptancePackage CreateGrantAcceptancePackage(int companyId, int grantPackageCodeId)
        {
            var package = new GrantAcceptancePackage()
            {
                CompanyId = companyId,
                Description = "GrantAcceptancePackage description",
                Name = Guid.NewGuid().ToString().Replace('-', ' ').ToUpperInvariant(),
                Recipients = new List<IRecipient>(),
                Documents = new List<Document>() {
                    new Document()
                    {
                        Data = new byte[0],
                        CategoryId = 14,
                        ContentLength = 0,
                        ContentType = "text/html",
                        Description = "Desc",
                        FileName = "FileName.doc",
                        Name = "Doc Name",
                        DocumentIndex = 1,
                    }
                }
            };

            var link = new GrantPackageCodeLink
            {
                GrantPackageCodeId = grantPackageCodeId
            };

            var recipient = new DynamicRecipient
            {
                Authentication = RecipientAuth.Portal,
                Links = new List<ILink>(),
                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                Role = RecipientRole.Signer,
                RecipientIndex = 1,
            };

            recipient.Links.Add(link);
            package.Recipients.Add(recipient);

            return package;
        }

        private static LookupCategoryValueDomain CreateGrantPackageCode()
        {
            return new LookupCategoryValueDomain
            {
                Id = (int)LookupCategory.GrantPackageCode,
                Value = Guid.NewGuid().ToString().Replace("-", "").ToUpperInvariant(),
                Description = "Grant Package Code description",
            };
        }

        private static void AssertSuccess(ISaveResult res)
        {
            Assert.True(res.Successful, string.Join("; ", res.Errors));
        }
    }
}
