using Castle.DynamicProxy.Generators.Emitters.SimpleAST;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Plans.Enums;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.Documents;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Extensions;
using EM.Entities.Functions;
using EM.Entities.Users;
using EM.Utilities;
using EM.Utilities.Extensions;
using FluentAssertions;
using LinqKit;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.SqlServer;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Numerics;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;
using System.Web.Razor;
using Xunit;
using Xunit.Abstractions;
using static EM.Entities.Repositories.DocumentManagementRepository;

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

        public DocumentManagementServiceIntegrationTests(ITestOutputHelper helper)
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
        //[Fact]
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
        public void GextPackagePerfTest1()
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

        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopes_EquityHolderLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<Dictionary<string, List<string>>, SortDTO, (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount)>>()
                {
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedEquityHoldersEnvelopesOld(companyId, 1000066, pageSize, page, filters, sortDto),
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedEquityHoldersEnvelopes(companyId,1000066, pageSize, page, filters, sortDto),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.Validate(linkedAwards,
                new List<(Dictionary<string, List<string>>, Func<List<LinkedEquityHolderEnvelopeDTO>, IEnumerable<LinkedEquityHolderEnvelopeDTO>>)>()
                {
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "E" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("E") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("2") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "la" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("LA"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "rs" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("RS"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "ID" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("ID"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "B" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "b" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "BR1" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("BR1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString(), EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString() || e.RelationshipToCompany  == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString(), EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString() || e.EquityHolderStatus  == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.HireDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.HireDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.HireDate && e.HireDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.TerminationDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.TerminationDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.TerminationDate && e.TerminationDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Invalid.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Invalid)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Voided.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Pending.ToString(), EnvelopeStatus.Voided.ToString() , EnvelopeStatus.Invalid.ToString()} }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided || e.Status == EnvelopeStatus.Invalid || e.Status == EnvelopeStatus.Pending)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.StatusDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.StatusDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.StatusDate && e.StatusDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1" } }}, x => x.Where(e => e.Subsidiary == "Sub1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub2" } }}, x => x.Where(e => e.Subsidiary == "Sub2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1", "Sub3" } }}, x => x.Where(e => e.Subsidiary == "Sub1" || e.Subsidiary == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1" } }}, x => x.Where(e => e.JobTitle == "Job1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job2" } }}, x => x.Where(e => e.JobTitle == "Job2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1", "Job3" } }}, x => x.Where(e => e.JobTitle == "Sub1" || e.JobTitle == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1" } }}, x => x.Where(e => e.Department == "Dep1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep2" } }}, x => x.Where(e => e.Department == "Dep2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1", "Dep3" } }}, x => x.Where(e => e.Department == "Dep1" || e.Department == "Dep3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1" } }}, x => x.Where(e => e.ExperienceGroup == "EG1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG2" } }}, x => x.Where(e => e.ExperienceGroup == "EG2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1", "EG3" } }}, x => x.Where(e => e.ExperienceGroup == "EG1" || e.ExperienceGroup == "EG3")),
                },
                new List<(SortDTO, Func<List<LinkedEquityHolderEnvelopeDTO>, IEnumerable<LinkedEquityHolderEnvelopeDTO>>)>()
                {
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false }, x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.ExperienceGroup)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.ExperienceGroup)),
                });
        }

        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopes_GrantLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<Dictionary<string, List<string>>, SortDTO, (List<LinkedGrantEnvelopeDTO> pageData, int totalCount)>>()
                {
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedAwardEnvelopesOld(companyId, 1000065, pageSize, page, filters, sortDto),
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedAwardEnvelopes(companyId,1000065, pageSize, page, filters, sortDto),
                    //(filters, sortDto) => this.Perf1(companyId, 1000065),
                    //(filters, sortDto) => this.Perf2(companyId, 1000065),
                    //(filters, sortDto) => this.Perf3(companyId, 1000065),
                    //(filters, sortDto) => this.Perf4(companyId, 1000065),
                    //(filters, sortDto) => this.Perf5(companyId, 1000065),
                    //(filters, sortDto) => this.Perf6(companyId, 1000065),
                    //(filters, sortDto) => this.Perf7(companyId, 1000065),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);
            //var validations = this.DocumentManagementService.GetLinkedAwardEnvelopeValidations(companyId, 1000065, 9708657, RecipientLinkType.StockOption);

            this.Validate(linkedAwards,
                new List<(Dictionary<string, List<string>>, Func<List<LinkedGrantEnvelopeDTO>, IEnumerable<LinkedGrantEnvelopeDTO>>)>()
                {
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "E" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("E") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("2") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "la" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("LA"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "rs" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("RS"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "ID" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("ID"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "B" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "b" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "BR1" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("BR1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantNumber).FormatCamelCase(), new List<string>() { "1" } }}, x => x.Where(e => e.GrantNumber.ToUpper().Contains("1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantNumber).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.GrantNumber.ToUpper().Contains("2"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantType).FormatCamelCase(), new List<string>() { AwardType.ISO.ToString() } }}, x => x.Where(e => e.GrantType == AwardType.ISO.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantType).FormatCamelCase(), new List<string>() { AwardType.RSA.ToString() } }}, x => x.Where(e => e.GrantType == AwardType.RSA.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantType).FormatCamelCase(), new List<string>() { AwardType.RSA.ToString(), AwardType.ISO.ToString() } }}, x => x.Where(e => e.GrantType == AwardType.RSA.ToString() || e.GrantType == AwardType.ISO.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantDate).FormatCamelCase(), new List<string>() { DateTime.Now.Date.AddDays(-100).ToString() } }}, x => x.Where(e => e.GrantDate >= DateTime.Now.Date.AddDays(-100) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantDate).FormatCamelCase(), new List<string>() { null, DateTime.Now.Date.AddDays(-150).ToString() } }}, x => x.Where(e => e.GrantDate <=DateTime.Now.Date.AddDays(-150) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantDate).FormatCamelCase(), new List<string>() { DateTime.Now.Date.AddDays(-150).ToString(), DateTime.Now.Date.AddDays(-100).ToString() } }}, x => x.Where(e =>e.GrantDate >= DateTime.Now.Date.AddDays(-150) &&  e.GrantDate <=DateTime.Now.Date.AddDays(-100))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Pending.ToString() } }}, x => x.Where(e => e.GrantStatus == GrantStatus.Pending.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Inactive.ToString() } }}, x => x.Where(e => e.GrantStatus == GrantStatus.Inactive.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Pending.ToString(), GrantStatus.Inactive.ToString() } }}, x => x.Where(e => e.GrantStatus == GrantStatus.Pending.ToString() || e.GrantStatus == GrantStatus.Inactive.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantPackageCode).FormatCamelCase(), new List<string>() { "GPC1" } }}, x => x.Where(e => e.GrantPackageCode == "GPC1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantPackageCode).FormatCamelCase(), new List<string>() { "GPC2" } }}, x => x.Where(e => e.GrantPackageCode == "GPC2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.GrantPackageCode).FormatCamelCase(), new List<string>() { "GPC1", "GPC2" } }}, x => x.Where(e =>e.GrantPackageCode == "GPC1" || e.GrantPackageCode == "GPC2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Invalid.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Invalid)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Voided.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Pending.ToString(), EnvelopeStatus.Voided.ToString() , EnvelopeStatus.Invalid.ToString()} }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided || e.Status == EnvelopeStatus.Invalid || e.Status == EnvelopeStatus.Pending)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.StatusDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.StatusDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedGrantEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.StatusDate && e.StatusDate <= DateTime.Now.Date.AddDays(-10))),
                },
                new List<(SortDTO, Func<List<LinkedGrantEnvelopeDTO>, IEnumerable<LinkedGrantEnvelopeDTO>>)>()
                {
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false }, x => x.OrderBy(e => e.EnvelopeCode).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EnvelopeCode).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.DisplayName).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.DisplayName).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.EquityHolderCode).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.EquityHolderCode).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantNumber).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.GrantNumber).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantNumber).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.GrantNumber).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantType).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.GrantType).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantType).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.GrantType).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.GrantDate).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.GrantDate).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.GrantStatus).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.GrantStatus).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantPackageCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.GrantPackageCode).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.GrantPackageCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.GrantPackageCode).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Status).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Status).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.StatusDate).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                    //(new SortDTO(){SortColumn = nameof(LinkedGrantEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.StatusDate).ThenBy(e => e.GrantDate).ThenBy(e => e.LinkType).ThenBy(e => e.EntityId)),
                });
        }

        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopes_PlanLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<Dictionary<string, List<string>>, SortDTO, (List<LinkedGrantEnvelopeDTO> pageData, int totalCount)>>()
                {
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedPlanEnvelopesOld(companyId, 1000070, pageSize, page, filters, sortDto),
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedPlanEnvelopes(companyId,1000070, pageSize, page, filters, sortDto),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.Validate(linkedAwards,
                new List<(Dictionary<string, List<string>>, Func<List<LinkedGrantEnvelopeDTO>, IEnumerable<LinkedGrantEnvelopeDTO>>)>()
                {
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "E" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("E") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("2") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "la" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("LA"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "rs" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("RS"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "ID" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("ID"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "B" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "b" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "BR1" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("BR1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString(), EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString() || e.RelationshipToCompany  == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString(), EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString() || e.EquityHolderStatus  == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.HireDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.HireDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.HireDate && e.HireDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.TerminationDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.TerminationDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.TerminationDate && e.TerminationDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Invalid.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Invalid)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Voided.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Pending.ToString(), EnvelopeStatus.Voided.ToString() , EnvelopeStatus.Invalid.ToString()} }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided || e.Status == EnvelopeStatus.Invalid || e.Status == EnvelopeStatus.Pending)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.StatusDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.StatusDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.StatusDate && e.StatusDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1" } }}, x => x.Where(e => e.Subsidiary == "Sub1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub2" } }}, x => x.Where(e => e.Subsidiary == "Sub2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1", "Sub3" } }}, x => x.Where(e => e.Subsidiary == "Sub1" || e.Subsidiary == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1" } }}, x => x.Where(e => e.JobTitle == "Job1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job2" } }}, x => x.Where(e => e.JobTitle == "Job2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1", "Job3" } }}, x => x.Where(e => e.JobTitle == "Sub1" || e.JobTitle == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1" } }}, x => x.Where(e => e.Department == "Dep1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep2" } }}, x => x.Where(e => e.Department == "Dep2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1", "Dep3" } }}, x => x.Where(e => e.Department == "Dep1" || e.Department == "Dep3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1" } }}, x => x.Where(e => e.ExperienceGroup == "EG1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG2" } }}, x => x.Where(e => e.ExperienceGroup == "EG2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1", "EG3" } }}, x => x.Where(e => e.ExperienceGroup == "EG1" || e.ExperienceGroup == "EG3")),
                },
                new List<(SortDTO, Func<List<LinkedGrantEnvelopeDTO>, IEnumerable<LinkedGrantEnvelopeDTO>>)>()
                {
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false }, x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.ExperienceGroup)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.ExperienceGroup)),
                });
        }

        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopes_GPCLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<Dictionary<string, List<string>>, SortDTO, (List<LinkedGrantEnvelopeDTO> pageData, int totalCount)>>()
                {
                    //(filters, sortDto) => this.DocumentManagementService.GetLinkedGrantPackageCodeEnvelopesOld(companyId, 1000068, pageSize, page, filters, sortDto),
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedGrantPackageCodeEnvelopes(companyId,1000068, pageSize, page, filters, sortDto),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.Validate(linkedAwards,
                new List<(Dictionary<string, List<string>>, Func<List<LinkedGrantEnvelopeDTO>, IEnumerable<LinkedGrantEnvelopeDTO>>)>()
                {
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "E" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("E") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("2") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "la" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("LA"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "rs" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("RS"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "ID" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("ID"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "B" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "b" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "BR1" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("BR1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString(), EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString() || e.RelationshipToCompany  == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString(), EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString() || e.EquityHolderStatus  == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.HireDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.HireDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.HireDate && e.HireDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.TerminationDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.TerminationDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.TerminationDate && e.TerminationDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Invalid.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Invalid)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Voided.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Pending.ToString(), EnvelopeStatus.Voided.ToString() , EnvelopeStatus.Invalid.ToString()} }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided || e.Status == EnvelopeStatus.Invalid || e.Status == EnvelopeStatus.Pending)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.StatusDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.StatusDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.StatusDate && e.StatusDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1" } }}, x => x.Where(e => e.Subsidiary == "Sub1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub2" } }}, x => x.Where(e => e.Subsidiary == "Sub2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1", "Sub3" } }}, x => x.Where(e => e.Subsidiary == "Sub1" || e.Subsidiary == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1" } }}, x => x.Where(e => e.JobTitle == "Job1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job2" } }}, x => x.Where(e => e.JobTitle == "Job2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1", "Job3" } }}, x => x.Where(e => e.JobTitle == "Sub1" || e.JobTitle == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1" } }}, x => x.Where(e => e.Department == "Dep1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep2" } }}, x => x.Where(e => e.Department == "Dep2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1", "Dep3" } }}, x => x.Where(e => e.Department == "Dep1" || e.Department == "Dep3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1" } }}, x => x.Where(e => e.ExperienceGroup == "EG1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG2" } }}, x => x.Where(e => e.ExperienceGroup == "EG2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1", "EG3" } }}, x => x.Where(e => e.ExperienceGroup == "EG1" || e.ExperienceGroup == "EG3")),
                },
                new List<(SortDTO, Func<List<LinkedGrantEnvelopeDTO>, IEnumerable<LinkedGrantEnvelopeDTO>>)>()
                {
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false }, x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.ExperienceGroup)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.ExperienceGroup)),
                });
        }

        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopes_DGLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<Dictionary<string, List<string>>, SortDTO, (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount)>>()
                {
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedDistributionGroupEnvelopesOld(companyId, 1000067, pageSize, page, filters, sortDto),
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedDistributionGroupEnvelopes(companyId,1000067, pageSize, page, filters, sortDto),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.Validate(linkedAwards,
                new List<(Dictionary<string, List<string>>, Func<List<LinkedDistributionGroupEnvelopeDTO>, IEnumerable<LinkedDistributionGroupEnvelopeDTO>>)>()
                {
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "E" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("E") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("2") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "la" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("LA"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "rs" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("RS"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "ID" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("ID"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "B" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "b" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "BR1" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("BR1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString(), EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString() || e.RelationshipToCompany  == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString(), EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString() || e.EquityHolderStatus  == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.HireDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.HireDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.HireDate && e.HireDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.TerminationDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.TerminationDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.TerminationDate && e.TerminationDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Invalid.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Invalid)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Voided.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Pending.ToString(), EnvelopeStatus.Voided.ToString() , EnvelopeStatus.Invalid.ToString()} }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided || e.Status == EnvelopeStatus.Invalid || e.Status == EnvelopeStatus.Pending)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.StatusDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.StatusDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.StatusDate && e.StatusDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1" } }}, x => x.Where(e => e.Subsidiary == "Sub1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub2" } }}, x => x.Where(e => e.Subsidiary == "Sub2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1", "Sub3" } }}, x => x.Where(e => e.Subsidiary == "Sub1" || e.Subsidiary == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1" } }}, x => x.Where(e => e.JobTitle == "Job1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job2" } }}, x => x.Where(e => e.JobTitle == "Job2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1", "Job3" } }}, x => x.Where(e => e.JobTitle == "Sub1" || e.JobTitle == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1" } }}, x => x.Where(e => e.Department == "Dep1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep2" } }}, x => x.Where(e => e.Department == "Dep2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1", "Dep3" } }}, x => x.Where(e => e.Department == "Dep1" || e.Department == "Dep3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1" } }}, x => x.Where(e => e.ExperienceGroup == "EG1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG2" } }}, x => x.Where(e => e.ExperienceGroup == "EG2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1", "EG3" } }}, x => x.Where(e => e.ExperienceGroup == "EG1" || e.ExperienceGroup == "EG3")),
                },
                new List<(SortDTO, Func<List<LinkedDistributionGroupEnvelopeDTO>, IEnumerable<LinkedDistributionGroupEnvelopeDTO>>)>()
                {
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false }, x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.ExperienceGroup)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.ExperienceGroup)),
                });
        }

        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopes_TransactionLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<Dictionary<string, List<string>>, SortDTO, (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount)>>()
                {
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedTransactionEnvelopesOld(companyId, 1000083, pageSize, page, filters, sortDto),
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedTransactionEnvelopes(companyId,1000083, pageSize, page, filters, sortDto),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.Validate(linkedAwards,
                new List<(Dictionary<string, List<string>>, Func<List<LinkedTransactionEnvelopeDTO>, IEnumerable<LinkedTransactionEnvelopeDTO>>)>()
                {
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "E" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("E") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("2") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "la" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("LA"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "rs" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("RS"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "ID" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("ID"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "B" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "b" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "BR1" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("BR1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString(), EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString() || e.RelationshipToCompany  == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString(), EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString() || e.EquityHolderStatus  == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.HireDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.HireDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.HireDate && e.HireDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.TerminationDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.TerminationDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.TerminationDate && e.TerminationDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Invalid.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Invalid)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Voided.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Pending.ToString(), EnvelopeStatus.Voided.ToString() , EnvelopeStatus.Invalid.ToString()} }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided || e.Status == EnvelopeStatus.Invalid || e.Status == EnvelopeStatus.Pending)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.StatusDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.StatusDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.StatusDate && e.StatusDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1" } }}, x => x.Where(e => e.Subsidiary == "Sub1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub2" } }}, x => x.Where(e => e.Subsidiary == "Sub2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1", "Sub3" } }}, x => x.Where(e => e.Subsidiary == "Sub1" || e.Subsidiary == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1" } }}, x => x.Where(e => e.JobTitle == "Job1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job2" } }}, x => x.Where(e => e.JobTitle == "Job2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1", "Job3" } }}, x => x.Where(e => e.JobTitle == "Sub1" || e.JobTitle == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1" } }}, x => x.Where(e => e.Department == "Dep1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep2" } }}, x => x.Where(e => e.Department == "Dep2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1", "Dep3" } }}, x => x.Where(e => e.Department == "Dep1" || e.Department == "Dep3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1" } }}, x => x.Where(e => e.ExperienceGroup == "EG1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG2" } }}, x => x.Where(e => e.ExperienceGroup == "EG2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1", "EG3" } }}, x => x.Where(e => e.ExperienceGroup == "EG1" || e.ExperienceGroup == "EG3")),
                },
                new List<(SortDTO, Func<List<LinkedTransactionEnvelopeDTO>, IEnumerable<LinkedTransactionEnvelopeDTO>>)>()
                {
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false }, x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.ExperienceGroup)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.ExperienceGroup)),
                });
        }

        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopes_SeedCapitalLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<Dictionary<string, List<string>>, SortDTO, (List<LinkedSeedCapitalIssuanceEnvelopeDTO> pageData, int totalCount)>>()
                {
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, 1000084, pageSize, page, filters, sortDto),
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId,1000084, pageSize, page, filters, sortDto),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.Validate(linkedAwards,
                new List<(Dictionary<string, List<string>>, Func<List<LinkedSeedCapitalIssuanceEnvelopeDTO>, IEnumerable<LinkedSeedCapitalIssuanceEnvelopeDTO>>)>()
                {
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "E" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("E") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("2") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "la" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("LA"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "rs" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("RS"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "ID" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("ID"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "B" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "b" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "BR1" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("BR1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString(), EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString() || e.RelationshipToCompany  == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString(), EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString() || e.EquityHolderStatus  == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.HireDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.HireDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.HireDate && e.HireDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.TerminationDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.TerminationDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.TerminationDate && e.TerminationDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Invalid.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Invalid)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Voided.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Pending.ToString(), EnvelopeStatus.Voided.ToString() , EnvelopeStatus.Invalid.ToString()} }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided || e.Status == EnvelopeStatus.Invalid || e.Status == EnvelopeStatus.Pending)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.StatusDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.StatusDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.StatusDate && e.StatusDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1" } }}, x => x.Where(e => e.Subsidiary == "Sub1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub2" } }}, x => x.Where(e => e.Subsidiary == "Sub2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1", "Sub3" } }}, x => x.Where(e => e.Subsidiary == "Sub1" || e.Subsidiary == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1" } }}, x => x.Where(e => e.JobTitle == "Job1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job2" } }}, x => x.Where(e => e.JobTitle == "Job2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1", "Job3" } }}, x => x.Where(e => e.JobTitle == "Sub1" || e.JobTitle == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1" } }}, x => x.Where(e => e.Department == "Dep1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep2" } }}, x => x.Where(e => e.Department == "Dep2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1", "Dep3" } }}, x => x.Where(e => e.Department == "Dep1" || e.Department == "Dep3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1" } }}, x => x.Where(e => e.ExperienceGroup == "EG1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG2" } }}, x => x.Where(e => e.ExperienceGroup == "EG2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1", "EG3" } }}, x => x.Where(e => e.ExperienceGroup == "EG1" || e.ExperienceGroup == "EG3")),
                },
                new List<(SortDTO, Func<List<LinkedSeedCapitalIssuanceEnvelopeDTO>, IEnumerable<LinkedSeedCapitalIssuanceEnvelopeDTO>>)>()
                {
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false }, x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.ExperienceGroup)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.ExperienceGroup)),
                });
        }

        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopes_ExercisePackage_PlanLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<Dictionary<string, List<string>>, SortDTO, (List<LinkedGrantEnvelopeDTO> pageData, int totalCount)>>()
                {
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedPlanEnvelopesOld(companyId, 1000069, pageSize, page, filters, sortDto),
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedPlanEnvelopes(companyId,1000069, pageSize, page, filters, sortDto),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.Validate(linkedAwards,
                new List<(Dictionary<string, List<string>>, Func<List<LinkedGrantEnvelopeDTO>, IEnumerable<LinkedGrantEnvelopeDTO>>)>()
                {
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "E" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("E") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("2") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "la" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("LA"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "rs" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("RS"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "ID" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("ID"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "B" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "b" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "BR1" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("BR1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString(), EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString() || e.RelationshipToCompany  == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString(), EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString() || e.EquityHolderStatus  == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.HireDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.HireDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.HireDate && e.HireDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.TerminationDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.TerminationDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.TerminationDate && e.TerminationDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Invalid.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Invalid)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Voided.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Pending.ToString(), EnvelopeStatus.Voided.ToString() , EnvelopeStatus.Invalid.ToString()} }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided || e.Status == EnvelopeStatus.Invalid || e.Status == EnvelopeStatus.Pending)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.StatusDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.StatusDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.StatusDate && e.StatusDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1" } }}, x => x.Where(e => e.Subsidiary == "Sub1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub2" } }}, x => x.Where(e => e.Subsidiary == "Sub2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1", "Sub3" } }}, x => x.Where(e => e.Subsidiary == "Sub1" || e.Subsidiary == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1" } }}, x => x.Where(e => e.JobTitle == "Job1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job2" } }}, x => x.Where(e => e.JobTitle == "Job2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1", "Job3" } }}, x => x.Where(e => e.JobTitle == "Sub1" || e.JobTitle == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1" } }}, x => x.Where(e => e.Department == "Dep1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep2" } }}, x => x.Where(e => e.Department == "Dep2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1", "Dep3" } }}, x => x.Where(e => e.Department == "Dep1" || e.Department == "Dep3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1" } }}, x => x.Where(e => e.ExperienceGroup == "EG1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG2" } }}, x => x.Where(e => e.ExperienceGroup == "EG2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1", "EG3" } }}, x => x.Where(e => e.ExperienceGroup == "EG1" || e.ExperienceGroup == "EG3")),
                },
                new List<(SortDTO, Func<List<LinkedGrantEnvelopeDTO>, IEnumerable<LinkedGrantEnvelopeDTO>>)>()
                {
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false }, x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.ExperienceGroup)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.ExperienceGroup)),
                });
        }

        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopes_ExercisePackage_GPCLinked()
        {
            throw new NotImplementedException();
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<Dictionary<string, List<string>>, SortDTO, (List<LinkedGrantEnvelopeDTO> pageData, int totalCount)>>()
                {
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedGrantPackageCodeEnvelopesOld(companyId, 1000083, pageSize, page, filters, sortDto),
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedGrantPackageCodeEnvelopes(companyId,1000083, pageSize, page, filters, sortDto),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.Validate(linkedAwards,
                new List<(Dictionary<string, List<string>>, Func<List<LinkedGrantEnvelopeDTO>, IEnumerable<LinkedGrantEnvelopeDTO>>)>()
                {
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "E" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("E") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("2") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "la" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("LA"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "rs" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("RS"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "ID" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("ID"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "B" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "b" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "BR1" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("BR1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString(), EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString() || e.RelationshipToCompany  == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString(), EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString() || e.EquityHolderStatus  == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.HireDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.HireDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.HireDate && e.HireDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.TerminationDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.TerminationDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.TerminationDate && e.TerminationDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Invalid.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Invalid)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Voided.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Pending.ToString(), EnvelopeStatus.Voided.ToString() , EnvelopeStatus.Invalid.ToString()} }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided || e.Status == EnvelopeStatus.Invalid || e.Status == EnvelopeStatus.Pending)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.StatusDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.StatusDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.StatusDate && e.StatusDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1" } }}, x => x.Where(e => e.Subsidiary == "Sub1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub2" } }}, x => x.Where(e => e.Subsidiary == "Sub2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1", "Sub3" } }}, x => x.Where(e => e.Subsidiary == "Sub1" || e.Subsidiary == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1" } }}, x => x.Where(e => e.JobTitle == "Job1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job2" } }}, x => x.Where(e => e.JobTitle == "Job2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1", "Job3" } }}, x => x.Where(e => e.JobTitle == "Sub1" || e.JobTitle == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1" } }}, x => x.Where(e => e.Department == "Dep1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep2" } }}, x => x.Where(e => e.Department == "Dep2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1", "Dep3" } }}, x => x.Where(e => e.Department == "Dep1" || e.Department == "Dep3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1" } }}, x => x.Where(e => e.ExperienceGroup == "EG1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG2" } }}, x => x.Where(e => e.ExperienceGroup == "EG2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1", "EG3" } }}, x => x.Where(e => e.ExperienceGroup == "EG1" || e.ExperienceGroup == "EG3")),
                },
                new List<(SortDTO, Func<List<LinkedGrantEnvelopeDTO>, IEnumerable<LinkedGrantEnvelopeDTO>>)>()
                {
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false }, x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.ExperienceGroup)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.ExperienceGroup)),
                });
        }

        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopes_NoneLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<Dictionary<string, List<string>>, SortDTO, (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount)>>()
                {
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedNoneEnvelopesOld(companyId, 1000085),
                    (filters, sortDto) => this.DocumentManagementService.GetLinkedNoneEnvelopes(companyId,1000085),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.Validate(linkedAwards,
                new List<(Dictionary<string, List<string>>, Func<List<LinkedRecipientEnvelopeDTO>, IEnumerable<LinkedRecipientEnvelopeDTO>>)>()
                {
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "E" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("E") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } }}, x => x.Where(e => e.EnvelopeCode?.ToUpper().Contains("2") ?? false)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "la" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("LA"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "rs" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("RS"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "ID" } }}, x => x.Where(e => e.DisplayName.ToUpper().Contains("ID"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "B" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "b" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("B"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), new List<string>() { "BR1" } }}, x => x.Where(e => e.EquityHolderCode.ToUpper().Contains("BR1"))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), new List<string>() { EquityHolderRelationship.Employee.ToString(), EquityHolderRelationship.NonEmployee.ToString() } }}, x => x.Where(e => e.RelationshipToCompany == EquityHolderRelationship.Employee.ToString() || e.RelationshipToCompany  == EquityHolderRelationship.NonEmployee.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), new List<string>() { EquityHolderStatus.Active.ToString(), EquityHolderStatus.Terminated.ToString() } }}, x => x.Where(e => e.EquityHolderStatus == EquityHolderStatus.Active.ToString() || e.EquityHolderStatus  == EquityHolderStatus.Terminated.ToString())),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.HireDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.HireDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.HireDate && e.HireDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.TerminationDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.TerminationDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.TerminationDate && e.TerminationDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Invalid.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Invalid)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Voided.ToString() } }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Pending.ToString(), EnvelopeStatus.Voided.ToString() , EnvelopeStatus.Invalid.ToString()} }}, x => x.Where(e => e.Status == EnvelopeStatus.Voided || e.Status == EnvelopeStatus.Invalid || e.Status == EnvelopeStatus.Pending)),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => e.StatusDate >= DateTimeOffset.Now.Date.AddDays(-10) )),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { null, DateTimeOffset.Now.Date.AddDays(-15).ToString() } }}, x => x.Where(e => e.StatusDate <= DateTimeOffset.Now.Date.AddDays(-15))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { DateTimeOffset.Now.Date.AddDays(-15).ToString(), DateTimeOffset.Now.Date.AddDays(-10).ToString() } }}, x => x.Where(e => DateTimeOffset.Now.Date.AddDays(-15) <= e.StatusDate && e.StatusDate <= DateTime.Now.Date.AddDays(-10))),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1" } }}, x => x.Where(e => e.Subsidiary == "Sub1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub2" } }}, x => x.Where(e => e.Subsidiary == "Sub2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), new List<string>() { "Sub1", "Sub3" } }}, x => x.Where(e => e.Subsidiary == "Sub1" || e.Subsidiary == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1" } }}, x => x.Where(e => e.JobTitle == "Job1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job2" } }}, x => x.Where(e => e.JobTitle == "Job2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), new List<string>() { "Job1", "Job3" } }}, x => x.Where(e => e.JobTitle == "Sub1" || e.JobTitle == "Sub3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1" } }}, x => x.Where(e => e.Department == "Dep1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep2" } }}, x => x.Where(e => e.Department == "Dep2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), new List<string>() { "Dep1", "Dep3" } }}, x => x.Where(e => e.Department == "Dep1" || e.Department == "Dep3")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1" } }}, x => x.Where(e => e.ExperienceGroup == "EG1")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG2" } }}, x => x.Where(e => e.ExperienceGroup == "EG2")),
                    //(new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), new List<string>() { "EG1", "EG3" } }}, x => x.Where(e => e.ExperienceGroup == "EG1" || e.ExperienceGroup == "EG3")),
                },
                new List<(SortDTO, Func<List<LinkedRecipientEnvelopeDTO>, IEnumerable<LinkedRecipientEnvelopeDTO>>)>()
                {
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = false }, x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EnvelopeCode).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EnvelopeCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.DisplayName)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.EquityHolderCode)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.RelationshipToCompany)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.EquityHolderStatus)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.HireDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true },x => x.OrderBy(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false },x => x.OrderByDescending(e => e.TerminationDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Status)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.StatusDate)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Subsidiary)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.JobTitle)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.Department)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false },x => x.OrderBy(e => e.ExperienceGroup)),
                    //(new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true },x => x.OrderByDescending(e => e.ExperienceGroup)),
                });
        }

        private void Validate<T>(List<Func<Dictionary<string, List<string>>, SortDTO, (List<T> pageData, int totalCount)>> actions,
            List<(Dictionary<string, List<string>>, Func<List<T>, IEnumerable<T>>)> filters,
            List<(SortDTO, Func<List<T>, IEnumerable<T>>)> sorts)
        {

            foreach (var act in actions)
            {
                Stopwatch stopwatch = new Stopwatch();

                stopwatch.Restart();
                var allData = act(null, null).pageData;
                stopwatch.Stop();
                _testOutputHelper.WriteLine($"Action {actions.IndexOf(act) + 1} Compile {stopwatch.ElapsedMilliseconds}");

                stopwatch.Restart();
                allData = act(null, null).pageData;
                stopwatch.Stop();
                _testOutputHelper.WriteLine($"Action {actions.IndexOf(act) + 1} Query {stopwatch.ElapsedMilliseconds}");
                foreach (var filter in filters)
                {
                    _testOutputHelper.WriteLine(JsonConvert.SerializeObject(filter.Item1));
                    stopwatch.Restart();
                    var data = act(filter.Item1, null).pageData;
                    stopwatch.Stop();
                    _testOutputHelper.WriteLine($"Action {actions.IndexOf(act) + 1} filter {stopwatch.ElapsedMilliseconds}");
                    data.Should().BeEquivalentTo(filter.Item2(allData));
                }

                foreach (var sort in sorts)
                {
                    _testOutputHelper.WriteLine(JsonConvert.SerializeObject(sort.Item1));
                    stopwatch.Restart();
                    var data = act(null, sort.Item1).pageData;
                    stopwatch.Stop();
                    _testOutputHelper.WriteLine($"Action {actions.IndexOf(act) + 1} sort {stopwatch.ElapsedMilliseconds}");
                    data.Should().BeEquivalentTo(sort.Item2(allData));
                }
            }

            actions.Aggregate((x1, x2) =>
            {
                var x1Res = x1(null, null);
                var x2Res = x2(null, null);
                x2Res.Should()
                .BeEquivalentTo(x1Res, ci => ci.IncludingNestedObjects());
                x1Res.pageData.Should().NotBeEmpty();
                x2Res.pageData.Should().NotBeEmpty();
                return x2;
            });
        }


        //[Fact(Skip = "Dev Test")]
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopeValidation_EquityholderLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedValidations = new List<Func<List<LinkedEnvelopeValidationDTO>>>()
                {
                    () => this.DocumentManagementService.GetLinkedEquityHolderEnvelopeValidationsOld(companyId, 1000066, 5684626),
                    () => this.DocumentManagementService.GetLinkedEquityHolderEnvelopeValidations(companyId, 1000066, 5684626),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.ValidateValidations(linkedValidations,
                x => x.Should().HaveCountGreaterOrEqualTo(3)
                );
        }

        [Theory]
        [InlineData(9708962, RecipientLinkType.StockOption)]
        [InlineData(8172948, RecipientLinkType.RsAward)]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopeValidation_GrantLinked(int entityId, RecipientLinkType recipientLinkType)
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<List<LinkedEnvelopeValidationDTO>>>()
                {
                    () => this.DocumentManagementService.GetLinkedAwardEnvelopeValidationsOld(companyId, 1000065, entityId, recipientLinkType),
                    () => this.DocumentManagementService.GetLinkedAwardEnvelopeValidations(companyId, 1000065, entityId, recipientLinkType),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.ValidateValidations(linkedAwards);
        }

        [Theory]
        [InlineData(9708962, RecipientLinkType.StockOption)]
        [InlineData(8172948, RecipientLinkType.RsAward)]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopeValidation_GrantLinked_GrantAcceptance(int entityId, RecipientLinkType recipientLinkType)
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedAwards = new List<Func<List<LinkedEnvelopeValidationDTO>>>()
                {
                    () => this.DocumentManagementService.GetLinkedAwardEnvelopeValidationsOld(companyId, 1000065, entityId, recipientLinkType),
                    () => this.DocumentManagementService.GetLinkedAwardEnvelopeValidations(companyId, 1000065, entityId, recipientLinkType),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.ValidateValidations(linkedAwards);
        }

        [Theory]
        [InlineData(9708962, RecipientLinkType.StockOption)]
        [InlineData(8172948, RecipientLinkType.RsAward)]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopeValidation_PlanLinked(int entityId, RecipientLinkType recipientLinkType)
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedValidations = new List<Func<List<LinkedEnvelopeValidationDTO>>>()
                {
                    () => this.DocumentManagementService.GetLinkedPlanEnvelopeValidationsOld(companyId, 1000065, entityId, recipientLinkType),
                    () => this.DocumentManagementService.GetLinkedPlanEnvelopeValidations(companyId, 1000065, entityId, recipientLinkType),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.ValidateValidations(linkedValidations);
        }

        [Theory]
        [InlineData(9708962, RecipientLinkType.StockOption)]
        [InlineData(8172948, RecipientLinkType.RsAward)]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopeValidation_GPCLinked(int entityId, RecipientLinkType recipientLinkType)
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedValidations = new List<Func<List<LinkedEnvelopeValidationDTO>>>()
                {
                    () => this.DocumentManagementService.GetLinkedGrantPackageCodeEnvelopeValidationsOld(companyId, 1000065, entityId, recipientLinkType),
                    () => this.DocumentManagementService.GetLinkedGrantPackageCodeEnvelopeValidations(companyId, 1000065, entityId, recipientLinkType),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.ValidateValidations(linkedValidations);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopeValidation_DGLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedValidations = new List<Func<List<LinkedEnvelopeValidationDTO>>>()
                {
                    () => this.DocumentManagementService.GetLinkedDistributionGroupEnvelopeValidationsOld(companyId, 1000066, 1),
                    () => this.DocumentManagementService.GetLinkedDistributionGroupEnvelopeValidations(companyId, 1000066, 1),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.ValidateValidations(linkedValidations);
        }

        [Theory]
        [InlineData(9708962, RecipientLinkType.Exercise)]
        [InlineData(8172948, RecipientLinkType.RsEvent)]
        [InlineData(8172948, RecipientLinkType.PIURepurchase)]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopeValidation_TransactionLinked(int entityId, RecipientLinkType recipientLinkType)
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedValidations = new List<Func<List<LinkedEnvelopeValidationDTO>>>()
                {
                    () => this.DocumentManagementService.GetLinkedTransactionEnvelopeValidationsOld(companyId, 1000065, entityId, recipientLinkType),
                    () => this.DocumentManagementService.GetLinkedTransactionEnvelopeValidations(companyId, 1000065, entityId, recipientLinkType),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.ValidateValidations(linkedValidations);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopeValidation_SeedCapitalAcceptance_GPCLinked()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedValidations = new List<Func<List<LinkedEnvelopeValidationDTO>>>()
                {
                    () => this.DocumentManagementService.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidationsOld(companyId, 1000066, 1),
                    () => this.DocumentManagementService.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(companyId, 1000066, 1),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.ValidateValidations(linkedValidations);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPackageEnvelopeValidation_None()
        {
            int companyId = 1158736;
            int page = 1;
            int pageSize = int.MaxValue;
            var linkedValidations = new List<Func<List<LinkedEnvelopeValidationDTO>>>()
                {
                    () => this.DocumentManagementService.GetLinkedNoneEnvelopeValidationsOld(companyId, 1000066),
                    () => this.DocumentManagementService.GetLinkedNoneEnvelopeValidations(companyId, 1000066),
                };

            this.DocumentManagementService.GetPackages(companyId, pageSize, page, null, null);

            this.ValidateValidations(linkedValidations);
        }


        private void ValidateValidations(List<Func<List<LinkedEnvelopeValidationDTO>>> actions,
            params Action<List<LinkedEnvelopeValidationDTO>>[] additionalValidations)
        {
            foreach (var act in actions)
            {
                Stopwatch stopwatch = new Stopwatch();

                stopwatch.Restart();
                var allData = act();
                stopwatch.Stop();
                _testOutputHelper.WriteLine($"Action {actions.IndexOf(act) + 1} Compile {stopwatch.ElapsedMilliseconds}");

                stopwatch.Restart();
                allData = act();
                stopwatch.Stop();
                _testOutputHelper.WriteLine($"Action {actions.IndexOf(act) + 1} Query {stopwatch.ElapsedMilliseconds}");
            }

            actions.Aggregate((x1, x2) =>
            {
                var x1Res = x1();
                var x2Res = x2();
                x1Res.ForEach(x => x2Res.Should().ContainEquivalentOf(x));
                x2Res.Should().BeEquivalentTo(x1Res);
                return x2;
            });

            actions.ForEach(x =>
            {
                var res = x();
                foreach (var av in additionalValidations)
                {
                    av(res);
                }
            });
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
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType,
                    Name = package.Name,
                    PackageType = PackageType.Distribution,
                    Status = package.EffectiveDate > now ? PackageStatus.PendingRelease : PackageStatus.Released,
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
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType,
                    Name = package.Name,
                    PackageType = PackageType.Distribution,
                    Status = package.EffectiveDate > now ? PackageStatus.PendingRelease : PackageStatus.Released,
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
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType,
                    Name = package.Name,
                    PackageType = PackageType.ExerciseAgreement,
                    Status = PackageStatus.PendingRelease,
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
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType,
                    Name = package.Name,
                    PackageType = PackageType.ExerciseAgreement,
                    Status = PackageStatus.Released,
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
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType,
                    Name = package.Name,
                    PackageType = PackageType.GrantAcceptance,
                    Status = PackageStatus.PendingRelease,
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
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType,
                    Name = package.Name,
                    PackageType = PackageType.GrantAcceptance,
                    Status = PackageStatus.Released,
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
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType,
                    Name = package.Name,
                    PackageType = PackageType.Signature,
                    Status = PackageStatus.PendingRelease,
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
                    LinkedType = recipients.OfType<DynamicRecipient>().FirstOrDefault()?.DynamicType,
                    Name = package.Name,
                    PackageType = PackageType.Signature,
                    Status = PackageStatus.Released,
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
