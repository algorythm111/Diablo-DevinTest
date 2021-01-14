using Castle.DynamicProxy.Generators.Emitters.SimpleAST;
using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.Utilities.Extensions;
using FluentAssertions;
using Newtonsoft.Json;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace EM.Tests.BusinessLogicTests.Documents
{
    [Trait("TestCategory", "IntegrationTest")]
    public class DocumentManagementServiceIntegrationTests : BaseTest
    {
        const int companyId = 153323;
        const int equityHolderId = 5470496;
        const int equityHolderId2 = 4383035;
        const int equityHolderCompanyContactId = 2;
        const int contactInfoCompanyContactId = 1;
        private readonly ITestOutputHelper _testOutputHelper;
        public DocumentManagementServiceIntegrationTests(ITestOutputHelper helper) : base(helper)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            _testOutputHelper = helper;
        }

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
                        DocumentIndex = 1,
                        UseMergeTags = true
                    }
                },
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.Portal,
                        DynamicType = RecipientDynamicType.LinkedGrants,
                        SignOrder = 1,
                        Role = RecipientRole.Signer,
                        RecipientIndex = 1
                    },
                    new EquityHolderRecipient()
                    {
                        Authentication = RecipientAuth.None,
                        EquityHolderId = 5470498,
                        SignOrder = 2,
                        Role = RecipientRole.CarbonCopy,
                        RecipientIndex = 2
                    }
                }
            };
            var result = DocumentManagementService.CreatePackage(package, 0, 153962);
        }

        [Fact(Skip = "Data Generator")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void GenerateGetData()
        {
            var packages = this.CreatePackages()
                .ToList();
            string json = JsonConvert.SerializeObject(packages);
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "getPackages.json"), json);
        }

        [Fact(Skip = "Data Generator")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void GenerateLinkedEquityHolderEnvelopeData()
        {
            ISaveResult results = this.DocumentManagementService.CreatePackage(new SignaturePackage()
            {
                CompanyId = companyId,
                Description = "Signature Envelopes 2",
                Documents = new List<Document>() { this.CreateDummyDoc(1, true) },
                Id = 0,
                IsValid = true,
                Name = "JAH Signature Package With Many Linked",
                Recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        DynamicType= RecipientDynamicType.LinkedEquityHolders,
                        SignOrder = 1,
                        RecipientIndex = 1,
                        Role = RecipientRole.Signer,
                        Links = new List<ILink>()
                        {
                            new EquityHolderLink()
                            {
                                EquityHolderId = equityHolderId
                            }
                        }
                    },
                    new EquityHolderRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        EquityHolderId = equityHolderId,
                        RecipientIndex = 2,
                    },
                    new CompanyContactRecipient()
                    {
                        Authentication = RecipientAuth.SmsTwoFactor,
                        CompanyContactId = equityHolderCompanyContactId,
                        RecipientIndex = 3,
                    },
                    new CompanyContactRecipient()
                    {
                        Authentication = RecipientAuth.SmsTwoFactor,
                        CompanyContactId = contactInfoCompanyContactId,
                        RecipientIndex = 4,
                    },
                    new EquityHolderRecipient()
                    {
                        Authentication = RecipientAuth.EmailTwoFactor,
                        EquityHolderId = equityHolderId,
                        RecipientIndex = 5,
                    },
                    new CompanyContactRecipient()
                    {
                        Authentication = RecipientAuth.SmsTwoFactor,
                        CompanyContactId = equityHolderCompanyContactId,
                        RecipientIndex = 6,
                    },
                    new CompanyContactRecipient()
                    {
                        Authentication = RecipientAuth.SmsTwoFactor,
                        CompanyContactId = contactInfoCompanyContactId,
                        RecipientIndex = 7,
                    }
                }
            }, 0, companyId);

            results.Errors.Should().BeEmpty();
        }

        [Fact(Skip = "Dev Test")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetLinkedEquityHolderEnvelopes()
        {
            var result = this.DocumentManagementService.GetLinkedEquityHoldersEnvelopes(companyId,
                98, 100, 1, new Dictionary<string, List<string>>(), null);
        }

        [Theory(Skip = "Dev Test")]
        //[Theory]
        [InlineData(2, 5)]
        [InlineData(20, 5)]
        [InlineData(1, 100)]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesRestrictPageSize(int page, int pageSize)
        {
            List<PackageDTO> packages = this.GetPackageDTOs();
            int totalPackages = packages.Count;
            (List<PackageDTO> pageData, int filterCount) = this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            pageData.Should().BeInAscendingOrder(p => p.Id);

            packages = packages
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            pageData.Should()
                .BeEquivalentTo(packages, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(totalPackages);
        }

        [Fact(Skip = "Data Generator")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesNoFilterNoOrder()
        {
            var expected = this.GetPackageDTOs()
                .OrderBy(p => p.Id)
                .ToList();
            (List<PackageDTO> pageData, int filterCount) = this.DocumentManagementService.GetPackages(companyId, expected.Count * 2, 1, null, null);

            pageData.Should().BeInAscendingOrder(p => p.Id);

            pageData.Should()
                .BeEquivalentTo(expected, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(expected.Count());
        }

        [Fact(Skip = "Data Generator")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesNameFilterNoOrder()
        {
            string filterValue = "diSt";
            var filter = new Dictionary<string, List<string>>()
            {
                {"name", new  List<string>(){ filterValue } }
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(companyId, 50, 1, filter, null);

            var expected = this.GetPackageDTOs()
                .Where(dto => dto.Name.ToUpper().Contains(filterValue.ToUpper()))
                .OrderBy(p => p.Id)
                .ToList();

            packages.Should()
                .BeEquivalentTo(expected, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(expected.Count());
        }

        [Theory(Skip = "Dev Test")]
        //[Theory]
        [InlineData("Distribution")]
        [InlineData("ExerciseAgreement")]
        [InlineData("GrantAcceptance")]
        [InlineData("CertificateRepresentation")]
        [InlineData("SeedCapitalAcceptance")]
        [InlineData("Signature")]
        [InlineData("Distribution", "ExerciseAgreement", "GrantAcceptance", "CertificateRepresentation", "SeedCapitalAcceptance", "Signature")]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesPackageTypeFilterNoOrder(params string[] filters)
        {
            var expected = this.GetPackageDTOs()
                .Where(dto => filters.Any(f => f == dto.PackageType))
                .OrderBy(p => p.Id)
                .ToList();
            var filter = new Dictionary<string, List<string>>()
            {
                {"packageType", filters.ToList() }
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(companyId, expected.Count * 2, 1, filter, null);


            packages.Should()
                .BeEquivalentTo(expected, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(expected.Count());
        }

        [Theory(Skip = "Dev Test")]
        //[Theory]
        [InlineData("Distribution")]
        [InlineData("ExerciseAgreement")]
        [InlineData("GrantAcceptance")]
        [InlineData("CertificateRepresentation")]
        [InlineData("SeedCapitalAcceptance")]
        [InlineData("Signature")]
        [InlineData("Distribution", "ExerciseAgreement", "GrantAcceptance", "CertificateRepresentation", "SeedCapitalAcceptance", "Signature")]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesPackageTypeFilterNoOrderWithPaging(params string[] filters)
        {
            int pageSize = 5;
            int pageNumber = 2;
            var expected = this.GetPackageDTOs()
                .Where(dto => filters.Any(f => f == dto.PackageType))
                .OrderBy(p => p.Id)
                .ToList();
            var filter = new Dictionary<string, List<string>>()
            {
                {"packageType", filters.ToList() }
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(companyId, pageSize, pageNumber, filter, null);

            var pageData = expected.Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            packages.Should()
                .BeEquivalentTo(pageData, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(expected.Count());
        }

        [Fact(Skip = "Data Generator")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesPackageStatusFilterNoOrder()
        {
            string released = "Released";

            var filter = new Dictionary<string, List<string>>()
            {
                {"status", new  List<string>(){ released } }
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(companyId, 50, 1, filter, null);

            var expected = this.GetPackageDTOs()
                .Where(dto => dto.Status == released)
                .OrderBy(p => p.Id)
                .ToList();

            packages.Should()
                .BeEquivalentTo(expected, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(expected.Count());
        }

        [Fact(Skip = "Data Generator")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesTotalCompletedFilterNoOrder()
        {
            int count = 2;
            var filter = new Dictionary<string, List<string>>()
            {
                {nameof(PackageDTO.TotalCompleted).FormatCamelCase(), new  List<string>(){ count.ToString() } }
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(companyId, 50, 1, filter, null);

            var expected = this.GetPackageDTOs()
                .Where(dto => dto.TotalCompleted == count)
                .OrderBy(p => p.Id)
                .ToList();

            packages.Should()
                .BeEquivalentTo(expected, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(expected.Count());
        }

        [Fact(Skip = "Data Generator")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesTotalReleasedFilterNoOrder()
        {
            int count = 2;
            var filter = new Dictionary<string, List<string>>()
            {
                {"totalReleased", new  List<string>(){ count.ToString() } }
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(companyId, 50, 1, filter, null);

            var expected = this.GetPackageDTOs()
                .Where(dto => dto.TotalReleased == count)
                .OrderBy(p => p.Id)
                .ToList();

            packages.Should()
                .BeEquivalentTo(expected, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(expected.Count());
        }

        [Fact(Skip = "Data Generator")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesTotalErrorsFilterNoOrder()
        {
            int count = 2;
            var filter = new Dictionary<string, List<string>>()
            {
                {"totalErrors", new  List<string>(){ count.ToString() } }
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(companyId, 50, 1, filter, null);

            var expected = this.GetPackageDTOs()
                .Where(dto => dto.TotalErrors == count)
                .OrderBy(p => p.Id)
                .ToList();

            packages.Should()
                .BeEquivalentTo(expected, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(expected.Count());
        }

        [Fact(Skip = "Data Generator")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesLinkTypeFilterNoOrder()
        {
            string linkedEquityHolders = "LinkedEquityHolders";
            string linkedPlans = "LinkedPlans";
            var filter = new Dictionary<string, List<string>>()
            {
                {nameof(PackageDTO.LinkedType).FormatCamelCase(), new  List<string>(){ linkedEquityHolders, linkedPlans } }
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(companyId, 50, 1, filter, null);

            var expected = this.GetPackageDTOs()
                .Where(dto => dto.LinkedType == linkedEquityHolders || dto.LinkedType == linkedPlans)
                .OrderBy(p => p.Id)
                .ToList();

            packages.Should()
                .BeEquivalentTo(expected, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(expected.Count());
        }

        [Theory(Skip = "Dev Test")]
        //[Theory]
        [InlineData(nameof(PackageDTO.LinkedType), false)]
        [InlineData(nameof(PackageDTO.LinkedType), true)]
        [InlineData(nameof(PackageDTO.Name), false)]
        [InlineData(nameof(PackageDTO.Name), true)]
        [InlineData(nameof(PackageDTO.PackageType), false)]
        [InlineData(nameof(PackageDTO.PackageType), true)]
        [InlineData(nameof(PackageDTO.Status), false)]
        [InlineData(nameof(PackageDTO.Status), true)]
        [InlineData(nameof(PackageDTO.TotalCompleted), false)]
        [InlineData(nameof(PackageDTO.TotalCompleted), true)]
        [InlineData(nameof(PackageDTO.TotalErrors), false)]
        [InlineData(nameof(PackageDTO.TotalErrors), true)]
        [InlineData(nameof(PackageDTO.TotalReleased), false)]
        [InlineData(nameof(PackageDTO.TotalReleased), true)]
        [Trait("TestCategory", "DevTest")]
        public void GetPackagesSorting(string column, bool descending)
        {
            var sortDto = new SortDTO()
            {
                SortColumn = column.FormatCamelCase(),
                SortDescending = descending
            };
            (List<PackageDTO> packages, int filterCount) = this.DocumentManagementService.GetPackages(companyId, 200, 1, null, sortDto);

            IEnumerable<PackageDTO> expected = this.GetPackageDTOs();
            if (sortDto.SortColumn == nameof(PackageDTO.LinkedType).FormatCamelCase())
            {
                // Due to null sorting being handled differently, relying on manual tests for this case.
                //IEnumerable<DocumentRecipientDynamicType?> types = packages.Select(p => p.LinkedType == null ? null as DocumentRecipientDynamicType? :
                //    Enum.Parse(typeof(DocumentRecipientDynamicType), p.LinkedType) as DocumentRecipientDynamicType?)
                //    .ToList();
                //if (descending) types.Should().BeInDescendingOrder(t => t);
                //else types.Should().BeInAscendingOrder(t => t);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.Name).FormatCamelCase())
            {
                if (descending) packages.Should().BeInDescendingOrder(p => p.Name); else packages.Should().BeInAscendingOrder(p => p.Name);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.PackageType).FormatCamelCase())
            {
                IEnumerable<PackageType?> types = packages.Select(p => p.PackageType == null ? null as PackageType? :
                    Enum.Parse(typeof(PackageType), p.PackageType) as PackageType?)
                    .ToList();
                if (descending) types.Should().BeInDescendingOrder(t => t);
                else types.Should().BeInAscendingOrder(t => t);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.Status).FormatCamelCase())
            {
                IEnumerable<PackageStatus?> statuses = packages.Select(p => p.Status == null ? null as PackageStatus? :
                    Enum.Parse(typeof(PackageStatus), p.Status) as PackageStatus?)
                    .ToList();
                if (descending) statuses.Should().BeInDescendingOrder(s => s);
                else statuses.Should().BeInAscendingOrder(s => s);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.TotalCompleted).FormatCamelCase())
            {
                if (descending) packages.Should().BeInDescendingOrder(p => p.TotalCompleted); else packages.Should().BeInAscendingOrder(p => p.TotalCompleted);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.TotalErrors).FormatCamelCase())
            {
                if (descending) packages.Should().BeInDescendingOrder(p => p.TotalErrors); else packages.Should().BeInAscendingOrder(p => p.TotalErrors);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.TotalReleased).FormatCamelCase())
            {
                if (descending) packages.Should().BeInDescendingOrder(p => p.TotalReleased); else packages.Should().BeInAscendingOrder(p => p.TotalReleased);
            }

            packages.Should()
                .BeEquivalentTo(expected, config => config.Excluding(pack => pack.LastModUserId).Excluding(pack => pack.LastModDateTime));
            filterCount.Should().Be(expected.Count());
        }

        [Fact(Skip = "Dev Test")]
        //[Fact]
        [Trait("TestCategory", "IntegrationTest")]
        internal void GetReplacementTagsReturnsVendorTags()
        {
            //Arrange
            var recipients = new List<IRecipient>()
                {
                    new DynamicRecipient()
                    {
                        Authentication = RecipientAuth.Portal,
                        DynamicType = RecipientDynamicType.LinkedGrants,
                        SignOrder = 1,
                        Role = RecipientRole.Signer,
                        RecipientIndex = 1
                    },
                    new EquityHolderRecipient()
                    {
                        Authentication = RecipientAuth.None,
                        EquityHolderId = 5470498,
                        SignOrder = 2,
                        Role = RecipientRole.CarbonCopy,
                        RecipientIndex = 2
                    },
                    new EquityHolderRecipient()
                    {
                        Authentication = RecipientAuth.None,
                        EquityHolderId = 5470499,
                        SignOrder = 2,
                        Role = RecipientRole.CarbonCopy,
                        RecipientIndex = 3
                    }
                };

            //Act
            Dictionary<string, string> vendorTags = this.DocumentManagementService.GetVendorReplacementTags(recipients);

            //Assert
            vendorTags.Should().HaveCount(14);
            vendorTags.Should().ContainKey("SIGNATURE_1");
            vendorTags.Should().ContainKey("SIGNATURE");
        }

        [Fact(Skip = "Dev Test")]
        public async Task ExerciseReleaseEnvelope()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            int companyId = 153323;
            int userId = 4240838;
            int roleId = 2;
            int exerciseId = 5642763;

            ISaveResult result = await this.DocumentManagementService.ReleaseEnvelopeForExercise(companyId, userId, roleId, exerciseId);
        }

        [Fact(Skip = "Dev Test")]
        public void DocumentLibraryList()
        {
            int companyId = 152120;
            int page = 1;
            int pageSize = 100;
            Stopwatch stopwatch = new Stopwatch();

            Action<Dictionary<string, List<string>>, SortDTO> act1 = (filters, sort) => this.DocumentManagementService.GetDocumentLibraryList(companyId, filters, sort, page, pageSize);

            stopwatch.Start();
            act1(null, null);
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>()
            {
                { nameof(EnvelopeDocumentLibraryDTO.DocumentCode).FormatCamelCase(), new List<string>(){ "4" } }
            }, new SortDTO());
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>()
            {
                { nameof(EnvelopeDocumentLibraryDTO.Category).FormatCamelCase(), new List<string>(){ "4" } }
            }, new SortDTO());
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>()
            {
                { nameof(EnvelopeDocumentLibraryDTO.DocumentFriendlyName).FormatCamelCase(), new List<string>(){ "4" } }
            }, new SortDTO());
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>()
            {
                { nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), new List<string>(){ "4" } }
            }, new SortDTO());
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>()
            {
                { nameof(EnvelopeDocumentLibraryDTO.PackageName).FormatCamelCase(), new List<string>(){ "4" } }
            }, new SortDTO());
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>()
            {
                { nameof(EnvelopeDocumentLibraryDTO.PackageType).FormatCamelCase(), new List<string>(){ PackageType.Signature.ToString()} }
            }, new SortDTO());
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>()
            {
                { nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode).FormatCamelCase(), new List<string>(){ "4" } }
            }, new SortDTO());
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>()
            {
                { nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatus).FormatCamelCase(), new List<string>(){ EnvelopeStatus.Completed.ToString() } }
            }, new SortDTO());
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>()
            {
                { nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatusDate).FormatCamelCase(), new List<string>(){ DateTime.Now.ToString()} }
            }, new SortDTO());
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());




            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>(), new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.DocumentCode).FormatCamelCase(), SortDescending = false });
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>(), new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.Category).FormatCamelCase(), SortDescending = false });
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>(), new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.DocumentFriendlyName).FormatCamelCase(), SortDescending = false });
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>(), new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), SortDescending = false });
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>(), new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.PackageName).FormatCamelCase(), SortDescending = false });
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>(), new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.PackageType).FormatCamelCase(), SortDescending = false });
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>(), new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false });
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>(), new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatus).FormatCamelCase(), SortDescending = false });
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());

            stopwatch.Restart();
            act1(new Dictionary<string, List<string>>(), new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatusDate).FormatCamelCase(), SortDescending = false });
            _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());
        }

        [Fact(Skip = "Dev Test")]
        //[Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ProcessEnvelopeEventsTest()
        {
            this.DocumentManagementService.ProcessEnvelopeEvents();
        }

        [Fact(Skip = "Dev Test")]
        //[Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ProcessEnvelopeRecipientStatusTest()
        {
            this.DocumentManagementService.ProcessEnvelopeRecipientStatus(153323, 1000043, RecipientStatus.Viewed, 4102891, 2);
        }

        [Fact(Skip = "Dev Test")]
        //[Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageLinkedTransactions()
        {
            var transactions = this.DocumentManagementService.GetPackageLinkedTransactions(1158132, 1000275);
        }

        [Fact(Skip = "Dev Test")]
        //[Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackagePerfTest1()
        {
            Stopwatch stopwatch = new Stopwatch();
            this.DocumentManagementService.GetPackages(1158132, 100, 1, new Dictionary<string, List<string>>(), new SortDTO());

            List<Action> actions = new List<Action>()
            {
                //() => this.DocumentManagementService.GetDocumentLibraryList(1158132, new Dictionary<string, List<string>>(), new SortDTO(), 1, 100),
                //() => this.DocumentManagementService.GetDocumentLibraryListPerf1(1158132, new Dictionary<string, List<string>>(), new SortDTO(), 1, 100),
                () => this.DocumentManagementService.GetDocumentLibraryList(1158132, new Dictionary<string, List<string>>(), new SortDTO(), 1, 100),
            };

            stopwatch.Start();

            actions.ForEach(a =>
            {
                _testOutputHelper.WriteLine($"Action {actions.IndexOf(a) + 1} Compile");
                stopwatch.Restart();
                a();
                _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());
            });

            actions.ForEach(a =>
            {
                _testOutputHelper.WriteLine($"Action {actions.IndexOf(a) + 1} Execution");
                stopwatch.Restart();
                a();
                _testOutputHelper.WriteLine(stopwatch.ElapsedMilliseconds.ToString());
            });

        }

        [Fact(Skip = "Dev Test")]
        //[Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackagePerfVerify()
        {
            var filter = new Dictionary<string, List<string>>()
            {
            };

            //var res = this.DocumentManagementService.GetDocumentLibraryList(1158132, filter, new SortDTO(), 1, 100);
            var perf = this.DocumentManagementService.GetDocumentLibraryList(1158132, filter, new SortDTO(), 1, 100);

            //res.Should().BeEquivalentTo(perf, c => c.IncludingNestedObjects().WithStrictOrdering());
        }

        [Fact(Skip = "Dev Test")]
        //[Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackagePerfVerify2()
        {
            Action<Dictionary<string, List<string>>, Func<List<EnvelopeDocumentLibraryDTO>, IEnumerable<EnvelopeDocumentLibraryDTO>>> actFilter = (filterData, assertData) =>
            {
                var all = this.DocumentManagementService.GetDocumentLibraryList(1158132, new Dictionary<string, List<string>>(), null, 1, 100).data;
                var filtered = this.DocumentManagementService.GetDocumentLibraryList(1158132, filterData, null, 1, 100).data;
                filtered.Should().BeEquivalentTo(assertData(all), c => c.IncludingNestedObjects().WithStrictOrdering());
            };

            Action<SortDTO, Func<List<EnvelopeDocumentLibraryDTO>, IEnumerable<EnvelopeDocumentLibraryDTO>>> actSort = (sortData, assertData) =>
            {
                var all = this.DocumentManagementService.GetDocumentLibraryList(1158132, new Dictionary<string, List<string>>(), null, 1, 100).data;
                var filtered = this.DocumentManagementService.GetDocumentLibraryList(1158132, new Dictionary<string, List<string>>(), sortData, 1, 100).data;
                filtered.Should().BeEquivalentTo(assertData(all), c => c.IncludingNestedObjects().WithStrictOrdering());
            };

            actFilter(new Dictionary<string, List<string>>()
            {
                {nameof(EnvelopeDocumentLibraryDTO.Category).FormatCamelCase(), new List<string>(){ "a" } }
            }, d => d.Where(x => x.Category.ToUpper().Contains("a")));

            actFilter(new Dictionary<string, List<string>>()
            {
                {nameof(EnvelopeDocumentLibraryDTO.DocumentCode).FormatCamelCase(), new List<string>(){ "a" } }
            }, d => d.Where(x => x.DocumentCode.ToUpper().Contains("a")));

            actFilter(new Dictionary<string, List<string>>()
            {
                {nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode).FormatCamelCase(), new List<string>(){ "a" } }
            }, d => d.Where(x => x.EnvelopeCode.ToUpper().Contains("a")));

            actFilter(new Dictionary<string, List<string>>()
            {
                {nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatus).FormatCamelCase(), new List<string>(){ EnvelopeStatus.Uploaded.ToString() } }
            }, d => d.Where(x => x.EnvelopeStatus == EnvelopeStatus.Uploaded));

            actFilter(new Dictionary<string, List<string>>()
            {
                {nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatusDate).FormatCamelCase(), new List<string>(){ JsonConvert.SerializeObject(DateTimeOffset.Now.AddDays(-1)) } }
            }, d => d.Where(x => x.EnvelopeStatusDate != null && x.EnvelopeStatusDate >= DateTimeOffset.Now.AddDays(-1)));

            actFilter(new Dictionary<string, List<string>>()
            {
                {nameof(EnvelopeDocumentLibraryDTO.DocumentFriendlyName).FormatCamelCase(), new List<string>(){ "a" } }
            }, d => d.Where(x => x.DocumentFriendlyName.ToUpper().Contains("a")));

            actFilter(new Dictionary<string, List<string>>()
            {
                {nameof(EnvelopeDocumentLibraryDTO.PackageName).FormatCamelCase(), new List<string>(){ "a" } }
            }, d => d.Where(x => x.PackageName.ToUpper().Contains("a")));

            actFilter(new Dictionary<string, List<string>>()
            {
                {nameof(EnvelopeDocumentLibraryDTO.PackageType).FormatCamelCase(), new List<string>(){ PackageType.StandAlone.ToString() } }
            }, d => d.Where(x => x.PackageType == PackageType.StandAlone));

            actSort(new SortDTO() { SortDescending = false, SortColumn = nameof(EnvelopeDocumentLibraryDTO.Category).FormatCamelCase() }, d => d.OrderBy(x => x.Category));
            actSort(new SortDTO() { SortDescending = false, SortColumn = nameof(EnvelopeDocumentLibraryDTO.DocumentCode).FormatCamelCase() }, d => d.OrderBy(x => x.DocumentCode));
            actSort(new SortDTO() { SortDescending = false, SortColumn = nameof(EnvelopeDocumentLibraryDTO.EnvelopeCode).FormatCamelCase() }, d => d.OrderBy(x => x.EnvelopeCode));
            actSort(new SortDTO() { SortDescending = false, SortColumn = nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatus).FormatCamelCase() }, d => d.OrderBy(x => x.EnvelopeStatus));
            actSort(new SortDTO() { SortDescending = false, SortColumn = nameof(EnvelopeDocumentLibraryDTO.EnvelopeStatusDate).FormatCamelCase() }, d => d.OrderBy(x => x.EnvelopeStatusDate));
            actSort(new SortDTO() { SortDescending = false, SortColumn = nameof(EnvelopeDocumentLibraryDTO.DocumentFriendlyName).FormatCamelCase() }, d => d.OrderBy(x => x.DocumentFriendlyName));
            actSort(new SortDTO() { SortDescending = false, SortColumn = nameof(EnvelopeDocumentLibraryDTO.PackageName).FormatCamelCase() }, d => d.OrderBy(x => x.PackageName));
            actSort(new SortDTO() { SortDescending = false, SortColumn = nameof(EnvelopeDocumentLibraryDTO.PackageType).FormatCamelCase() }, d => d.OrderBy(x => x.PackageType));

        }

        private List<PackageDTO> GetPackageDTOs()
        {
            return JsonConvert.DeserializeObject<List<PackageDTO>>(File.ReadAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "getPackages.json")));
        }

        private List<PackageDTO> CreatePackages()
        {
            return this.CreateDistributionPackages()
                .Concat(this.CreateExerciseAgreementPackages())
                .Concat(this.CreateGrantAcceptancePackages())
                .Concat(this.CreateSignaturePackages())
                .ToList();
        }

        private IEnumerable<PackageDTO> CreateDistributionPackages()
        {
            DateTime now = DateTime.Now;
            DateTime effectiveDate = now.AddDays(-2);

            foreach (List<IRecipient> recipients in this.GetParticipantCombinations())
            {
                DistributionPackage package = this.CreateDistributionPackage(1, new DateTimeOffset(new DateTime(effectiveDate.Year, effectiveDate.Month, effectiveDate.Day)), recipients);
                ISaveResult created = this.DocumentManagementService.CreatePackage(package, 0, companyId);
                created.Errors.Should().BeEmpty();

                yield return new PackageDTO()
                {
                    Description = package.Description,
                    Id = created.CreatedIds[0],
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType.ToString(),
                    Name = package.Name,
                    PackageType = "Distribution",
                    Status = package.EffectiveDate > now ? "PendingRelease" : "Released",
                    TotalCompleted = 0,
                    TotalReleased = 0,
                    TotalErrors = 0
                };

                package.Name += " envelope";
                created = this.DocumentManagementService.CreatePackage(package, 0, companyId);
                created.Errors.Should().BeEmpty();

                yield return new PackageDTO()
                {
                    Description = package.Description,
                    Id = created.CreatedIds[0],
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType.ToString(),
                    Name = package.Name,
                    PackageType = "Distribution",
                    Status = package.EffectiveDate > now ? "PendingRelease" : "Released",
                    TotalCompleted = 2,
                    TotalReleased = 6,
                    TotalErrors = 1
                };

                effectiveDate = effectiveDate.AddDays(1);
            }
        }

        private IEnumerable<PackageDTO> CreateExerciseAgreementPackages()
        {
            foreach (List<IRecipient> recipients in this.GetParticipantCombinations()
                .Where(r => r.OfType<DynamicRecipient>().Any(d => d.DynamicType == RecipientDynamicType.LinkedPlans)))
            {
                ExerciseAgreementPackage package = this.CreateExerciseAgreementPackage(2, recipients);
                ISaveResult created = this.DocumentManagementService.CreatePackage(package, 0, companyId);
                created.Errors.Should().BeEmpty();

                yield return new PackageDTO()
                {
                    Description = package.Description,
                    Id = created.CreatedIds[0],
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType.ToString(),
                    Name = package.Name,
                    PackageType = "ExerciseAgreement",
                    Status = "PendingRelease",
                    TotalCompleted = 0,
                    TotalReleased = 0
                };

                package.Name += " envelope";
                created = this.DocumentManagementService.CreatePackage(package, 0, companyId);
                created.Errors.Should().BeEmpty();

                yield return new PackageDTO()
                {
                    Description = package.Description,
                    Id = created.CreatedIds[0],
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType.ToString(),
                    Name = package.Name,
                    PackageType = "ExerciseAgreement",
                    Status = "Released",
                    TotalCompleted = 1,
                    TotalReleased = 8,
                    TotalErrors = 3
                };
            }
        }

        private IEnumerable<PackageDTO> CreateGrantAcceptancePackages()
        {
            foreach (List<IRecipient> recipients in this.GetParticipantCombinations()
                .Where(r => r.OfType<DynamicRecipient>().Any(d => d.DynamicType == RecipientDynamicType.LinkedGrants)))
            {
                GrantAcceptancePackage package = this.CreateGrantAcceptancePackage(3, recipients);
                ISaveResult created = this.DocumentManagementService.CreatePackage(package, 0, companyId);
                created.Errors.Should().BeEmpty();

                yield return new PackageDTO()
                {
                    Description = package.Description,
                    Id = created.CreatedIds[0],
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType.ToString(),
                    Name = package.Name,
                    PackageType = "GrantAcceptance",
                    Status = "PendingRelease",
                    TotalCompleted = 0,
                    TotalReleased = 0
                };

                package.Name += " envelope";
                created = this.DocumentManagementService.CreatePackage(package, 0, companyId);
                created.Errors.Should().BeEmpty();

                yield return new PackageDTO()
                {
                    Description = package.Description,
                    Id = created.CreatedIds[0],
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType.ToString(),
                    Name = package.Name,
                    PackageType = "GrantAcceptance",
                    Status = "Released",
                    TotalCompleted = 1,
                    TotalReleased = 22,
                    TotalErrors = 4
                };
            }
        }

        private IEnumerable<PackageDTO> CreateSignaturePackages()
        {
            foreach (List<IRecipient> recipients in this.GetParticipantCombinations())
            {
                SignaturePackage package = this.CreateSignaturePackage(12, recipients);
                ISaveResult created = this.DocumentManagementService.CreatePackage(package, 0, companyId);
                created.Errors.Should().BeEmpty();

                yield return new PackageDTO()
                {
                    Description = package.Description,
                    Id = created.CreatedIds[0],
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType.ToString(),
                    Name = package.Name,
                    PackageType = "Signature",
                    Status = "PendingRelease",
                    TotalCompleted = 0,
                    TotalReleased = 0
                };

                package.Name += " envelope";
                created = this.DocumentManagementService.CreatePackage(package, 0, companyId);
                created.Errors.Should().BeEmpty();

                yield return new PackageDTO()
                {
                    Description = package.Description,
                    Id = created.CreatedIds[0],
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType.ToString(),
                    Name = package.Name,
                    PackageType = "Signature",
                    Status = "Released",
                    TotalCompleted = 1,
                    TotalReleased = 8,
                    TotalErrors = 3
                };
            }
        }

        private SignaturePackage CreateSignaturePackage(int docNumber, List<IRecipient> recipients)
        {
            return new SignaturePackage()
            {
                Description = "Signature Package",
                Documents = Enumerable.Range(1, docNumber).Select(i => this.CreateDummyDoc((ushort)i, true)).ToList(),
                Name = $"Signature Package {Guid.NewGuid()}",
                Recipients = recipients
            };
        }

        private DistributionPackage CreateDistributionPackage(int docNumber, DateTimeOffset effectiveDate, List<IRecipient> recipients)
        {
            return new DistributionPackage()
            {
                Description = "Distribution Package",
                Name = $"Distribution Package {Guid.NewGuid()}",
                Documents = Enumerable.Range(1, docNumber).Select(i => this.CreateDummyDoc((ushort)i, true)).ToList(),
                Recipients = recipients,
                EffectiveDate = effectiveDate,
                PublicToParticipantPortal = true
            };
        }

        private ExerciseAgreementPackage CreateExerciseAgreementPackage(int docNumber, List<IRecipient> recipients)
        {
            return new ExerciseAgreementPackage()
            {
                Description = "Exercise Agreement Package",
                Name = $"Exercise Agreement Package {Guid.NewGuid()}",
                Documents = Enumerable.Range(1, docNumber).Select(i => this.CreateDummyDoc((ushort)i, true)).ToList(),
                Recipients = recipients
            };
        }

        private GrantAcceptancePackage CreateGrantAcceptancePackage(int docNumber, List<IRecipient> recipients)
        {
            return new GrantAcceptancePackage()
            {
                Description = "Grant Acceptance Package",
                Name = $"Grant Acceptance Package {Guid.NewGuid()}",
                Documents = Enumerable.Range(1, docNumber).Select(i => this.CreateDummyDoc((ushort)i, true)).ToList(),
                Recipients = recipients
            };
        }

        private List<List<IRecipient>> GetParticipantCombinations()
        {
            return GetDataEnumerable().ToList();
            IEnumerable<List<IRecipient>> GetDataEnumerable()
            {
                // No Recipient
                yield return new List<IRecipient>();

                // Recipient of each type
                yield return new List<IRecipient>() { this.CreateCompanyContactDynamicRecipient(1, 1) };
                yield return new List<IRecipient>() { this.CreateDistributionGroupDynamicRecipient(1, 1) };
                yield return new List<IRecipient>() { this.CreateEquityHolderDynamicRecipient(1, 1) };
                yield return new List<IRecipient>() { this.CreateStockOptionGrantDynamicRecipient(1, 1) };
                yield return new List<IRecipient>() { this.CreateRsGrantDynamicRecipient(1, 1) };
                yield return new List<IRecipient>() { this.CreateRsAndStockOptionDynamicRecipient(1, 1) };
                yield return new List<IRecipient>() { this.CreatePlanDynamicRecipient(1, 1) };
                yield return new List<IRecipient>() { this.CreateSecurityDynamicRecipient(1, 1) };
                yield return new List<IRecipient>() { this.CreateCompanyContactRecipient(1, 1) };
                yield return new List<IRecipient>() { this.CreateEquityHolderRecipient(1, 1) };

                // Mix recipients, dynamics first (at most one dynamic for logical reason: Results in cross product of dynamic*dynamic number of documents being signed)
                yield return new List<IRecipient>() { this.CreateEquityHolderDynamicRecipient(1, 1), this.CreateCompanyContactRecipient(2, 2), this.CreateEquityHolderRecipient(3, 3) };
                yield return new List<IRecipient>() { this.CreateStockOptionGrantDynamicRecipient(1, 1), this.CreateCompanyContactRecipient(2, 2), this.CreateEquityHolderRecipient(3, 3) };
                yield return new List<IRecipient>() { this.CreateRsGrantDynamicRecipient(1, 1), this.CreateCompanyContactRecipient(2, 2), this.CreateEquityHolderRecipient(3, 3) };
                yield return new List<IRecipient>() { this.CreateRsAndStockOptionDynamicRecipient(1, 1), this.CreateCompanyContactRecipient(2, 2), this.CreateEquityHolderRecipient(3, 3) };
                yield return new List<IRecipient>() { this.CreatePlanDynamicRecipient(1, 1), this.CreateCompanyContactRecipient(2, 2), this.CreateEquityHolderRecipient(3, 3) };
                yield return new List<IRecipient>() { this.CreateSecurityDynamicRecipient(1, 1), this.CreateCompanyContactRecipient(2, 2), this.CreateEquityHolderRecipient(3, 3) };

                // Mix recipients, dynamics not first (at most one dynamic for logical reason: Results in cross product of dynamic*dynamic number of documents being signed)
                yield return new List<IRecipient>() { this.CreateCompanyContactRecipient(1, 1), this.CreateEquityHolderDynamicRecipient(2, 2), this.CreateEquityHolderRecipient(3, 3) };
                yield return new List<IRecipient>() { this.CreateCompanyContactRecipient(1, 1), this.CreateEquityHolderRecipient(2, 2), this.CreateStockOptionGrantDynamicRecipient(3, 3) };
                yield return new List<IRecipient>() { this.CreateCompanyContactRecipient(1, 1), this.CreateEquityHolderRecipient(2, 2), this.CreateRsGrantDynamicRecipient(4, 3) };
                yield return new List<IRecipient>() { this.CreateCompanyContactRecipient(1, 1), this.CreateRsAndStockOptionDynamicRecipient(2, 2), this.CreateEquityHolderRecipient(3, 3) };
                yield return new List<IRecipient>() { this.CreateCompanyContactRecipient(1, 1), this.CreateEquityHolderRecipient(2, 2), this.CreatePlanDynamicRecipient(3, 3) };
                yield return new List<IRecipient>() { this.CreateCompanyContactRecipient(1, 1), this.CreateEquityHolderRecipient(2, 2), this.CreateSecurityDynamicRecipient(4, 3) };
            }
        }

        private DynamicRecipient CreateCompanyContactDynamicRecipient(ushort signOrder, ushort recipientIndex)
        {
            return new DynamicRecipient()
            {
                Authentication = RecipientAuth.EmailTwoFactor,
                DynamicType = RecipientDynamicType.LinkedCompanyContacts,
                SignOrder = signOrder,
                Role = RecipientRole.Signer,
                Links = new List<ILink>()
                {
                    new CompanyContactLink()
                    {
                        CompanyContactId = contactInfoCompanyContactId
                    }
                },
                RecipientIndex = recipientIndex
            };
        }
        private DynamicRecipient CreateDistributionGroupDynamicRecipient(ushort signOrder, ushort recipientIndex)
        {
            return new DynamicRecipient()
            {
                Authentication = RecipientAuth.EmailTwoFactor,
                DynamicType = RecipientDynamicType.LinkedDistributionGroups,
                SignOrder = signOrder,
                Role = RecipientRole.Signer,
                Links = new List<ILink>()
                {
                    new DistributionGroupLink()
                    {
                        DistributionGroupId = 4527259
                    }
                },
                RecipientIndex = recipientIndex
            };
        }
        private DynamicRecipient CreateEquityHolderDynamicRecipient(ushort signOrder, ushort recipientIndex)
        {
            return new DynamicRecipient()
            {
                Authentication = RecipientAuth.EmailTwoFactor,
                DynamicType = RecipientDynamicType.LinkedEquityHolders,
                SignOrder = signOrder,
                Role = RecipientRole.Signer,
                Links = new List<ILink>()
                {
                    new EquityHolderLink()
                    {
                        EquityHolderId = equityHolderId
                    }
                },
                RecipientIndex = recipientIndex
            };
        }
        private DynamicRecipient CreateStockOptionGrantDynamicRecipient(ushort signOrder, ushort recipientIndex)
        {
            return new DynamicRecipient()
            {
                Authentication = RecipientAuth.EmailTwoFactor,
                DynamicType = RecipientDynamicType.LinkedGrants,
                SignOrder = signOrder,
                Role = RecipientRole.Signer,
                Links = new List<ILink>()
                {
                    new StockOptionLink()
                    {
                        GrantId = 8367515
                    }
                },
                RecipientIndex = recipientIndex
            };
        }
        private DynamicRecipient CreateRsGrantDynamicRecipient(ushort signOrder, ushort recipientIndex)
        {
            return new DynamicRecipient()
            {
                Authentication = RecipientAuth.EmailTwoFactor,
                DynamicType = RecipientDynamicType.LinkedGrants,
                SignOrder = signOrder,
                Role = RecipientRole.Signer,
                Links = new List<ILink>()
                {
                    new RsAwardLink()
                    {
                        RsAwardId = 6781422
                    }
                },
                RecipientIndex = recipientIndex
            };
        }
        private DynamicRecipient CreateRsAndStockOptionDynamicRecipient(ushort signOrder, ushort recipientIndex)
        {
            return new DynamicRecipient()
            {
                Authentication = RecipientAuth.EmailTwoFactor,
                DynamicType = RecipientDynamicType.LinkedGrants,
                SignOrder = signOrder,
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
                },
                RecipientIndex = recipientIndex
            };
        }
        private DynamicRecipient CreatePlanDynamicRecipient(ushort signOrder, ushort recipientIndex)
        {
            return new DynamicRecipient()
            {
                Authentication = RecipientAuth.EmailTwoFactor,
                DynamicType = RecipientDynamicType.LinkedPlans,
                SignOrder = signOrder,
                Role = RecipientRole.Signer,
                Links = new List<ILink>()
                {
                    new PlanLink()
                    {
                        StockOptionPlanId = 73845
                    }
                },
                RecipientIndex = recipientIndex
            };
        }
        private DynamicRecipient CreateSecurityDynamicRecipient(ushort signOrder, ushort recipientIndex)
        {
            return new DynamicRecipient()
            {
                Authentication = RecipientAuth.EmailTwoFactor,
                DynamicType = RecipientDynamicType.LinkedSecurities,
                SignOrder = signOrder,
                Role = RecipientRole.Signer,
                Links = new List<ILink>()
                {
                    new SecurityLink()
                    {
                        SecurityId = 66750
                    }
                },
                RecipientIndex = recipientIndex
            };
        }
        private CompanyContactRecipient CreateCompanyContactRecipient(ushort signOrder, ushort recipientIndex)
        {
            return new CompanyContactRecipient()
            {
                Authentication = RecipientAuth.EmailTwoFactor,
                CompanyContactId = 1,
                SignOrder = signOrder,
                Role = RecipientRole.Signer,
                RecipientIndex = recipientIndex
            };
        }
        private EquityHolderRecipient CreateEquityHolderRecipient(ushort signOrder, ushort recipientIndex)
        {
            return new EquityHolderRecipient()
            {
                Authentication = RecipientAuth.EmailTwoFactor,
                EquityHolderId = equityHolderId,
                SignOrder = 1,
                Role = RecipientRole.Signer,
                RecipientIndex = recipientIndex,
            };
        }

        private Document CreateDummyDoc(ushort index, bool useMergeTags)
        {
            return new Document()
            {
                ContentLength = 0,
                ContentType = "xml",
                Data = new byte[0],
                Description = "bleh",
                FileName = "FileName",
                Name = "Name",
                DocumentIndex = index,
                UseMergeTags = useMergeTags
            };
        }
    }
}
