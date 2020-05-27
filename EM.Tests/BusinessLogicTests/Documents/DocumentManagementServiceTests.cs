using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using FluentAssertions;
using System;
using System.Collections.Generic;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Documents
{
    public class DocumentManagementServiceTests : BaseTest
    {

        //[Fact]
        //[Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "DevTest")]
        [Trait("TestCategory", "DevTest")]
        public void CreateDocumentPackageTest()
        {
            var package = new GrantAcceptancePackage()
            {
                CompanyId = 153962,
                Description = "Package to test the creation of a grant acceptance package",
                Name = "Test Create Grant Acceptance",
                Documents = new List<Document>()
                {
                    new Document()
                    {
                        ContentLength = 1210,
                        ContentType = "text/html",
                        Description = "Document to test the creation of a grant acceptance package",
                        FileName = "GrantAcceptance.html",
                        Data = new byte[] { 0xef, 0xbb, 0xbf, 0x3c, 0x21, 0x44, 0x4f, 0x43, 0x54, 0x59, 0x50, 0x45, 0x20, 0x68, 0x74, 0x6d, 0x6c, 0x20, 0x50, 0x55, 0x42, 0x4c, 0x49, 0x43, 0x20, 0x22, 0x2d, 0x2f, 0x2f, 0x57, 0x33, 0x43, 0x2f, 0x2f, 0x44, 0x54, 0x44, 0x20, 0x58, 0x48, 0x54, 0x4d, 0x4c, 0x20, 0x31, 0x2e, 0x30, 0x20, 0x54, 0x72, 0x61, 0x6e, 0x73, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x2f, 0x2f, 0x45, 0x4e, 0x22, 0x20, 0x22, 0x68, 0x74, 0x74, 0x70, 0x3a, 0x2f, 0x2f, 0x77, 0x77, 0x77, 0x2e, 0x77, 0x33, 0x2e, 0x6f, 0x72, 0x67, 0x2f, 0x54, 0x52, 0x2f, 0x78, 0x68, 0x74, 0x6d, 0x6c, 0x6c, 0x2f, 0x44, 0x54, 0x44, 0x2f, 0x78, 0x68, 0x74, 0x6d, 0x6c, 0x6c, 0x2d, 0x74, 0x72, 0x61, 0x6e, 0x73, 0x69, 0x74, 0x69, 0x6f, 0x6e, 0x61, 0x6c, 0x2e, 0x64, 0x74, 0x64, 0x22, 0x3e, 0x0a, 0x3c, 0x68, 0x74, 0x6d, 0x6c, 0x20, 0x78, 0x6d, 0x6c, 0x6e, 0x73, 0x3d, 0x22, 0x68, 0x74, 0x74, 0x70, 0x3a, 0x2f, 0x2f, 0x77, 0x77, 0x77, 0x2e, 0x77, 0x33, 0x2e, 0x6f, 0x72, 0x67, 0x2f, 0x31, 0x39, 0x39, 0x39, 0x2f, 0x78, 0x68, 0x74, 0x6d, 0x6c, 0x22, 0x3e, 0x0a, 0x3c, 0x68, 0x65, 0x61, 0x64, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x6d, 0x65, 0x74, 0x61, 0x20, 0x68, 0x74, 0x74, 0x70, 0x2d, 0x65, 0x71, 0x75, 0x69, 0x76, 0x3d, 0x22, 0x43, 0x6f, 0x6e, 0x74, 0x65, 0x6e, 0x74, 0x2d, 0x54, 0x79, 0x70, 0x65, 0x22, 0x20, 0x63, 0x6f, 0x6e, 0x74, 0x65, 0x6e, 0x74, 0x3d, 0x22, 0x74, 0x65, 0x78, 0x74, 0x2f, 0x68, 0x74, 0x6d, 0x6c, 0x3b, 0x20, 0x63, 0x68, 0x61, 0x72, 0x73, 0x65, 0x74, 0x3d, 0x75, 0x74, 0x66, 0x2d, 0x38, 0x22, 0x20, 0x49, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x74, 0x69, 0x74, 0x6c, 0x65, 0x3e, 0x55, 0x6e, 0x74, 0x69, 0x74, 0x6c, 0x65, 0x64, 0x20, 0x44, 0x6f, 0x63, 0x75, 0x6d, 0x65, 0x6e, 0x74, 0x3c, 0x2f, 0x74, 0x69, 0x74, 0x6c, 0x65, 0x3e, 0x0a, 0x3c, 0x2f, 0x68, 0x65, 0x61, 0x64, 0x3e, 0x0a, 0x3c, 0x62, 0x6f, 0x64, 0x79, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x5b, 0x5b, 0x46, 0x49, 0x52, 0x53, 0x54, 0x4e, 0x41, 0x4d, 0x45, 0x5d, 0x5d, 0x20, 0x5b, 0x5b, 0x4c, 0x41, 0x53, 0x54, 0x4e, 0x41, 0x4d, 0x45, 0x5d, 0x5d, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x50, 0x61, 0x72, 0x74, 0x69, 0x63, 0x69, 0x70, 0x61, 0x6e, 0x74, 0x20, 0x49, 0x44, 0x3a, 0x20, 0x5b, 0x5b, 0x50, 0x41, 0x52, 0x54, 0x49, 0x43, 0x49, 0x50, 0x41, 0x4e, 0x54, 0x49, 0x44, 0x5d, 0x5d, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x5b, 0x5b, 0x44, 0x45, 0x50, 0x41, 0x52, 0x54, 0x4d, 0x45, 0x4e, 0x54, 0x5d, 0x5d, 0x20, 0x44, 0x65, 0x70, 0x61, 0x72, 0x74, 0x6d, 0x65, 0x6e, 0x74, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x70, 0x3e, 0x44, 0x65, 0x61, 0x72, 0x20, 0x5b, 0x5b, 0x46, 0x49, 0x52, 0x53, 0x54, 0x4e, 0x41, 0x4d, 0x45, 0x5d, 0x5d, 0x2c, 0x3c, 0x2f, 0x70, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x70, 0x3e, 0x59, 0x6f, 0x75, 0x20, 0x68, 0x61, 0x76, 0x65, 0x20, 0x72, 0x65, 0x63, 0x65, 0x69, 0x76, 0x65, 0x64, 0x20, 0x61, 0x20, 0x67, 0x72, 0x61, 0x6e, 0x74, 0x20, 0x77, 0x69, 0x74, 0x68, 0x20, 0x74, 0x68, 0x65, 0x20, 0x66, 0x6f, 0x6c, 0x6c, 0x6f, 0x77, 0x69, 0x6e, 0x67, 0x20, 0x70, 0x61, 0x72, 0x61, 0x6d, 0x65, 0x74, 0x65, 0x72, 0x73, 0x3a, 0x3c, 0x2f, 0x70, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x50, 0x6c, 0x61, 0x6e, 0x20, 0x4e, 0x61, 0x6d, 0x65, 0x3c, 0x2f, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x3a, 0x20, 0x5b, 0x5b, 0x53, 0x54, 0x4f, 0x43, 0x4b, 0x4f, 0x50, 0x54, 0x49, 0x4f, 0x4e, 0x50, 0x4c, 0x41, 0x4e, 0x4e, 0x41, 0x4d, 0x45, 0x5d, 0x5d, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x41, 0x77, 0x61, 0x72, 0x64, 0x20, 0x4e, 0x75, 0x6d, 0x62, 0x65, 0x72, 0x3c, 0x2f, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x3a, 0x20, 0x5b, 0x5b, 0x47, 0x52, 0x41, 0x4e, 0x54, 0x4e, 0x55, 0x4d, 0x42, 0x45, 0x52, 0x5d, 0x5d, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x53, 0x68, 0x61, 0x72, 0x65, 0x73, 0x20, 0x47, 0x72, 0x61, 0x6e, 0x74, 0x65, 0x64, 0x3c, 0x2f, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x3a, 0x20, 0x5b, 0x5b, 0x53, 0x48, 0x41, 0x52, 0x45, 0x53, 0x47, 0x52, 0x41, 0x4e, 0x54, 0x45, 0x44, 0x5d, 0x5d, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x41, 0x77, 0x61, 0x72, 0x64, 0x20, 0x54, 0x79, 0x70, 0x65, 0x3c, 0x2f, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x3a, 0x20, 0x5b, 0x5b, 0x47, 0x52, 0x41, 0x4e, 0x54, 0x54, 0x59, 0x50, 0x45, 0x5d, 0x5d, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x41, 0x77, 0x61, 0x72, 0x64, 0x20, 0x44, 0x61, 0x74, 0x65, 0x3c, 0x2f, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x3a, 0x20, 0x5b, 0x5b, 0x47, 0x52, 0x41, 0x4e, 0x54, 0x44, 0x41, 0x54, 0x45, 0x5d, 0x5d, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x41, 0x77, 0x61, 0x72, 0x64, 0x20, 0x50, 0x72, 0x69, 0x63, 0x65, 0x3c, 0x2f, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x3a, 0x20, 0x5b, 0x5b, 0x47, 0x52, 0x41, 0x4e, 0x54, 0x50, 0x52, 0x49, 0x43, 0x45, 0x5d, 0x5d, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x56, 0x65, 0x73, 0x74, 0x69, 0x6e, 0x67, 0x20, 0x53, 0x63, 0x68, 0x65, 0x64, 0x75, 0x6c, 0x65, 0x3c, 0x2f, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x3a, 0x20, 0x5b, 0x5b, 0x41, 0x4c, 0x4c, 0x56, 0x45, 0x53, 0x54, 0x53, 0x45, 0x47, 0x53, 0x5d, 0x5d, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x45, 0x78, 0x70, 0x69, 0x72, 0x61, 0x74, 0x69, 0x6f, 0x6e, 0x20, 0x44, 0x61, 0x74, 0x65, 0x3c, 0x2f, 0x73, 0x74, 0x72, 0x6f, 0x6e, 0x67, 0x3e, 0x3a, 0x20, 0x5b, 0x5b, 0x47, 0x52, 0x41, 0x4e, 0x54, 0x45, 0x58, 0x50, 0x49, 0x52, 0x41, 0x54, 0x49, 0x4f, 0x4e, 0x44, 0x41, 0x54, 0x45, 0x5d, 0x5d, 0x3c, 0x62, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x70, 0x3e, 0x49, 0x66, 0x20, 0x79, 0x6f, 0x75, 0x20, 0x68, 0x61, 0x76, 0x65, 0x20, 0x61, 0x6e, 0x79, 0x20, 0x71, 0x75, 0x65, 0x73, 0x74, 0x69, 0x6f, 0x6e, 0x73, 0x2c, 0x20, 0x63, 0x6f, 0x6e, 0x74, 0x61, 0x63, 0x74, 0x20, 0x4d, 0x61, 0x72, 0x79, 0x20, 0x53, 0x6d, 0x69, 0x74, 0x68, 0x20, 0x61, 0x74, 0x20, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x20, 0x34, 0x35, 0x34, 0x32, 0x2e, 0x3c, 0x2f, 0x70, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x70, 0x3e, 0x54, 0x68, 0x61, 0x6e, 0x6b, 0x20, 0x79, 0x6f, 0x75, 0x2e, 0x3c, 0x2f, 0x70, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x68, 0x72, 0x20, 0x2f, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x70, 0x3e, 0x53, 0x69, 0x67, 0x6e, 0x61, 0x74, 0x75, 0x72, 0x65, 0x3c, 0x2f, 0x70, 0x3e, 0x0a, 0x20, 0x20, 0x20, 0x20, 0x3c, 0x70, 0x3e, 0x5b, 0x5b, 0x53, 0x49, 0x47, 0x4e, 0x41, 0x54, 0x55, 0x52, 0x45, 0x5d, 0x5d, 0x26, 0x65, 0x6d, 0x73, 0x70, 0x3b, 0x5b, 0x5b, 0x53, 0x49, 0x47, 0x4e, 0x41, 0x54, 0x55, 0x52, 0x45, 0x5f, 0x44, 0x41, 0x54, 0x45, 0x5d, 0x5d, 0x3c, 0x2f, 0x70, 0x3e, 0x0a, 0x3c, 0x2f, 0x62, 0x6f, 0x64, 0x79, 0x3e, 0x0a, 0x3c, 0x2f, 0x68, 0x74, 0x6d, 0x6c, 0x3e, 0x0d, 0x0a },
                        Name = "Test Grant Acceptance Document",
                        Ordinal = 1,
                        UseMergeTags = true
                    }
                },
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.Portal,
                        DynamicType = RecipientDynamicType.LinkedGrants,
                        Ordinal = 1,
                        Role = RecipientRole.Signer
                    },
                    new EquityHolderRecipient()
                    {
                        Authentication = RecipientAuth.None,
                        EquityHolderId = 5470498,
                        Ordinal = 2,
                        Role = RecipientRole.CarbonCopy
                    }
                }
            };
            var result = DocumentManagementService.CreatePackage(package, 0, 153962);
        }


        [Fact(Skip = "DevTest")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void CreatePackages()
        {
            this.CreateDistributionPackagesNoEnvelopes();
            this.CreateExerciseAcceptancePackagesNoEnvelopes();
            this.CreateGrantAcceptancePackage();
            this.CreateSignaturePackage();
        }

        //0-4
        private void CreateDistributionPackagesNoEnvelopes()
        {
            this.DocumentManagementService.CreatePackage(new DistributionPackage()
            {
                Description = "dist group package",
                Name = "dist group package 7",
                EffectiveDate = DateTime.Now.AddDays(5),
                PublicToParticipantPortal = true,
                Documents = new List<Document>()
                {
                    this.CreateDummyDoc(1, false)
                },
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        Ordinal = 1,
                        Role = RecipientRole.Signer,
                        DynamicType = RecipientDynamicType.LinkedEquityHolders,
                        Links = new List<ILink>()
                        {
                            new EquityHolderLink()
                            {
                                EquityHolderId = 5470500
                            }
                        }
                    }
                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new DistributionPackage()
            {
                Description = "dist group package",
                Name = "dist group package 2",
                EffectiveDate = DateTime.Now.AddDays(5),
                PublicToParticipantPortal = true,
                Documents = new List<Document>()
                {
                    this.CreateDummyDoc(1, false)
                },
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        Ordinal = 1,
                        Role = RecipientRole.Signer,
                        DynamicType = RecipientDynamicType.LinkedGrants,
                        Links = new List<ILink>()
                        {
                            new StockOptionLink()
                            {
                                GrantId = 8367515
                            }
                        }
                    }
                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new DistributionPackage()
            {
                Description = "dist group package",
                Name = "dist group package 3",
                EffectiveDate = DateTime.Now,
                PublicToParticipantPortal = true,
                Documents = new List<Document>()
                {
                    this.CreateDummyDoc(1, false)
                },
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        Ordinal = 1,
                        Role = RecipientRole.Signer,
                        DynamicType = RecipientDynamicType.LinkedGrants,
                        Links = new List<ILink>()
                        {
                            new RsAwardLink()
                            {
                                RsAwardId = 6781422
                            }
                        }
                    }
                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new DistributionPackage()
            {
                Description = "dist group package",
                Name = "dist group package 4",
                EffectiveDate = DateTime.Now,
                PublicToParticipantPortal = true,
                Documents = new List<Document>()
                {
                    this.CreateDummyDoc(1, false)
                },
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        Ordinal = 1,
                        Role = RecipientRole.Signer,
                        DynamicType = RecipientDynamicType.LinkedPlans,
                        Links = new List<ILink>()
                        {
                            new PlanLink()
                            {
                                StockOptionPlanId = 73845
                            }
                        }
                    }
                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new DistributionPackage()
            {
                Description = "dist group package",
                Name = "dist group package 5",
                EffectiveDate = DateTime.Now,
                PublicToParticipantPortal = true,
                Documents = new List<Document>()
                {
                    this.CreateDummyDoc(1, false)
                },
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        Ordinal = 1,
                        Role = RecipientRole.Signer,
                        DynamicType = RecipientDynamicType.LinkedSecurities,
                        Links = new List<ILink>()
                        {
                            new SecurityLink()
                            {
                                SecurityId = 66750
                            }
                        }
                    }
                }
            }, 0, 153323);
            // Not sure what security issue is at this time
            //this.DocumentManagementService.CreatePackage(new Distribution()
            //{
            //    Description = "dist group package",
            //    Name = "dist group package 6",
            //EffectiveDate = DateTime.Now,
            //    PublicToParticipantPortal = true,
            //    Documents = new List<Document>()
            //    {
            //        this.CreateDummyDoc(1)
            //    },
            //    Recipients = new List<IRecipient>()
            //    {
            //        new Dynamic()
            //        {
            //            Authentication = RecipientAuth.EmailTwoFactor,
            //            Ordinal = 1,
            //            Role = RecipientRole.Signer,
            //            DynamicType = RecipientDynamicType.LinkedSecurityIssues,
            //            Links = new List<ILink>()
            //            {
            //                new SecurityIssue()
            //                {
            //                    SecurityIssueId = 5470500
            //                }
            //            }
            //        }
            //    }
            //}, 0, 153323);
            // Not working on seed capital at this time
            //this.DocumentManagementService.CreatePackage(new Distribution()
            //{
            //    Description = "dist group package",
            //    Name = "dist group package 7",
            //EffectiveDate = DateTime.Now,
            //    PublicToParticipantPortal = true,
            //    Documents = new List<Document>()
            //    {
            //        this.CreateDummyDoc(1)
            //    },
            //    Recipients = new List<IRecipient>()
            //    {
            //        new Dynamic()
            //        {
            //            Authentication = RecipientAuth.EmailTwoFactor,
            //            Ordinal = 1,
            //            Role = RecipientRole.Signer,
            //            DynamicType = RecipientDynamicType.LinkedSeedCapitalIssues,
            //            Links = new List<ILink>()
            //            {
            //                new SeedCapitalIssue()
            //                {
            //                    SeedCapitalIssuanceId = 66750
            //                }
            //            }
            //        }
            //    }
            //}, 0, 153323);
        }

        //5-6
        private void CreateExerciseAcceptancePackagesNoEnvelopes()
        {
            this.DocumentManagementService.CreatePackage(new ExerciseAcceptancePackage()
            {
                Description = "Exercise Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Exercise Package 1",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        DynamicType = RecipientDynamicType.LinkedPlans,
                        Email = null,
                        FirstName = null,
                        LastName = null,
                        Ordinal = 1,
                        Links = new List<ILink>()
                        {
                            new EquityHolderLink()
                            {
                                EquityHolderId = 5470500
                            }
                        },
                        Phone = null,
                        Role = RecipientRole.Signer
                    }
                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new ExerciseAcceptancePackage()
            {
                Description = "Exercise Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Exercise Package 2",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        DynamicType = RecipientDynamicType.LinkedPlans,
                        Email = null,
                        FirstName = null,
                        LastName = null,
                        Ordinal = 1,
                        Links = new List<ILink>()
                        {
                            new EquityHolderLink()
                            {
                                EquityHolderId = 5470500
                            }
                        },
                        Phone = null,
                        Role = RecipientRole.Signer
                    },
                    new CompanyContactRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        CompanyContactId = 1,
                        Ordinal = 2,
                        Role = RecipientRole.Signer
                    }
                }
            }, 0, 153323);
        }

        //7-9
        private void CreateGrantAcceptancePackage()
        {
            this.DocumentManagementService.CreatePackage(new GrantAcceptancePackage()
            {
                Description = "Grant Acceptance Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Grant Acceptance Package 1",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                       Authentication = RecipientAuth.EmailTwoFactor,
                       DynamicType = RecipientDynamicType.LinkedGrants,
                       Ordinal =1,
                       Role = RecipientRole.Signer,
                       Links = new List<ILink>()
                       {
                            new StockOptionLink()
                            {
                                GrantId = 8367515
                            }
                       }
                    }

                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new GrantAcceptancePackage()
            {
                Description = "Grant Acceptance Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Grant Acceptance Package 2",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                       Authentication = RecipientAuth.EmailTwoFactor,
                       DynamicType = RecipientDynamicType.LinkedGrants,
                       Ordinal =1,
                       Role = RecipientRole.Signer,
                       Links = new List<ILink>()
                       {
                            new RsAwardLink()
                            {
                                RsAwardId = 6781422
                            }
                       }
                    }

                }
            }, 0, 153323);

            this.DocumentManagementService.CreatePackage(new GrantAcceptancePackage()
            {
                Description = "Grant Acceptance Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Grant Acceptance Package 3",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                       Authentication = RecipientAuth.EmailTwoFactor,
                       DynamicType = RecipientDynamicType.LinkedGrants,
                       Ordinal =1,
                       Role = RecipientRole.Signer,
                       Links = new List<ILink>()
                       {
                            new StockOptionLink()
                            {
                                GrantId = 8367515
                            },
                            new RsAwardLink()
                            {
                                RsAwardId = 6781422
                            }
                       }
                    },
                    new CompanyContactRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        CompanyContactId = 1,
                        Ordinal = 2,
                        Role = RecipientRole.Signer
                    }

                }
            }, 0, 153323);
        }

        //10-15
        private void CreateSignaturePackage()
        {
            this.DocumentManagementService.CreatePackage(new SignaturePackage()
            {
                Description = "Signature Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Signature Package 1",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        DynamicType = RecipientDynamicType.LinkedEquityHolders,
                        Ordinal = 1,
                        Role = RecipientRole.Signer,
                        Links = new List<ILink>()
                        {
                            new EquityHolderLink()
                            {
                                EquityHolderId = 5470500
                            }
                        }
                    }
                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new SignaturePackage()
            {
                Description = "Signature Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Signature Package 2",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        DynamicType = RecipientDynamicType.LinkedGrants,
                        Ordinal = 1,
                        Role = RecipientRole.Signer,
                        Links = new List<ILink>()
                        {
                            new StockOptionLink()
                            {
                                GrantId = 8367515
                            }
                        }
                    }
                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new SignaturePackage()
            {
                Description = "Signature Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Signature Package 3",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        DynamicType = RecipientDynamicType.LinkedGrants,
                        Ordinal = 1,
                        Role = RecipientRole.Signer,
                        Links = new List<ILink>()
                        {
                            new RsAwardLink()
                            {
                                RsAwardId = 6781422
                            }
                        }
                    }
                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new SignaturePackage()
            {
                Description = "Signature Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Signature Package 4",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        DynamicType = RecipientDynamicType.LinkedEquityHolders,
                        Ordinal = 1,
                        Role = RecipientRole.Signer
                    }
                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new SignaturePackage()
            {
                Description = "Signature Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Signature Package 5",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        DynamicType = RecipientDynamicType.LinkedPlans,
                        Ordinal = 1,
                        Role = RecipientRole.Signer,
                        Links = new List<ILink>()
                        {
                            new PlanLink()
                            {
                                StockOptionPlanId = 73845
                            }
                        }
                    }
                }
            }, 0, 153323);
            this.DocumentManagementService.CreatePackage(new SignaturePackage()
            {
                Description = "Signature Package",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Name = "Signature Package 6",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        DynamicType = RecipientDynamicType.LinkedSecurities,
                        Ordinal = 1,
                        Role = RecipientRole.Signer,
                        Links = new List<ILink>()
                        {
                            new SecurityLink()
                            {
                                SecurityId = 66750
                            }
                        }
                    }
                }
            }, 0, 153323);
        }

        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesNoFilterNoOrder()
        {
            int initialId = 71;
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(153323, 50, 1, null, null);
            Assert.Equal(16, packages.Count);
            Assert.Equal(16, filterCount);
            Assert.Collection(packages,
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "dist group package",
                    Name = "dist group package 7",
                    Id = initialId,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedEquityHolders",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Distribution"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "dist group package",
                    Name = "dist group package 2",
                    Id = initialId + 1,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedGrants",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Distribution"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "dist group package",
                    Name = "dist group package 3",
                    Id = initialId + 2,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedGrants",
                    Status = "Released",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Distribution"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "dist group package",
                    Name = "dist group package 4",
                    Id = initialId + 3,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedPlans",
                    Status = "Released",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Distribution"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "dist group package",
                    Name = "dist group package 5",
                    Id = initialId + 4,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedSecurities",
                    Status = "Released",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Distribution"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Exercise Package",
                    Name = "Exercise Package 1",
                    Id = initialId + 5,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedPlans",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "ExerciseAcceptance"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Exercise Package",
                    Name = "Exercise Package 2",
                    Id = initialId + 6,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedPlans",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "ExerciseAcceptance"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Grant Acceptance Package",
                    Name = "Grant Acceptance Package 1",
                    Id = initialId + 7,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedGrants",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "GrantAcceptance"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Grant Acceptance Package",
                    Name = "Grant Acceptance Package 2",
                    Id = initialId + 8,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedGrants",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "GrantAcceptance"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Grant Acceptance Package",
                    Name = "Grant Acceptance Package 3",
                    Id = initialId + 9,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedGrants",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "GrantAcceptance"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Signature Package",
                    Name = "Signature Package 1",
                    Id = initialId + 10,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedEquityHolders",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Signature"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Signature Package",
                    Name = "Signature Package 2",
                    Id = initialId + 11,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedGrants",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Signature"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Signature Package",
                    Name = "Signature Package 3",
                    Id = initialId + 12,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedGrants",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Signature"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Signature Package",
                    Name = "Signature Package 4",
                    Id = initialId + 13,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedEquityHolders",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Signature"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Signature Package",
                    Name = "Signature Package 5",
                    Id = initialId + 14,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedPlans",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Signature"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId)),
                p => p.Should().BeEquivalentTo(new PackageDTO()
                {
                    Description = "Signature Package",
                    Name = "Signature Package 6",
                    Id = initialId + 15,
                    LastModDateTime = p.LastModDateTime,
                    LastModUserId = p.LastModUserId,
                    LinkedType = "LinkedSecurities",
                    Status = "PendingRelease",
                    TemplateDocumentCounts = 1,
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    PackageType = "Signature"
                }, f => f.Excluding(pa => pa.LastModDateTime).Excluding(pa => pa.LastModUserId))
            );
        }

        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesNameFilterNoOrder()
        {
            int initialId = 71;
            var filter = new Dictionary<string, List<string>>()
            {
                {"name", new  List<string>(){ "dist" } }
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(153323, 50, 1, filter, null);
            Assert.Equal(5, filterCount);
            Assert.Collection(packages,
                p => Assert.Equal(initialId, p.Id),
                p => Assert.Equal(initialId + 1, p.Id),
                p => Assert.Equal(initialId + 2, p.Id),
                p => Assert.Equal(initialId + 3, p.Id),
                p => Assert.Equal(initialId + 4, p.Id)
            );
        }

        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesPackageTypeFilterNoOrder()
        {
            int initialId = 71;
            var filter = new Dictionary<string, List<string>>()
            {
                {"packageType", new  List<string>(){ "Signature", "ExerciseAcceptance" } }
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(153323, 50, 1, filter, null);
            Assert.Equal(5, filterCount);
            Assert.Collection(packages,
                p => Assert.Equal(initialId + 5, p.Id),
                p => Assert.Equal(initialId + 6, p.Id),
                p => Assert.Equal(initialId + 10, p.Id),
                p => Assert.Equal(initialId + 11, p.Id),
                p => Assert.Equal(initialId + 12, p.Id),
                p => Assert.Equal(initialId + 13, p.Id),
                p => Assert.Equal(initialId + 14, p.Id),
                p => Assert.Equal(initialId + 15, p.Id)
            );
        }


        private Document CreateDummyDoc(ushort ordinal, bool useMergeTags)
        {
            return new Document()
            {
                ContentLength = 0,
                ContentType = "xml",
                Data = new byte[0],
                Description = "bleh",
                FileName = "FileName",
                Name = "Name",
                Ordinal = ordinal,
                UseMergeTags = useMergeTags
            };
        }
    }
}
