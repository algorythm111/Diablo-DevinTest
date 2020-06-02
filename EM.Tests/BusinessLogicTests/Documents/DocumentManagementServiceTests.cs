using AutoMapper.Mappers;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Services;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using FluentAssertions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Hosting;
using System.Linq;
using System.Linq.Expressions;
using Xunit;
using Xunit.Abstractions;

namespace EM.Tests.BusinessLogicTests.Documents
{
    public class DocumentManagementServiceTests
    {
        public class GetPackages
        {
            public static IEnumerable<object[]> DistributionSelectorData()
            {
                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 1",
                    DynamicRecipients = new List<DynamicRecipientQuery>().AsQueryable(),
                    EffectiveDate = DateTime.Now.AddDays(1),
                    Envelopes = new List<EnvelopeQuery>().AsQueryable(),
                    Id = 5,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 20,
                    Name = "The name 1",
                    TemplateDocuments = new List<DocumentQuery>().AsQueryable()
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedEquityHolders } }.AsQueryable(),
                    EffectiveDate = DateTime.Now.AddDays(-1),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Completed } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedGrantPackageCodes } }.AsQueryable(),
                    EffectiveDate = DateTime.Now.AddDays(-1),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Declined } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedGrants } }.AsQueryable(),
                    EffectiveDate = DateTime.Now.AddDays(-1),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Error } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedPlans } }.AsQueryable(),
                    EffectiveDate = DateTime.Now.AddDays(-1),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Processing } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedSecurities } }.AsQueryable(),
                    EffectiveDate = DateTime.Now.AddDays(-1),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Released } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedSecurityIssues } }.AsQueryable(),
                    EffectiveDate = DateTime.Now.AddDays(-1),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Voided } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedSeedCapitalIssues } }.AsQueryable(),
                    EffectiveDate = DateTime.Now.AddDays(-1),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.WaitingForOthers } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedSeedCapitalIssues } }.AsQueryable(),
                    EffectiveDate = DateTime.Now.AddDays(-1),
                    Envelopes = new List<EnvelopeQuery>() {
                            new EnvelopeQuery() { Status = EnvelopeStatus.Completed },
                            new EnvelopeQuery() { Status = EnvelopeStatus.Declined },
                            new EnvelopeQuery() { Status = EnvelopeStatus.Error },
                            new EnvelopeQuery() { Status = EnvelopeStatus.Processing },
                            new EnvelopeQuery() { Status = EnvelopeStatus.Released },
                            new EnvelopeQuery() { Status = EnvelopeStatus.Voided },
                            new EnvelopeQuery() { Status = EnvelopeStatus.WaitingForOthers }
                    }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                });
            }

            public static IEnumerable<object[]> ExerciseAcceptanceSelectorData() => GetDocumentPackageSelectorData(PackageType.ExerciseAcceptance);
            public static IEnumerable<object[]> GrantAcceptanceSelectorData() => GetDocumentPackageSelectorData(PackageType.GrantAcceptance);
            public static IEnumerable<object[]> SecurityIssueSelectorData() => GetDocumentPackageSelectorData(PackageType.SecurityCertificate);
            public static IEnumerable<object[]> SeedCapitalSelectorData() => GetDocumentPackageSelectorData(PackageType.SeedCapitalAcceptance);
            public static IEnumerable<object[]> SignatureSelectorData() => GetDocumentPackageSelectorData(PackageType.Signature);
            public static IEnumerable<object[]> FilterData()
            {
                DateTime now = DateTime.Now;
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Effective Date 1",
                        PropertyName = nameof(PackageDTO.EffectiveDate).FormatCamelCase(),
                        PropertyValues = new List<string>(){SerializeDateTime( now.AddDays(-1)), ""},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 5, EffectiveDate = null},
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Effective Date 2",
                        PropertyName= nameof(PackageDTO.EffectiveDate).FormatCamelCase(),
                        PropertyValues=  new List<string>(){"", SerializeDateTime( now.AddDays(1))},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 5, EffectiveDate = null},
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Effective Date 3",
                        PropertyName = nameof(PackageDTO.EffectiveDate).FormatCamelCase(),
                        PropertyValues = new List<string>(){ SerializeDateTime(now.AddDays(-1)), SerializeDateTime(now.AddDays(1))},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(-2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 1, EffectiveDate = now.AddDays(2)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 5, EffectiveDate = null},
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id= 2, EffectiveDate = now.AddDays(-1)},
                            new DocumentManagementService.PackageDtoQuery(){Id= 3, EffectiveDate = now},
                            new DocumentManagementService.PackageDtoQuery(){Id= 4, EffectiveDate = now.AddDays(1)},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Linked Type 1",
                        PropertyName = nameof(PackageDTO.LinkedType).FormatCamelCase(),
                        PropertyValues = new List<string>(){RecipientDynamicType.LinkedEquityHolders.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Linked Type 2",
                        PropertyName = nameof(PackageDTO.LinkedType).FormatCamelCase(),
                        PropertyValues = new List<string>(){RecipientDynamicType.LinkedGrantPackageCodes.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Linked Type 3",
                        PropertyName = nameof(PackageDTO.LinkedType).FormatCamelCase(),
                        PropertyValues = new List<string>(){RecipientDynamicType.LinkedGrants.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Linked Type 4",
                        PropertyName = nameof(PackageDTO.LinkedType).FormatCamelCase(),
                        PropertyValues = new List<string>(){RecipientDynamicType.LinkedPlans.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Linked Type 5",
                        PropertyName = nameof(PackageDTO.LinkedType).FormatCamelCase(),
                        PropertyValues = new List<string>(){RecipientDynamicType.LinkedSecurities.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Linked Type 6",
                        PropertyName = nameof(PackageDTO.LinkedType).FormatCamelCase(),
                        PropertyValues = new List<string>(){RecipientDynamicType.LinkedSecurityIssues.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Linked Type 7",
                        PropertyName = nameof(PackageDTO.LinkedType).FormatCamelCase(),
                        PropertyValues = new List<string>(){RecipientDynamicType.LinkedSeedCapitalIssues.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Linked Type 8",
                        PropertyName = nameof(PackageDTO.LinkedType).FormatCamelCase(),
                        PropertyValues = new List<string>(){
                            RecipientDynamicType.LinkedEquityHolders.ToString(),
                            RecipientDynamicType.LinkedGrants.ToString(),
                            RecipientDynamicType.LinkedSecurities.ToString(),
                            RecipientDynamicType.LinkedSeedCapitalIssues.ToString()
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Linked Type 9",
                        PropertyName = nameof(PackageDTO.LinkedType).FormatCamelCase(),
                        PropertyValues = new List<string>(){
                            RecipientDynamicType.LinkedGrantPackageCodes.ToString(),
                            RecipientDynamicType.LinkedPlans.ToString(),
                            RecipientDynamicType.LinkedSecurityIssues.ToString(),
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, LinkType = RecipientDynamicType.LinkedEquityHolders},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        },
                        Expected = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Name 1",
                        PropertyName = nameof(PackageDTO.Name).FormatCamelCase(),
                        PropertyValues = new List<string>(){"aname" },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, Name = "ANAE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Name 2",
                        PropertyName = nameof(PackageDTO.Name).FormatCamelCase(),
                        PropertyValues = new List<string>(){"ANAME" },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, Name = "ANAE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Name 3",
                        PropertyName = nameof(PackageDTO.Name).FormatCamelCase(),
                        PropertyValues = new List<string>(){"AnamE" },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, Name = "ANAE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Name = "ANAME" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Name = "aname" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, Name = "AnamE" },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, Name = "ANAME with extra" },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Package Type 1",
                        PropertyName = nameof(PackageDTO.PackageType).FormatCamelCase(),
                        PropertyValues = new List<string>(){PackageType.Distribution.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Package Type 2",
                        PropertyName = nameof(PackageDTO.PackageType).FormatCamelCase(),
                        PropertyValues = new List<string>(){PackageType.ExerciseAcceptance.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Package Type 3",
                        PropertyName = nameof(PackageDTO.PackageType).FormatCamelCase(),
                        PropertyValues = new List<string>(){PackageType.GrantAcceptance.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Package Type 4",
                        PropertyName = nameof(PackageDTO.PackageType).FormatCamelCase(),
                        PropertyValues = new List<string>(){PackageType.SecurityCertificate.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Package Type 5",
                        PropertyName = nameof(PackageDTO.PackageType).FormatCamelCase(),
                        PropertyValues = new List<string>(){PackageType.SeedCapitalAcceptance.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Package Type 6",
                        PropertyName = nameof(PackageDTO.PackageType).FormatCamelCase(),
                        PropertyValues = new List<string>(){PackageType.Signature.ToString() },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Package Type 7",
                        PropertyName = nameof(PackageDTO.PackageType).FormatCamelCase(),
                        PropertyValues = new List<string>(){
                            PackageType.Distribution.ToString(),
                            PackageType.GrantAcceptance.ToString(),
                            PackageType.SeedCapitalAcceptance.ToString()
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Package Type 8",
                        PropertyName = nameof(PackageDTO.PackageType).FormatCamelCase(),
                        PropertyValues = new List<string>(){
                            PackageType.ExerciseAcceptance.ToString(),
                            PackageType.SecurityCertificate.ToString(),
                            PackageType.Signature.ToString()
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, PackageType = PackageType.Distribution },
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, PackageType = PackageType.ExerciseAcceptance },
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Status 1",
                        PropertyName = nameof(PackageDTO.Status).FormatCamelCase(),
                        PropertyValues = new List<string>(){
                            PackageStatus.PendingRelease.ToString()
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Status 2",
                        PropertyName = nameof(PackageDTO.Status).FormatCamelCase(),
                        PropertyValues = new List<string>(){
                            PackageStatus.Released.ToString()
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "Status 3",
                        PropertyName = nameof(PackageDTO.Status).FormatCamelCase(),
                        PropertyValues = new List<string>(){
                            PackageStatus.PendingRelease.ToString(),
                            PackageStatus.Released.ToString()
                        },
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, Status = PackageStatus.PendingRelease},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, Status = PackageStatus.Released},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TemplateDocumentCounts 1",
                        PropertyName = nameof(PackageDTO.TemplateDocumentCounts).FormatCamelCase(),
                        PropertyValues = new List<string>(){"2"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TemplateDocumentCounts = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TemplateDocumentCounts = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TemplateDocumentCounts = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TemplateDocumentCounts = 2},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TemplateDocumentCounts 2",
                        PropertyName = nameof(PackageDTO.TemplateDocumentCounts).FormatCamelCase(),
                        PropertyValues = new List<string>(){"3"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TemplateDocumentCounts = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TemplateDocumentCounts = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TemplateDocumentCounts = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TemplateDocumentCounts 3",
                        PropertyName = nameof(PackageDTO.TemplateDocumentCounts).FormatCamelCase(),
                        PropertyValues = new List<string>(){"a"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TemplateDocumentCounts = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TemplateDocumentCounts = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TemplateDocumentCounts = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TemplateDocumentCounts = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TemplateDocumentCounts = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TemplateDocumentCounts = 4},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TotalCompleted 1",
                        PropertyName = nameof(PackageDTO.TotalCompleted).FormatCamelCase(),
                        PropertyValues = new List<string>(){"2"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalCompleted = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalCompleted = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TotalCompleted 2",
                        PropertyName = nameof(PackageDTO.TemplateDocumentCounts).FormatCamelCase(),
                        PropertyValues = new List<string>(){"3"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalCompleted = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalCompleted = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TotalCompleted 3",
                        PropertyName = nameof(PackageDTO.TotalCompleted).FormatCamelCase(),
                        PropertyValues = new List<string>(){"a"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalCompleted = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalCompleted = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalCompleted = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalCompleted = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalCompleted = 4},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TotalErrors 1",
                        PropertyName = nameof(PackageDTO.TotalErrors).FormatCamelCase(),
                        PropertyValues = new List<string>(){"2"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalErrors = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalErrors = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalErrors = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalErrors = 2},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TotalErrors 2",
                        PropertyName = nameof(PackageDTO.TotalErrors).FormatCamelCase(),
                        PropertyValues = new List<string>(){"3"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalErrors = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalErrors = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalErrors = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TotalErrors 3",
                        PropertyName = nameof(PackageDTO.TemplateDocumentCounts).FormatCamelCase(),
                        PropertyValues = new List<string>(){"a"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalErrors = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalErrors = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalErrors = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalErrors = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalErrors = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalErrors = 4},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TotalReleased 1",
                        PropertyName = nameof(PackageDTO.TotalReleased).FormatCamelCase(),
                        PropertyValues = new List<string>(){"2"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalReleased = 2},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TotalReleased 2",
                        PropertyName = nameof(PackageDTO.TotalReleased).FormatCamelCase(),
                        PropertyValues = new List<string>(){"3"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData()
                    {
                        TestName = "TemplateDocumentCounts 3",
                        PropertyName = nameof(PackageDTO.TotalReleased).FormatCamelCase(),
                        PropertyValues = new List<string>(){"a"},
                        Data = new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        },
                        Expected =  new List<DocumentManagementService.PackageDtoQuery>()
                        {
                            new DocumentManagementService.PackageDtoQuery(){Id = 1, TotalReleased = 0},
                            new DocumentManagementService.PackageDtoQuery(){Id = 2, TotalReleased = 2},
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, TotalReleased = 4},
                        }
                    }
                };


            }

            private static IEnumerable<object[]> GetDocumentPackageSelectorData(PackageType packageType)
            {
                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 1",
                    DynamicRecipients = new List<DynamicRecipientQuery>().AsQueryable(),
                    Envelopes = new List<EnvelopeQuery>().AsQueryable(),
                    Id = 5,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 20,
                    Name = "The name 1",
                    TemplateDocuments = new List<DocumentQuery>().AsQueryable()
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedEquityHolders } }.AsQueryable(),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Completed } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedGrantPackageCodes } }.AsQueryable(),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Declined } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedGrants } }.AsQueryable(),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Error } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedPlans } }.AsQueryable(),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Processing } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedSecurities } }.AsQueryable(),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Released } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedSecurityIssues } }.AsQueryable(),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.Voided } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedSeedCapitalIssues } }.AsQueryable(),
                    Envelopes = new List<EnvelopeQuery>() { new EnvelopeQuery() { Status = EnvelopeStatus.WaitingForOthers } }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    DynamicRecipients = new List<DynamicRecipientQuery>() { new DynamicRecipientQuery() { DynamicType = RecipientDynamicType.LinkedSeedCapitalIssues } }.AsQueryable(),
                    Envelopes = new List<EnvelopeQuery>() {
                            new EnvelopeQuery() { Status = EnvelopeStatus.Completed },
                            new EnvelopeQuery() { Status = EnvelopeStatus.Declined },
                            new EnvelopeQuery() { Status = EnvelopeStatus.Error },
                            new EnvelopeQuery() { Status = EnvelopeStatus.Processing },
                            new EnvelopeQuery() { Status = EnvelopeStatus.Released },
                            new EnvelopeQuery() { Status = EnvelopeStatus.Voided },
                            new EnvelopeQuery() { Status = EnvelopeStatus.WaitingForOthers }
                    }.AsQueryable(),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    TemplateDocuments = new List<DocumentQuery>() { new DocumentQuery() }.AsQueryable()
                }, packageType);
            }



            [Theory]
            [MemberData(nameof(DistributionSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectDistributionPackages(DistributionPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DistributionPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Do<Expression<Func<DistributionPackageQuery, DocumentManagementService.PackageDtoQuery>>>(e => selector = e),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(ExerciseAcceptanceSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectExerciseAcceptancePackages(DocumentPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<Expression<Func<DistributionPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Do<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(e => selector = e),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(GrantAcceptanceSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectGrantAcceptancePackages(DocumentPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<Expression<Func<DistributionPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Do<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(e => selector = e),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(SecurityIssueSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectSecurityCertificatePackages(DocumentPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<Expression<Func<DistributionPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Do<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(e => selector = e),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(SeedCapitalSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectSeedCapitalAcceptancePackages(DocumentPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<Expression<Func<DistributionPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Do<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(e => selector = e),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(SignatureSelectorData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectSignaturePackages(DocumentPackageQuery packageQuery, DocumentManagementService.PackageDtoQuery expected)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDTO = null;

                Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<Expression<Func<DistributionPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Do<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(e => selector = e),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                selector.Compile()(packageQuery)
                    .Should()
                    .BeEquivalentTo(expected);
            }

            [Theory]
            [MemberData(nameof(FilterData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_Filter(FilterData filterData)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                var filter = new Dictionary<string, List<string>>(){
                    {filterData.PropertyName, filterData.PropertyValues }
                };
                SortDTO sortDTO = null;

                List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>> filters = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<Expression<Func<DistributionPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Do<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(f => filters = f),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                IEnumerable<DocumentManagementService.PackageDtoQuery> filteredData = filterData.Data;
                foreach (Expression<Func<DocumentManagementService.PackageDtoQuery, bool>> filterExp in filters)
                {
                    filteredData = filteredData.Where(filterExp.Compile());
                }

                filteredData.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [InlineData(nameof(PackageDTO.LinkedType), false)]
            [InlineData(nameof(PackageDTO.LinkedType), true)]
            [InlineData(nameof(PackageDTO.Name), false)]
            [InlineData(nameof(PackageDTO.Name), true)]
            [InlineData(nameof(PackageDTO.PackageType), false)]
            [InlineData(nameof(PackageDTO.PackageType), true)]
            [InlineData(nameof(PackageDTO.Status), false)]
            [InlineData(nameof(PackageDTO.Status), true)]
            [InlineData(nameof(PackageDTO.TemplateDocumentCounts), false)]
            [InlineData(nameof(PackageDTO.TemplateDocumentCounts), true)]
            [InlineData(nameof(PackageDTO.TotalCompleted), false)]
            [InlineData(nameof(PackageDTO.TotalCompleted), true)]
            [InlineData(nameof(PackageDTO.TotalErrors), false)]
            [InlineData(nameof(PackageDTO.TotalErrors), true)]
            [InlineData(nameof(PackageDTO.TotalReleased), false)]
            [InlineData(nameof(PackageDTO.TotalReleased), true)]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_Sort(string propertyName, bool desc)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                Dictionary<string, List<string>> filter = null;
                var sortDTO = new SortDTO()
                {
                    SortColumn = propertyName.FormatCamelCase(),
                    SortDescending = desc
                };

                var data = new List<DocumentManagementService.PackageDtoQuery>()
                {
                    new DocumentManagementService.PackageDtoQuery(){Id = 1, EffectiveDate = DateTime.Now},
                    new DocumentManagementService.PackageDtoQuery(){Id = 2, EffectiveDate = DateTime.Now.AddDays(1)},
                    new DocumentManagementService.PackageDtoQuery(){Id = 3, EffectiveDate = DateTime.Now.AddDays(-1)},

                    new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedEquityHolders},
                    new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                    new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedGrants},
                    new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedPlans},
                    new DocumentManagementService.PackageDtoQuery(){Id = 8, LinkType = RecipientDynamicType.LinkedSecurities},
                    new DocumentManagementService.PackageDtoQuery(){Id = 9, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                    new DocumentManagementService.PackageDtoQuery(){Id = 10, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues},
                    new DocumentManagementService.PackageDtoQuery(){Id = 11, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues},
                    new DocumentManagementService.PackageDtoQuery(){Id = 12, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                    new DocumentManagementService.PackageDtoQuery(){Id = 13, LinkType = RecipientDynamicType.LinkedSecurities},
                    new DocumentManagementService.PackageDtoQuery(){Id = 14, LinkType = RecipientDynamicType.LinkedPlans},
                    new DocumentManagementService.PackageDtoQuery(){Id = 15, LinkType = RecipientDynamicType.LinkedGrants},
                    new DocumentManagementService.PackageDtoQuery(){Id = 16, LinkType = RecipientDynamicType.LinkedGrantPackageCodes},
                    new DocumentManagementService.PackageDtoQuery(){Id = 17, LinkType = RecipientDynamicType.LinkedEquityHolders},

                    new DocumentManagementService.PackageDtoQuery(){Id = 18, Name = "A12"},
                    new DocumentManagementService.PackageDtoQuery(){Id = 19, Name = "A13"},
                    new DocumentManagementService.PackageDtoQuery(){Id = 20, Name = "A11"},

                    new DocumentManagementService.PackageDtoQuery(){Id = 21, PackageType = PackageType.Distribution },
                    new DocumentManagementService.PackageDtoQuery(){Id = 22, PackageType = PackageType.ExerciseAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 23, PackageType = PackageType.GrantAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 24, PackageType = PackageType.SecurityCertificate },
                    new DocumentManagementService.PackageDtoQuery(){Id = 25, PackageType = PackageType.SeedCapitalAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 26, PackageType = PackageType.Signature },
                    new DocumentManagementService.PackageDtoQuery(){Id = 27, PackageType = PackageType.Signature },
                    new DocumentManagementService.PackageDtoQuery(){Id = 28, PackageType = PackageType.SeedCapitalAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 29, PackageType = PackageType.SecurityCertificate },
                    new DocumentManagementService.PackageDtoQuery(){Id = 30, PackageType = PackageType.GrantAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 31, PackageType = PackageType.ExerciseAcceptance },
                    new DocumentManagementService.PackageDtoQuery(){Id = 32, PackageType = PackageType.Distribution },

                    new DocumentManagementService.PackageDtoQuery(){Id = 33, Status = PackageStatus.PendingRelease },
                    new DocumentManagementService.PackageDtoQuery(){Id = 34, Status = PackageStatus.Released },
                    new DocumentManagementService.PackageDtoQuery(){Id = 35, Status = PackageStatus.Released },
                    new DocumentManagementService.PackageDtoQuery(){Id = 36, Status = PackageStatus.PendingRelease },

                    new DocumentManagementService.PackageDtoQuery(){Id = 37, TemplateDocumentCounts = 1},
                    new DocumentManagementService.PackageDtoQuery(){Id = 38, TemplateDocumentCounts = 3},
                    new DocumentManagementService.PackageDtoQuery(){Id = 39, TemplateDocumentCounts = 0},

                    new DocumentManagementService.PackageDtoQuery(){Id = 40, TotalCompleted = 1},
                    new DocumentManagementService.PackageDtoQuery(){Id = 41, TotalCompleted = 3},
                    new DocumentManagementService.PackageDtoQuery(){Id = 42, TotalCompleted = 0},

                    new DocumentManagementService.PackageDtoQuery(){Id = 43, TotalErrors = 1},
                    new DocumentManagementService.PackageDtoQuery(){Id = 44, TotalErrors = 3},
                    new DocumentManagementService.PackageDtoQuery(){Id = 45, TotalErrors = 0},

                    new DocumentManagementService.PackageDtoQuery(){Id = 46, TotalReleased = 1},
                    new DocumentManagementService.PackageDtoQuery(){Id = 47, TotalReleased = 3},
                    new DocumentManagementService.PackageDtoQuery(){Id = 48, TotalReleased = 0},
                }.AsQueryable();

                Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>> sorter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<Expression<Func<DistributionPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<Expression<Func<DocumentPackageQuery, DocumentManagementService.PackageDtoQuery>>>(),
                    Arg.Any<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>(s => sorter = s))
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filter, sortDTO);

                // Assert
                IQueryable<DocumentManagementService.PackageDtoQuery> sorted = sorter(data);
                if (sortDTO.SortColumn == nameof(PackageDTO.EffectiveDate).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.EffectiveDate);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.EffectiveDate);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.LinkedType).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.LinkType);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.LinkType);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.Name).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.Name);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.Name);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.PackageType).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.PackageType);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.PackageType);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.Status).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.Status);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.Status);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.TemplateDocumentCounts).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TemplateDocumentCounts);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TemplateDocumentCounts);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.TotalCompleted).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TotalCompleted);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TotalCompleted);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.TotalErrors).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TotalErrors);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TotalErrors);
                }
                else if (sortDTO.SortColumn == nameof(PackageDTO.TotalReleased).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TotalReleased);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TotalReleased);
                }
                else
                    throw new Exception("Column not tested");
            }
        }

        private static DocumentManagementService CreateUUT(IDocumentManagementRepository documentManagementRepository = null,
            IDistributionPackageCreateValidator distributionCreateValidator = null,
            IExerciseAcceptancePackageCreateValidator exerciseAcceptanceCreateValidator = null,
            IGrantAcceptancePackageCreateValidator grantAcceptanceCreateValidator = null,
            IGrantAcceptancePackageUpdateValidator grantAcceptanceUpdateValidator = null,
            ISecurityCertificatePackageCreateValidator securityCertificatePackageCreateValidator = null,
            IPackageDeleteValidator packageDeleteValidator = null,
            ISeedCapitalAcceptancePackageCreateValidator seedCapitalAcceptanceCreateValidator = null,
            ISignaturePackageCreateValidator signatureCreateValidator = null)
        {
            return new DocumentManagementService(documentManagementRepository, distributionCreateValidator, exerciseAcceptanceCreateValidator,
                grantAcceptanceCreateValidator, grantAcceptanceUpdateValidator, securityCertificatePackageCreateValidator,
                packageDeleteValidator, seedCapitalAcceptanceCreateValidator, signatureCreateValidator);
        }

        private static object[] GetDistributionDataSelector(DistributionPackageQuery packageQuery)
        {
            return new object[]
            {
                packageQuery,
                new DocumentManagementService.PackageDtoQuery()
                {
                    Description = packageQuery.Description,
                    EffectiveDate = packageQuery.EffectiveDate,
                    Id = packageQuery.Id,
                    LastModDateTime = packageQuery.LastModDateTime,
                    LastModUserId = packageQuery.LastModUserId,
                    LinkType = packageQuery.DynamicRecipients.Any() ? packageQuery.DynamicRecipients.First().DynamicType : (RecipientDynamicType?)null,
                    Name = packageQuery.Name,
                    PackageType = PackageType.Distribution,
                    Status = packageQuery.EffectiveDate > DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released,
                    TemplateDocumentCounts = packageQuery.TemplateDocuments.Count(),
                    TotalCompleted = packageQuery.Envelopes.Count(e => e.Status == EnvelopeStatus.Completed),
                    TotalErrors = packageQuery.Envelopes.Count(e => e.Status == EnvelopeStatus.Error),
                    TotalReleased = packageQuery.Envelopes.Count(e => e.Status != EnvelopeStatus.Processing && e.Status  != EnvelopeStatus.Voided),
                    CompanyId = (int)packageQuery.CompanyId,
                    NonVoided =packageQuery.Envelopes.Count(e => e.Status != EnvelopeStatus.Voided)
                }
            };
        }
        private static object[] GetDocumentPackageDataSelector(DocumentPackageQuery packageQuery, PackageType packageType)
        {
            return new object[]
            {
                packageQuery,
                new DocumentManagementService.PackageDtoQuery()
                {
                    Description = packageQuery.Description,
                    EffectiveDate = null,
                    Id = packageQuery.Id,
                    LastModDateTime = packageQuery.LastModDateTime,
                    LastModUserId = packageQuery.LastModUserId,
                    LinkType = packageQuery.DynamicRecipients.Any() ? packageQuery.DynamicRecipients.First().DynamicType : (RecipientDynamicType?)null,
                    Name = packageQuery.Name,
                    PackageType = packageType,
                    Status = packageQuery.Envelopes.Any(e => e.Status != EnvelopeStatus.Voided && e.Status != EnvelopeStatus.Processing) ? PackageStatus.Released : PackageStatus.PendingRelease,
                    TemplateDocumentCounts = packageQuery.TemplateDocuments.Count(),
                    TotalCompleted = packageQuery.Envelopes.Count(e => e.Status == EnvelopeStatus.Completed),
                    TotalErrors = packageQuery.Envelopes.Count(e => e.Status == EnvelopeStatus.Error),
                    TotalReleased = packageQuery.Envelopes.Count(e => e.Status != EnvelopeStatus.Processing && e.Status  != EnvelopeStatus.Voided),
                    CompanyId = (int)packageQuery.CompanyId,
                    NonVoided =packageQuery.Envelopes.Count(e => e.Status != EnvelopeStatus.Voided)
                }
            };
        }
        private static string SerializeDateTime(DateTime dateTime)
        {
            return JsonConvert.DeserializeObject<string>(JsonConvert.SerializeObject(dateTime));
        }

        internal class FilterData : IXunitSerializable
        {
            public string TestName { get; set; }
            public string PropertyName { get; set; }
            public List<string> PropertyValues { get; set; }
            public List<DocumentManagementService.PackageDtoQuery> Data { get; set; }
            public List<DocumentManagementService.PackageDtoQuery> Expected { get; set; }

            public void Deserialize(IXunitSerializationInfo info)
            {
                this.TestName = info.GetValue<string>(nameof(TestName));
                this.PropertyName = info.GetValue<string>(nameof(PropertyName));
                this.PropertyValues = JsonConvert.DeserializeObject<List<string>>(info.GetValue<string>(nameof(PropertyValues)));
                this.Data = JsonConvert.DeserializeObject<List<DocumentManagementService.PackageDtoQuery>>(info.GetValue<string>(nameof(Data)));
                this.Expected = JsonConvert.DeserializeObject<List<DocumentManagementService.PackageDtoQuery>>(info.GetValue<string>(nameof(Expected)));
            }

            public void Serialize(IXunitSerializationInfo info)
            {
                info.AddValue(nameof(TestName), this.TestName);
                info.AddValue(nameof(PropertyName), this.PropertyName);
                info.AddValue(nameof(PropertyValues), JsonConvert.SerializeObject(this.PropertyValues));
                info.AddValue(nameof(Data), JsonConvert.SerializeObject(this.Data));
                info.AddValue(nameof(Expected), JsonConvert.SerializeObject(this.Expected));
            }

            public override string ToString()
            {
                return this.TestName;
            }
        }
    }
}
