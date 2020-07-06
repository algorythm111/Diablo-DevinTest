using AutoMapper.Mappers;
using Certent.EM.DocumentManagement.Abstractions;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Envelopes.Validation.Interfaces;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Services;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using FluentAssertions;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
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
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    EffectiveDate = DateTime.Now.AddDays(1),
                    Id = 5,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 20,
                    Name = "The name 1",
                    PublicToParticipantPortal = false,
                    CompanyId = 10
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    EffectiveDate = DateTime.Now.AddDays(-1),
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    PublicToParticipantPortal = true
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    EffectiveDate = null,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    PublicToParticipantPortal = true
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    EffectiveDate = null,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    PublicToParticipantPortal = true,
                    LinkedType = RecipientDynamicType.LinkedDistributionGroups,
                    TotalCompleted = 20,
                    TotalEnvelopes = 80,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    EffectiveDate = null,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    PublicToParticipantPortal = true,
                    LinkedType = RecipientDynamicType.LinkedEquityHolders,
                    TotalCompleted = 0,
                    TotalEnvelopes = 60,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
                });

                yield return GetDistributionDataSelector(new DistributionPackageQuery()
                {
                    Description = "The description 2",
                    EffectiveDate = null,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    PublicToParticipantPortal = true,
                    LinkedType = RecipientDynamicType.LinkedGrantPackageCodes,
                    TotalCompleted = 0,
                    TotalEnvelopes = 70,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Effective Date 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.EffectiveDate).FormatCamelCase(),  new List<string>(){SerializeDateTime( now.AddDays(-1)), ""}}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Effective Date 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.EffectiveDate).FormatCamelCase(), new List<string>(){"", SerializeDateTime( now.AddDays(1))}}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Effective Date 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.EffectiveDate).FormatCamelCase(), new List<string>(){ SerializeDateTime(now.AddDays(-1)), SerializeDateTime(now.AddDays(1))}}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedEquityHolders.ToString() }}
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
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedGrantPackageCodes.ToString() }}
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
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedGrants.ToString() }}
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
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, LinkType = RecipientDynamicType.LinkedGrants},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 4",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedPlans.ToString() }}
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
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, LinkType = RecipientDynamicType.LinkedPlans},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 5",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedSecurities.ToString() }}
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
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, LinkType = RecipientDynamicType.LinkedSecurities},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 6",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedSecurityIssues.ToString() }}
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
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, LinkType = RecipientDynamicType.LinkedSecurityIssues},
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 7",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){RecipientDynamicType.LinkedSeedCapitalIssues.ToString() }}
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
                            new DocumentManagementService.PackageDtoQuery(){Id = 7, LinkType = RecipientDynamicType.LinkedSeedCapitalIssues}
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 8",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){
                            RecipientDynamicType.LinkedEquityHolders.ToString(),
                            RecipientDynamicType.LinkedGrants.ToString(),
                            RecipientDynamicType.LinkedSecurities.ToString(),
                            RecipientDynamicType.LinkedSeedCapitalIssues.ToString()
                        }}},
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Linked Type 9",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.LinkedType).FormatCamelCase(), new List<string>(){
                            RecipientDynamicType.LinkedGrantPackageCodes.ToString(),
                            RecipientDynamicType.LinkedPlans.ToString(),
                            RecipientDynamicType.LinkedSecurityIssues.ToString(),
                        }}},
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Name 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Name).FormatCamelCase(), new List<string>(){"aname" }}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Name 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Name).FormatCamelCase(), new List<string>(){"ANAME" }}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Name 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Name).FormatCamelCase(), new List<string>(){"AnamE" }}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.Distribution.ToString() }}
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
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.ExerciseAcceptance.ToString() }}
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
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.GrantAcceptance.ToString() }}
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
                            new DocumentManagementService.PackageDtoQuery(){Id = 3, PackageType = PackageType.GrantAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 4",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.SecurityCertificate.ToString() }}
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
                            new DocumentManagementService.PackageDtoQuery(){Id = 4, PackageType = PackageType.SecurityCertificate },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 5",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.SeedCapitalAcceptance.ToString() }}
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
                            new DocumentManagementService.PackageDtoQuery(){Id = 5, PackageType = PackageType.SeedCapitalAcceptance },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 6",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){PackageType.Signature.ToString() }}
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
                            new DocumentManagementService.PackageDtoQuery(){Id = 6, PackageType = PackageType.Signature },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 7",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){
                            PackageType.Distribution.ToString(),
                            PackageType.GrantAcceptance.ToString(),
                            PackageType.SeedCapitalAcceptance.ToString()
                        }}},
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Package Type 8",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.PackageType).FormatCamelCase(), new List<string>(){
                            PackageType.ExerciseAcceptance.ToString(),
                            PackageType.SecurityCertificate.ToString(),
                            PackageType.Signature.ToString()
                        }}},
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Status 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Status).FormatCamelCase(), new List<string>(){
                            PackageStatus.PendingRelease.ToString()
                        }}                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Status 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Status).FormatCamelCase(),  new List<string>(){
                            PackageStatus.Released.ToString()
                        }}},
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "Status 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.Status).FormatCamelCase(), new List<string>(){PackageStatus.PendingRelease.ToString(),PackageStatus.Released.ToString()}}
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalCompleted 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalCompleted).FormatCamelCase(), new List<string>(){"2"}}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalCompleted 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalCompleted).FormatCamelCase(), new List<string>(){"a"}}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalErrors 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalErrors).FormatCamelCase(), new List<string>(){"2"}}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalErrors 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalErrors).FormatCamelCase(), new List<string>(){"3"}}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalReleased 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalReleased).FormatCamelCase(),  new List<string>(){"2"}}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TotalReleased 2",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalReleased).FormatCamelCase(), new List<string>(){"3"}}
                        },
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
                    new FilterData<DocumentManagementService.PackageDtoQuery>()
                    {
                        TestName = "TemplateDocumentCounts 3",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(PackageDTO.TotalReleased).FormatCamelCase(),  new List<string>(){"a"}}
                        },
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
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    Id = 5,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 20,
                    Name = "The name 1",
                    CompanyId = 10
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    LinkedType = RecipientDynamicType.LinkedCompanyContacts,
                    TotalCompleted = 20,
                    TotalEnvelopes = 170,
                    TotalErrors = 40,
                    TotalReleased = 50,
                    TotalVoided = 60,
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    LinkedType = RecipientDynamicType.LinkedDistributionGroups,
                    TotalCompleted = 20,
                    TotalEnvelopes = 80,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    LinkedType = RecipientDynamicType.LinkedEquityHolders,
                    TotalCompleted = 0,
                    TotalEnvelopes = 60,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
                }, packageType);

                yield return GetDocumentPackageDataSelector(new DocumentPackageQuery()
                {
                    Description = "The description 2",
                    Id = 6,
                    LastModDateTime = DateTime.Now.AddMinutes(-1),
                    LastModUserId = 21,
                    Name = "The name 2",
                    CompanyId = 11,
                    LinkedType = RecipientDynamicType.LinkedGrantPackageCodes,
                    TotalCompleted = 0,
                    TotalEnvelopes = 70,
                    TotalErrors = 0,
                    TotalReleased = 0,
                    TotalVoided = 60,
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
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.DistSelector),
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
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.ExerciseSelector),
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
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.GrantSelector),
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
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.SecurityCertificateSelector),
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
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.SeedCapitalSelector),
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
                    Arg.Do<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(q => selector = q.SignatureSelector),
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
            internal void Should_Filter(FilterData<DocumentManagementService.PackageDtoQuery> filterData)
            {
                // Arrange
                int companyId = 0;
                int pageSize = 0;
                int page = 1;
                SortDTO sortDTO = null;

                List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>> filters = null;
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackages(companyId, pageSize, page,
                    Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(),
                    Arg.Do<List<Expression<Func<DocumentManagementService.PackageDtoQuery, bool>>>>(f => filters = f),
                    Arg.Any<Func<IQueryable<DocumentManagementService.PackageDtoQuery>, IQueryable<DocumentManagementService.PackageDtoQuery>>>())
                .Returns((0, new List<DocumentManagementService.PackageDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<PackageDTO> pageData, int filterCount) = uut.GetPackages(companyId, pageSize, page, filterData.Filter, sortDTO);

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
                    Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>(),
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

        public class GetLinkedEquityHoldersEnvelopes
        {
            public static IEnumerable<object[]> FilterToInvalidRecipientsData()
            {
                yield return new object[]
                {
                    new List<DocumentManagementService.RecipientQuery>(){ new DocumentManagementService.RecipientQuery() {AuthType = RecipientAuth.EmailTwoFactor, Cell = "The Phone", Email = "The email"} },
                    new List<DocumentManagementService.RecipientQuery>(){ }
                };
                yield return new object[]
                {
                    new List<DocumentManagementService.RecipientQuery>(){ new DocumentManagementService.RecipientQuery() {AuthType = RecipientAuth.EmailTwoFactor, Cell = "The Phone", Email = ""} },
                    new List<DocumentManagementService.RecipientQuery>(){ new DocumentManagementService.RecipientQuery() {AuthType = RecipientAuth.EmailTwoFactor, Cell = "The Phone", Email = ""}  }
                };
                yield return new object[]
                {
                    new List<DocumentManagementService.RecipientQuery>(){ new DocumentManagementService.RecipientQuery() {AuthType = RecipientAuth.SmsTwoFactor, Cell = "", Email = "The Email"} },
                    new List<DocumentManagementService.RecipientQuery>(){ new DocumentManagementService.RecipientQuery() {AuthType = RecipientAuth.SmsTwoFactor, Cell = "", Email = "The Email"}  }
                };
            }

            public static IEnumerable<object[]> SelectLinkedEquityHolderData()
            {
                DateTime now = DateTime.Now;
                int id = 0;
                yield return SelectInternal(
                    new DocumentManagementService.PackageDtoQuery() { PackageType = PackageType.Distribution, EffectiveDate = now.AddDays(1) },
                    new List<DocumentManagementService.RecipientQuery>() { },
                    new LinkedEquityHolderRecipientQuery()
                    {
                        AuthType = RecipientAuth.EmailTwoFactor,
                        EnvelopeStatus = null,
                        EnvelopeStatusLastModDateTime = null,
                        EquityHolder = new EquityHolderQuery()
                        {
                            Department = "the dep",
                            Email = "the email",
                            EquityHolderCode = "the code",
                            EquityHolderStatus = "the status",
                            ExperienceGroup = "the group",
                            FirstName = "the firstName",
                            HireDate = now.AddYears(-1),
                            HomeCellPhone = "the phone",
                            Id = 5,
                            JobTitle = "the job",
                            LastName = "the lastName",
                            MiddleName = "the middleName",
                            RelationshipToCompany = "the relationship",
                            Subsidiary = "the sub",
                            TerminationDate = now.AddYears(1)
                        },
                        LinkType = RecipientLinkType.EquityHolder
                    },
                    EnvelopeStatus.Pending,
                    null
                );
                yield return SelectInternal(
                    new DocumentManagementService.PackageDtoQuery() { PackageType = PackageType.Distribution, EffectiveDate = now.AddDays(-1) },
                    new List<DocumentManagementService.RecipientQuery>() { },
                    new LinkedEquityHolderRecipientQuery()
                    {
                        AuthType = RecipientAuth.EmailTwoFactor,
                        EnvelopeStatus = null,
                        EnvelopeStatusLastModDateTime = null,
                        EquityHolder = new EquityHolderQuery()
                        {
                            Department = "the dep",
                            Email = "the email",
                            EquityHolderCode = "the code",
                            EquityHolderStatus = "the status",
                            ExperienceGroup = "the group",
                            FirstName = "the firstName",
                            HireDate = now.AddYears(-1),
                            HomeCellPhone = "the phone",
                            Id = 5,
                            JobTitle = "the job",
                            LastName = "the lastName",
                            MiddleName = "the middleName",
                            RelationshipToCompany = "the relationship",
                            Subsidiary = "the sub",
                            TerminationDate = now.AddYears(1)
                        },
                        LinkType = RecipientLinkType.EquityHolder
                    },
                    EnvelopeStatus.Released,
                    now.AddDays(-1)
                );
                yield return SelectInternal(
                    new DocumentManagementService.PackageDtoQuery() { PackageType = PackageType.Distribution, EffectiveDate = now.AddDays(1) },
                    // That this list contains entries should flag that there are invalid static recipients
                    new List<DocumentManagementService.RecipientQuery>() { new DocumentManagementService.RecipientQuery() },
                    new LinkedEquityHolderRecipientQuery()
                    {
                        AuthType = RecipientAuth.EmailTwoFactor,
                        EnvelopeStatus = null,
                        EnvelopeStatusLastModDateTime = null,
                        EquityHolder = new EquityHolderQuery()
                        {
                            Department = "the dep",
                            Email = "the email",
                            EquityHolderCode = "the code",
                            EquityHolderStatus = "the status",
                            ExperienceGroup = "the group",
                            FirstName = "the firstName",
                            HireDate = now.AddYears(-1),
                            HomeCellPhone = "the phone",
                            Id = 5,
                            JobTitle = "the job",
                            LastName = "the lastName",
                            MiddleName = "the middleName",
                            RelationshipToCompany = "the relationship",
                            Subsidiary = "the sub",
                            TerminationDate = now.AddYears(1)
                        },
                        LinkType = RecipientLinkType.EquityHolder
                    },
                    EnvelopeStatus.Pending,
                    null
                );
                yield return SelectInternal(
                    new DocumentManagementService.PackageDtoQuery() { PackageType = PackageType.Distribution, EffectiveDate = now.AddDays(1) },
                    // That this list contains entries should flag that there are invalid static recipients
                    new List<DocumentManagementService.RecipientQuery>() { new DocumentManagementService.RecipientQuery() },
                    new LinkedEquityHolderRecipientQuery()
                    {
                        AuthType = RecipientAuth.EmailTwoFactor,
                        EnvelopeStatus = null,
                        EnvelopeStatusLastModDateTime = null,
                        EquityHolder = new EquityHolderQuery()
                        {
                            Department = "the dep",
                            Email = "",
                            EquityHolderCode = "the code",
                            EquityHolderStatus = "the status",
                            ExperienceGroup = "the group",
                            FirstName = "the firstName",
                            HireDate = now.AddYears(-1),
                            HomeCellPhone = "the phone",
                            Id = 5,
                            JobTitle = "the job",
                            LastName = "the lastName",
                            MiddleName = "the middleName",
                            RelationshipToCompany = "the relationship",
                            Subsidiary = "the sub",
                            TerminationDate = now.AddYears(1)
                        },
                        LinkType = RecipientLinkType.EquityHolder
                    },
                    EnvelopeStatus.Pending,
                    null
                );
                yield return SelectInternal(
                    new DocumentManagementService.PackageDtoQuery() { PackageType = PackageType.Distribution, EffectiveDate = now.AddDays(1) },
                    // That this list contains entries should flag that there are invalid static recipients
                    new List<DocumentManagementService.RecipientQuery>() { new DocumentManagementService.RecipientQuery() },
                    new LinkedEquityHolderRecipientQuery()
                    {
                        AuthType = RecipientAuth.SmsTwoFactor,
                        EnvelopeStatus = null,
                        EnvelopeStatusLastModDateTime = null,
                        EquityHolder = new EquityHolderQuery()
                        {
                            Department = "the dep",
                            Email = "the email",
                            EquityHolderCode = "the code",
                            EquityHolderStatus = "the status",
                            ExperienceGroup = "the group",
                            FirstName = "the firstName",
                            HireDate = now.AddYears(-1),
                            HomeCellPhone = "",
                            Id = 5,
                            JobTitle = "the job",
                            LastName = "the lastName",
                            MiddleName = "the middleName",
                            RelationshipToCompany = "the relationship",
                            Subsidiary = "the sub",
                            TerminationDate = now.AddYears(1)
                        },
                        LinkType = RecipientLinkType.EquityHolder
                    },
                    EnvelopeStatus.Pending,
                    null
                );

                foreach (PackageType packageType in Enum.GetValues(typeof(PackageType)).OfType<PackageType>().Where(pt => pt != PackageType.Distribution))
                {
                    yield return SelectInternal(
                        new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                        new List<DocumentManagementService.RecipientQuery>() { },
                        new LinkedEquityHolderRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            EnvelopeStatus = null,
                            EnvelopeStatusLastModDateTime = null,
                            EquityHolder = new EquityHolderQuery()
                            {
                                Department = "the dep",
                                Email = "the email",
                                EquityHolderCode = "the code",
                                EquityHolderStatus = "the status",
                                ExperienceGroup = "the group",
                                FirstName = "the firstName",
                                HireDate = now.AddYears(-1),
                                HomeCellPhone = "the phone",
                                Id = 5,
                                JobTitle = "the job",
                                LastName = "the lastName",
                                MiddleName = "the middleName",
                                RelationshipToCompany = "the relationship",
                                Subsidiary = "the sub",
                                TerminationDate = now.AddYears(1)
                            },
                            LinkType = RecipientLinkType.EquityHolder
                        },
                        EnvelopeStatus.Pending,
                        null
                    );
                    foreach (EnvelopeStatus envelopeType in Enum.GetValues(typeof(EnvelopeStatus)).OfType<EnvelopeStatus>())
                    {
                        yield return SelectInternal(
                            new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                            new List<DocumentManagementService.RecipientQuery>() { },
                            new LinkedEquityHolderRecipientQuery()
                            {
                                AuthType = RecipientAuth.EmailTwoFactor,
                                EnvelopeStatus = envelopeType,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                EquityHolder = new EquityHolderQuery()
                                {
                                    Department = "the dep",
                                    Email = "the email",
                                    EquityHolderCode = "the code",
                                    EquityHolderStatus = "the status",
                                    ExperienceGroup = "the group",
                                    FirstName = "the firstName",
                                    HireDate = now.AddYears(-1),
                                    HomeCellPhone = "the phone",
                                    Id = 5,
                                    JobTitle = "the job",
                                    LastName = "the lastName",
                                    MiddleName = "the middleName",
                                    RelationshipToCompany = "the relationship",
                                    Subsidiary = "the sub",
                                    TerminationDate = now.AddYears(1)
                                },
                                LinkType = RecipientLinkType.EquityHolder
                            },
                            envelopeType,
                            now.AddDays(-2)
                        );
                        yield return SelectInternal(
                            new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                            new List<DocumentManagementService.RecipientQuery>() { new DocumentManagementService.RecipientQuery() },
                            new LinkedEquityHolderRecipientQuery()
                            {
                                AuthType = RecipientAuth.EmailTwoFactor,
                                EnvelopeStatus = envelopeType,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                EquityHolder = new EquityHolderQuery()
                                {
                                    Department = "the dep",
                                    Email = "the email",
                                    EquityHolderCode = "the code",
                                    EquityHolderStatus = "the status",
                                    ExperienceGroup = "the group",
                                    FirstName = "the firstName",
                                    HireDate = now.AddYears(-1),
                                    HomeCellPhone = "the phone",
                                    Id = 5,
                                    JobTitle = "the job",
                                    LastName = "the lastName",
                                    MiddleName = "the middleName",
                                    RelationshipToCompany = "the relationship",
                                    Subsidiary = "the sub",
                                    TerminationDate = now.AddYears(1)
                                },
                                LinkType = RecipientLinkType.EquityHolder
                            },
                            envelopeType,
                            now.AddDays(-2)
                        );
                        yield return SelectInternal(
                            new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                            new List<DocumentManagementService.RecipientQuery>() { },
                            new LinkedEquityHolderRecipientQuery()
                            {
                                AuthType = RecipientAuth.EmailTwoFactor,
                                EnvelopeStatus = envelopeType,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                EquityHolder = new EquityHolderQuery()
                                {
                                    Department = "the dep",
                                    Email = "",
                                    EquityHolderCode = "the code",
                                    EquityHolderStatus = "the status",
                                    ExperienceGroup = "the group",
                                    FirstName = "the firstName",
                                    HireDate = now.AddYears(-1),
                                    HomeCellPhone = "the phone",
                                    Id = 5,
                                    JobTitle = "the job",
                                    LastName = "the lastName",
                                    MiddleName = "the middleName",
                                    RelationshipToCompany = "the relationship",
                                    Subsidiary = "the sub",
                                    TerminationDate = now.AddYears(1)
                                },
                                LinkType = RecipientLinkType.EquityHolder
                            },
                            envelopeType,
                            now.AddDays(-2)
                        );
                        yield return SelectInternal(
                            new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                            new List<DocumentManagementService.RecipientQuery>() { },
                            new LinkedEquityHolderRecipientQuery()
                            {
                                AuthType = RecipientAuth.SmsTwoFactor,
                                EnvelopeStatus = envelopeType,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                EquityHolder = new EquityHolderQuery()
                                {
                                    Department = "the dep",
                                    Email = "the email",
                                    EquityHolderCode = "the code",
                                    EquityHolderStatus = "the status",
                                    ExperienceGroup = "the group",
                                    FirstName = "the firstName",
                                    HireDate = now.AddYears(-1),
                                    HomeCellPhone = "",
                                    Id = 5,
                                    JobTitle = "the job",
                                    LastName = "the lastName",
                                    MiddleName = "the middleName",
                                    RelationshipToCompany = "the relationship",
                                    Subsidiary = "the sub",
                                    TerminationDate = now.AddYears(1)
                                },
                                LinkType = RecipientLinkType.EquityHolder
                            },
                            envelopeType,
                            now.AddDays(-2)
                        );
                    }

                    yield return SelectInternal(
                        new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                        new List<DocumentManagementService.RecipientQuery>() { },
                        new LinkedEquityHolderRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            EnvelopeStatus = null,
                            EnvelopeStatusLastModDateTime = null,
                            EquityHolder = new EquityHolderQuery()
                            {
                                Department = "the dep",
                                Email = "",
                                EquityHolderCode = "the code",
                                EquityHolderStatus = "the status",
                                ExperienceGroup = "the group",
                                FirstName = "the firstName",
                                HireDate = now.AddYears(-1),
                                HomeCellPhone = "the phone",
                                Id = 5,
                                JobTitle = "the job",
                                LastName = "the lastName",
                                MiddleName = "the middleName",
                                RelationshipToCompany = "the relationship",
                                Subsidiary = "the sub",
                                TerminationDate = now.AddYears(1)
                            },
                            LinkType = RecipientLinkType.EquityHolder
                        },
                        EnvelopeStatus.Invalid,
                        null
                    );
                    yield return SelectInternal(
                        new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                        new List<DocumentManagementService.RecipientQuery>() { },
                        new LinkedEquityHolderRecipientQuery()
                        {
                            AuthType = RecipientAuth.SmsTwoFactor,
                            EnvelopeStatus = null,
                            EnvelopeStatusLastModDateTime = null,
                            EquityHolder = new EquityHolderQuery()
                            {
                                Department = "the dep",
                                Email = "the email",
                                EquityHolderCode = "the code",
                                EquityHolderStatus = "the status",
                                ExperienceGroup = "the group",
                                FirstName = "the firstName",
                                HireDate = now.AddYears(-1),
                                HomeCellPhone = "",
                                Id = 5,
                                JobTitle = "the job",
                                LastName = "the lastName",
                                MiddleName = "the middleName",
                                RelationshipToCompany = "the relationship",
                                Subsidiary = "the sub",
                                TerminationDate = now.AddYears(1)
                            },
                            LinkType = RecipientLinkType.EquityHolder
                        },
                        EnvelopeStatus.Invalid,
                        null);
                }

                object[] SelectInternal(DocumentManagementService.PackageDtoQuery package,
                    List<DocumentManagementService.RecipientQuery> recipients,
                    LinkedEquityHolderRecipientQuery equityHolderRecipientQuery,
                    EnvelopeStatus envelopeStatus,
                    DateTime? statusDateTime)
                {
                    return new object[]
                    {
                        new SelectLinkedEnvelopeDataSerializable<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            TestName = nameof(SelectLinkedEquityHolderData) + " " + (++id),
                            PackageDtoQuery = package,
                            Recipients =  recipients,
                            Data = equityHolderRecipientQuery,
                            Expected= new DocumentManagementService.LinkedEquityHolderDtoQuery()
                            {
                                Department = equityHolderRecipientQuery.EquityHolder.Department,
                                Email = equityHolderRecipientQuery.EquityHolder.Email,
                                EquityHolderCode = equityHolderRecipientQuery.EquityHolder.EquityHolderCode,
                                EquityHolderStatus = equityHolderRecipientQuery.EquityHolder.EquityHolderStatus,
                                ExperienceGroup = equityHolderRecipientQuery.EquityHolder.ExperienceGroup,
                                FirstName = equityHolderRecipientQuery.EquityHolder.FirstName,
                                HireDate = equityHolderRecipientQuery.EquityHolder.HireDate,
                                HomeCellPhone = equityHolderRecipientQuery.EquityHolder.HomeCellPhone,
                                EquityHolderId = equityHolderRecipientQuery.EquityHolder.Id,
                                JobTitle = equityHolderRecipientQuery.EquityHolder.JobTitle,
                                LastName = equityHolderRecipientQuery.EquityHolder.LastName,
                                MiddleName = equityHolderRecipientQuery.EquityHolder.MiddleName,
                                RelationshipToCompany = equityHolderRecipientQuery.EquityHolder.RelationshipToCompany,
                                Status = envelopeStatus,
                                StatusDate = statusDateTime,
                                Subsidiary = equityHolderRecipientQuery.EquityHolder.Subsidiary,
                                TerminationDate = equityHolderRecipientQuery.EquityHolder.TerminationDate
                            }
                        }
                    };
                }
            }

            public static IEnumerable<object[]> FilterLinkedEquityHolderData()
            {
                DateTime now = DateTime.Now;
                int id = 0;
                yield return EnumFilter(nameof(LinkedEquityHolderEnvelopeDTO.Department), (q, v) => q.Department = v);
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc" } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "the Abc thing", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "the Abc thing", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "", MiddleName = "the Abc thing"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "nomatch", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "nomatch", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "", MiddleName = "nomatch"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "the Abc thing", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "the Abc thing", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "", MiddleName = "the Abc thing"},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc, efg" } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "match aBc", FirstName = "eFg match", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "match aBc", MiddleName = "eFg match"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "no match abc", FirstName = "", MiddleName = "efg no match"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "abc no match", FirstName = "efg match", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "match abc", MiddleName = "no match efg"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "match aBc", FirstName = "eFg match", MiddleName = ""},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "", FirstName = "match aBc", MiddleName = "eFg match"},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc, efg, hij" } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "match aBc", FirstName = "no match efg ", MiddleName = "hij match"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "no match ac", FirstName = "efg", MiddleName = "hij no match"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "no match abc", FirstName = "efg", MiddleName = "hi no match"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"},
                        }
                    }
                };

                yield return SimpleFilter(nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode), (dto, v) => dto.EquityHolderCode = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(),
                                new List<string>(){ EquityHolderStatus.Active.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "L"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                        }

                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(),
                                new List<string>(){ EquityHolderStatus.LeaveOfAbsence.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "L"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "L"},
                        }

                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(),
                                new List<string>(){ EquityHolderStatus.Terminated.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "L"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        }

                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(),
                                new List<string>(){ EquityHolderStatus.Transferred.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "L"},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                        }

                    }
                };

                yield return EnumFilter(nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup), (dto, v) => dto.ExperienceGroup = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>(){ SerializeDateTime( now.AddDays(-1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>(){ null, SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(-2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now },
                        }
                    }
                };

                yield return EnumFilter(nameof(LinkedEquityHolderEnvelopeDTO.JobTitle), (dto, v) => dto.JobTitle = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(),
                                new List<string>() { EquityHolderRelationship.Employee.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="E" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="N" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="S" },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="E" },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(),
                                new List<string>() { EquityHolderRelationship.NonEmployee.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="E" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="N" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="S" },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="N" },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(),
                                new List<string>() { EquityHolderRelationship.Shareholder.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="E" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="N" },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="S" },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany="S" },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Declined },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Error},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Pending },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Processing },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Released },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Voided },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Completed },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString(), EnvelopeStatus.Voided.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Declined },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Error},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Pending },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Processing },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Released },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Voided },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Voided },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>(){ SerializeDateTime( now.AddDays(-1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(2) },
                        }
                        }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>(){ null, SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(-2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now },
                        }
                    }
                };

                yield return EnumFilter(nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary), (dto, v) => dto.Subsidiary = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>(){ SerializeDateTime( now.AddDays(-1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>(){ null, SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(-2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now },
                        }
                    }
                };

                object[] SimpleFilter(string propertyName, Action<DocumentManagementService.LinkedEquityHolderDtoQuery, string> propSetter)
                {
                    var match = new DocumentManagementService.LinkedEquityHolderDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedEquityHolderDtoQuery();
                    propSetter(match, "the Abc thing");
                    propSetter(noMatch, "noMatch");
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "abc" } } },
                            Data =  new List<DocumentManagementService.LinkedEquityHolderDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>(){match}
                        }
                    };
                }

                object[] EnumFilter(string propertyName, Action<DocumentManagementService.LinkedEquityHolderDtoQuery, string> propSetter)
                {
                    var match = new DocumentManagementService.LinkedEquityHolderDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedEquityHolderDtoQuery();
                    propSetter(match, "the Abc thing");
                    propSetter(noMatch, "noMatch");
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedEquityHolderData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "the Abc thing" } } },
                            Data = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedEquityHolderDtoQuery>(){match}
                        }
                    };
                }
            }

            public static IEnumerable<object[]> SortLinkedEquityHolderData()
            {
                DateTime now = DateTime.Now;
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Department = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderCode = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "T"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "R"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){EquityHolderStatus = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){ExperienceGroup = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(1)},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){HireDate = now.AddDays(-1)},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){JobTitle = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "E"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "S"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "N"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "E"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "N"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "S"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "E"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "S"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "N"},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "S"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "N"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){RelationshipToCompany = "E"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status =  EnvelopeStatus.Completed},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Status).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Status = EnvelopeStatus.Invalid},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(1)},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.StatusDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){StatusDate = now.AddDays(-1)},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "A"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "C"}
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "C"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "B"},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){Subsidiary = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(1)},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now},
                    },
                    new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()
                    {
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now},
                        new DocumentManagementService.LinkedEquityHolderDtoQuery(){TerminationDate = now.AddDays(-1)},
                    },
                };
            }

            public static IEnumerable<object[]> MapQueryToDTOData()
            {
                yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedEquityHolderDtoQuery()
                {
                    Department = "abc",
                    Email = "the email",
                    EquityHolderCode = "the code",
                    EquityHolderStatus = "T",
                    ExperienceGroup = "the experience group",
                    FirstName = "the first name",
                    HireDate = DateTime.Now.AddDays(-2),
                    HomeCellPhone = "the phone",
                    EquityHolderId = 5,
                    JobTitle = "the job",
                    LastName = "the last name",
                    MiddleName = "the middle name",
                    RelationshipToCompany = "E",
                    Status = EnvelopeStatus.Completed,
                    StatusDate = DateTime.Now.AddDays(-10),
                    Subsidiary = "the sub",
                    TerminationDate = DateTime.Now.AddDays(10)
                }, EquityHolderStatus.Terminated, EquityHolderRelationship.Employee);

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedEquityHolderDtoQuery linkedEquityHolderDtoQuery,
                    EquityHolderStatus equityHolderStatus,
                    EquityHolderRelationship equityHolderRelationship)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedEquityHolderDtoQuery>(){ linkedEquityHolderDtoQuery },
                        new List<LinkedEquityHolderEnvelopeDTO>()
                        {
                            new LinkedEquityHolderEnvelopeDTO()
                            {
                                Department = linkedEquityHolderDtoQuery.Department,
                                DisplayName = $"{linkedEquityHolderDtoQuery.LastName}, {linkedEquityHolderDtoQuery.FirstName} {linkedEquityHolderDtoQuery.MiddleName}",
                                EquityHolderCode  = linkedEquityHolderDtoQuery.EquityHolderCode,
                                EquityHolderId = linkedEquityHolderDtoQuery.EquityHolderId,
                                EquityHolderStatus =equityHolderStatus.ToString(),
                                ExperienceGroup = linkedEquityHolderDtoQuery.ExperienceGroup,
                                FirstName = linkedEquityHolderDtoQuery.FirstName,
                                HireDate = linkedEquityHolderDtoQuery.HireDate,
                                JobTitle = linkedEquityHolderDtoQuery.JobTitle,
                                LastName = linkedEquityHolderDtoQuery.LastName,
                                MiddleName = linkedEquityHolderDtoQuery.MiddleName,
                                RelationshipToCompany = equityHolderRelationship.ToString(),
                                Status =  linkedEquityHolderDtoQuery.Status.ToString(),
                                StatusDate = linkedEquityHolderDtoQuery.StatusDate,
                                Subsidiary = linkedEquityHolderDtoQuery.Subsidiary,
                                TerminationDate = linkedEquityHolderDtoQuery.TerminationDate
                            }
                        }
                    };
                }
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            public void Should_SelectRecipientInfo()
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                var eqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the eqh email",
                        HomeCellPhone = "the eqh phone"
                    }
                };
                var ccEqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.SmsTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the cc eqh email",
                        HomeCellPhone = "the cc eqh phone"
                    }
                };
                var ciData = new CompanyContactInfoRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    ContactInfo = new CompanyContactInfoQuery()
                    {
                        EmailAddress = "the ci email",
                        CellPhone = "the ci phone"
                    }
                };

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>> eqhSelector = null;
                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>> ccEqhSelector = null;
                Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery());

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(e => eqhSelector = e),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(e => ccEqhSelector = e),
                    Arg.Do<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(eqhData).Should().BeEquivalentTo(new DocumentManagementService.RecipientQuery()
                {
                    AuthType = eqhData.AuthType,
                    Cell = eqhData.EquityHolder.HomeCellPhone,
                    Email = eqhData.EquityHolder.Email
                });

                ccEqhSelector.Compile()(ccEqhData).Should().BeEquivalentTo(new DocumentManagementService.RecipientQuery()
                {
                    AuthType = ccEqhData.AuthType,
                    Cell = ccEqhData.EquityHolder.HomeCellPhone,
                    Email = ccEqhData.EquityHolder.Email
                });

                ciSelector.Compile()(ciData).Should().BeEquivalentTo(new DocumentManagementService.RecipientQuery()
                {
                    AuthType = ciData.AuthType,
                    Cell = ciData.ContactInfo.CellPhone,
                    Email = ciData.ContactInfo.EmailAddress
                });
            }

            [Theory]
            [MemberData(nameof(FilterToInvalidRecipientsData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_FilterToInvalidRecipients(List<DocumentManagementService.RecipientQuery> data, List<DocumentManagementService.RecipientQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                var eqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the eqh email",
                        HomeCellPhone = "the eqh phone"
                    }
                };
                var ccEqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.SmsTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the cc eqh email",
                        HomeCellPhone = "the cc eqh phone"
                    }
                };
                var ciData = new CompanyContactInfoRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    ContactInfo = new CompanyContactInfoQuery()
                    {
                        EmailAddress = "the ci email",
                        CellPhone = "the ci phone"
                    }
                };

                Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery());

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>(f => filterFunc = f))
                    .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                filterFunc(data.AsQueryable()).Should().BeEquivalentTo(expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(SelectLinkedEquityHolderData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectLinkedEquityHolder(SelectLinkedEnvelopeDataSerializable<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery> selectLinkedDataSerializable)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(selectLinkedDataSerializable.PackageDtoQuery);

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                    .Returns(selectLinkedDataSerializable.Recipients);

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                selector.Compile()(selectLinkedDataSerializable.Data).Should().BeEquivalentTo(selectLinkedDataSerializable.Expected);
            }

            [Theory]
            [MemberData(nameof(FilterLinkedEquityHolderData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_FilterLinkedEquityHolder(FilterData<DocumentManagementService.LinkedEquityHolderDtoQuery> linkedEquityHolderFilter)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery());

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(f => filterFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IEquityHolderEnumTranslator equityHolderEnumTranslator = new EquityHolderEnumTranslator();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, equityHolderEnumTranslator: equityHolderEnumTranslator);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, linkedEquityHolderFilter.Filter, sortDto);

                // Assert
                filterFunc(linkedEquityHolderFilter.Data.AsQueryable()).Should().BeEquivalentTo(linkedEquityHolderFilter.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(SortLinkedEquityHolderData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SortLinkedEquityHolder(
                SortDTO sortDTO,
                List<DocumentManagementService.LinkedEquityHolderDtoQuery> data,
                List<DocumentManagementService.LinkedEquityHolderDtoQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;

                Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>> filterAndSortFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery());

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(f => filterAndSortFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDTO);

                // Assert
                var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
                foreach ((DocumentManagementService.LinkedEquityHolderDtoQuery o, DocumentManagementService.LinkedEquityHolderDtoQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
                {
                    o.Should().BeEquivalentTo(e);
                }
            }

            [Theory]
            [MemberData(nameof(MapQueryToDTOData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedEquityHolderDtoQuery> data,
                List<LinkedEquityHolderEnvelopeDTO> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery());

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((data.Count, data));

                IEquityHolderEnumTranslator equityHolderEnumTranslator = Substitute.For<IEquityHolderEnumTranslator>();
                foreach ((DocumentManagementService.LinkedEquityHolderDtoQuery d, LinkedEquityHolderEnvelopeDTO e) in data.Zip(expected, (d, z) => (d, z)))
                {
                    var equityHolderStatus = (EquityHolderStatus)Enum.Parse(typeof(EquityHolderStatus), e.EquityHolderStatus);
                    var equityHolderRelationship = (EquityHolderRelationship)Enum.Parse(typeof(EquityHolderRelationship), e.RelationshipToCompany);

                    equityHolderEnumTranslator.TranslateEquityHolderStatus(d.EquityHolderStatus)
                        .Returns(equityHolderStatus);
                    equityHolderEnumTranslator.TranslateEquityHolderRelationship(d.RelationshipToCompany).Returns(equityHolderRelationship);
                }
                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository,
                    equityHolderEnumTranslator: equityHolderEnumTranslator);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                pageData.Should().BeEquivalentTo(expected);
            }
        }

        public class GetLinkedAwardEnvelopes
        {
            private static List<AwardType> _supportedAwardTypes = new List<AwardType>() {
                AwardType.SSAR,
                AwardType.ISO,
                AwardType.CSAR,
                AwardType.NQSO,
                AwardType.PNQ,
                AwardType.PIU,
                AwardType.PSS,
                AwardType.RSU,
                AwardType.CRSU,
                AwardType.RSP,
                AwardType.PSU,
                AwardType.RSA,
                AwardType.CPSU,
                AwardType.DSU
            };

            public static IEnumerable<object[]> FilterToInvalidRecipientsData()
            {
                yield return new object[]
                {
                    new List<DocumentManagementService.RecipientQuery>(){ new DocumentManagementService.RecipientQuery() {AuthType = RecipientAuth.EmailTwoFactor, Cell = "The Phone", Email = "The email"} },
                    new List<DocumentManagementService.RecipientQuery>(){ }
                };
                yield return new object[]
                {
                    new List<DocumentManagementService.RecipientQuery>(){ new DocumentManagementService.RecipientQuery() {AuthType = RecipientAuth.EmailTwoFactor, Cell = "The Phone", Email = ""} },
                    new List<DocumentManagementService.RecipientQuery>(){ new DocumentManagementService.RecipientQuery() {AuthType = RecipientAuth.EmailTwoFactor, Cell = "The Phone", Email = ""}  }
                };
                yield return new object[]
                {
                    new List<DocumentManagementService.RecipientQuery>(){ new DocumentManagementService.RecipientQuery() {AuthType = RecipientAuth.SmsTwoFactor, Cell = "", Email = "The Email"} },
                    new List<DocumentManagementService.RecipientQuery>(){ new DocumentManagementService.RecipientQuery() {AuthType = RecipientAuth.SmsTwoFactor, Cell = "", Email = "The Email"}  }
                };
            }

            public static IEnumerable<object[]> SelectLinkedData()
            {
                DateTime now = DateTime.Now;
                int id = 0;
                yield return SelectInternal(
                    new DocumentManagementService.PackageDtoQuery() { PackageType = PackageType.Distribution, EffectiveDate = now.AddDays(1) },
                    new List<DocumentManagementService.RecipientQuery>() { },
                    new LinkedAwardRecipientQuery()
                    {
                        AuthType = RecipientAuth.EmailTwoFactor,
                        EnvelopeStatus = null,
                        EnvelopeStatusLastModDateTime = null,
                        EquityHolder = new EquityHolderQuery()
                        {
                            Department = "the dep",
                            Email = "the email",
                            EquityHolderCode = "the code",
                            EquityHolderStatus = "the status",
                            ExperienceGroup = "the group",
                            FirstName = "the firstName",
                            HireDate = now.AddYears(-1),
                            HomeCellPhone = "the phone",
                            Id = 5,
                            JobTitle = "the job",
                            LastName = "the lastName",
                            MiddleName = "the middleName",
                            RelationshipToCompany = "the relationship",
                            Subsidiary = "the sub",
                            TerminationDate = now.AddYears(1)
                        },
                        AwardQuery = new AwardQuery()
                        {
                            AwardDate = now,
                            AwardNumber = "the number 1",
                            AwardType = "award type",
                            GrantPackageCode = "the grant code",
                            Id = 8,
                            PlanName = "the plan name"
                        }
                    },
                    EnvelopeStatus.Pending,
                    null
                );
                yield return SelectInternal(
                    new DocumentManagementService.PackageDtoQuery() { PackageType = PackageType.Distribution, EffectiveDate = now.AddDays(-1) },
                    new List<DocumentManagementService.RecipientQuery>() { },
                    new LinkedAwardRecipientQuery()
                    {
                        AuthType = RecipientAuth.EmailTwoFactor,
                        EnvelopeStatus = null,
                        EnvelopeStatusLastModDateTime = null,
                        EquityHolder = new EquityHolderQuery()
                        {
                            Department = "the dep",
                            Email = "the email",
                            EquityHolderCode = "the code",
                            EquityHolderStatus = "the status",
                            ExperienceGroup = "the group",
                            FirstName = "the firstName",
                            HireDate = now.AddYears(-1),
                            HomeCellPhone = "the phone",
                            Id = 5,
                            JobTitle = "the job",
                            LastName = "the lastName",
                            MiddleName = "the middleName",
                            RelationshipToCompany = "the relationship",
                            Subsidiary = "the sub",
                            TerminationDate = now.AddYears(1)
                        },
                        AwardQuery = new AwardQuery()
                        {
                            AwardDate = now,
                            AwardNumber = "the number 1",
                            AwardType = "award type",
                            GrantPackageCode = "the grant code",
                            Id = 8,
                            PlanName = "the plan name"
                        }
                    },
                    EnvelopeStatus.Released,
                    now.AddDays(-1)
                );
                yield return SelectInternal(
                    new DocumentManagementService.PackageDtoQuery() { PackageType = PackageType.Distribution, EffectiveDate = now.AddDays(1) },
                    // That this list contains entries should flag that there are invalid static recipients
                    new List<DocumentManagementService.RecipientQuery>() { new DocumentManagementService.RecipientQuery() },
                    new LinkedAwardRecipientQuery()
                    {
                        AuthType = RecipientAuth.EmailTwoFactor,
                        EnvelopeStatus = null,
                        EnvelopeStatusLastModDateTime = null,
                        EquityHolder = new EquityHolderQuery()
                        {
                            Department = "the dep",
                            Email = "the email",
                            EquityHolderCode = "the code",
                            EquityHolderStatus = "the status",
                            ExperienceGroup = "the group",
                            FirstName = "the firstName",
                            HireDate = now.AddYears(-1),
                            HomeCellPhone = "the phone",
                            Id = 5,
                            JobTitle = "the job",
                            LastName = "the lastName",
                            MiddleName = "the middleName",
                            RelationshipToCompany = "the relationship",
                            Subsidiary = "the sub",
                            TerminationDate = now.AddYears(1)
                        },
                        AwardQuery = new AwardQuery()
                        {
                            AwardDate = now,
                            AwardNumber = "the number 1",
                            AwardType = "award type",
                            GrantPackageCode = "the grant code",
                            Id = 8,
                            PlanName = "the plan name"
                        }
                    },
                    EnvelopeStatus.Pending,
                    null
                );
                yield return SelectInternal(
                    new DocumentManagementService.PackageDtoQuery() { PackageType = PackageType.Distribution, EffectiveDate = now.AddDays(1) },
                    // That this list contains entries should flag that there are invalid static recipients
                    new List<DocumentManagementService.RecipientQuery>() { new DocumentManagementService.RecipientQuery() },
                    new LinkedAwardRecipientQuery()
                    {
                        AuthType = RecipientAuth.EmailTwoFactor,
                        EnvelopeStatus = null,
                        EnvelopeStatusLastModDateTime = null,
                        EquityHolder = new EquityHolderQuery()
                        {
                            Department = "the dep",
                            Email = "",
                            EquityHolderCode = "the code",
                            EquityHolderStatus = "the status",
                            ExperienceGroup = "the group",
                            FirstName = "the firstName",
                            HireDate = now.AddYears(-1),
                            HomeCellPhone = "the phone",
                            Id = 5,
                            JobTitle = "the job",
                            LastName = "the lastName",
                            MiddleName = "the middleName",
                            RelationshipToCompany = "the relationship",
                            Subsidiary = "the sub",
                            TerminationDate = now.AddYears(1)
                        },
                        AwardQuery = new AwardQuery()
                        {
                            AwardDate = now,
                            AwardNumber = "the number 1",
                            AwardType = "award type",
                            GrantPackageCode = "the grant code",
                            Id = 8,
                            PlanName = "the plan name"
                        }
                    },
                    EnvelopeStatus.Pending,
                    null
                );
                yield return SelectInternal(
                    new DocumentManagementService.PackageDtoQuery() { PackageType = PackageType.Distribution, EffectiveDate = now.AddDays(1) },
                    // That this list contains entries should flag that there are invalid static recipients
                    new List<DocumentManagementService.RecipientQuery>() { new DocumentManagementService.RecipientQuery() },
                    new LinkedAwardRecipientQuery()
                    {
                        AuthType = RecipientAuth.SmsTwoFactor,
                        EnvelopeStatus = null,
                        EnvelopeStatusLastModDateTime = null,
                        EquityHolder = new EquityHolderQuery()
                        {
                            Department = "the dep",
                            Email = "the email",
                            EquityHolderCode = "the code",
                            EquityHolderStatus = "the status",
                            ExperienceGroup = "the group",
                            FirstName = "the firstName",
                            HireDate = now.AddYears(-1),
                            HomeCellPhone = "",
                            Id = 5,
                            JobTitle = "the job",
                            LastName = "the lastName",
                            MiddleName = "the middleName",
                            RelationshipToCompany = "the relationship",
                            Subsidiary = "the sub",
                            TerminationDate = now.AddYears(1)
                        },
                        AwardQuery = new AwardQuery()
                        {
                            AwardDate = now,
                            AwardNumber = "the number 1",
                            AwardType = "award type",
                            GrantPackageCode = "the grant code",
                            Id = 8,
                            PlanName = "the plan name"
                        }
                    },
                    EnvelopeStatus.Pending,
                    null
                );

                foreach (PackageType packageType in Enum.GetValues(typeof(PackageType)).OfType<PackageType>().Where(pt => pt != PackageType.Distribution))
                {
                    yield return SelectInternal(
                        new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                        new List<DocumentManagementService.RecipientQuery>() { },
                        new LinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            EnvelopeStatus = null,
                            EnvelopeStatusLastModDateTime = null,
                            EquityHolder = new EquityHolderQuery()
                            {
                                Department = "the dep",
                                Email = "the email",
                                EquityHolderCode = "the code",
                                EquityHolderStatus = "the status",
                                ExperienceGroup = "the group",
                                FirstName = "the firstName",
                                HireDate = now.AddYears(-1),
                                HomeCellPhone = "the phone",
                                Id = 5,
                                JobTitle = "the job",
                                LastName = "the lastName",
                                MiddleName = "the middleName",
                                RelationshipToCompany = "the relationship",
                                Subsidiary = "the sub",
                                TerminationDate = now.AddYears(1)
                            },
                            AwardQuery = new AwardQuery()
                            {
                                AwardDate = now,
                                AwardNumber = "the number 1",
                                AwardType = "award type",
                                GrantPackageCode = "the grant code",
                                Id = 8,
                                PlanName = "the plan name"
                            }
                        },
                        EnvelopeStatus.Pending,
                        null
                    );
                    foreach (EnvelopeStatus envelopeType in Enum.GetValues(typeof(EnvelopeStatus)).OfType<EnvelopeStatus>())
                    {
                        yield return SelectInternal(
                            new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                            new List<DocumentManagementService.RecipientQuery>() { },
                            new LinkedAwardRecipientQuery()
                            {
                                AuthType = RecipientAuth.EmailTwoFactor,
                                EnvelopeStatus = envelopeType,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                EquityHolder = new EquityHolderQuery()
                                {
                                    Department = "the dep",
                                    Email = "the email",
                                    EquityHolderCode = "the code",
                                    EquityHolderStatus = "the status",
                                    ExperienceGroup = "the group",
                                    FirstName = "the firstName",
                                    HireDate = now.AddYears(-1),
                                    HomeCellPhone = "the phone",
                                    Id = 5,
                                    JobTitle = "the job",
                                    LastName = "the lastName",
                                    MiddleName = "the middleName",
                                    RelationshipToCompany = "the relationship",
                                    Subsidiary = "the sub",
                                    TerminationDate = now.AddYears(1)
                                },
                                AwardQuery = new AwardQuery()
                                {
                                    AwardDate = now,
                                    AwardNumber = "the number 1",
                                    AwardType = "award type",
                                    GrantPackageCode = "the grant code",
                                    Id = 8,
                                    PlanName = "the plan name"
                                }
                            },
                            envelopeType,
                            now.AddDays(-2)
                        );
                        yield return SelectInternal(
                            new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                            new List<DocumentManagementService.RecipientQuery>() { new DocumentManagementService.RecipientQuery() },
                            new LinkedAwardRecipientQuery()
                            {
                                AuthType = RecipientAuth.EmailTwoFactor,
                                EnvelopeStatus = envelopeType,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                EquityHolder = new EquityHolderQuery()
                                {
                                    Department = "the dep",
                                    Email = "the email",
                                    EquityHolderCode = "the code",
                                    EquityHolderStatus = "the status",
                                    ExperienceGroup = "the group",
                                    FirstName = "the firstName",
                                    HireDate = now.AddYears(-1),
                                    HomeCellPhone = "the phone",
                                    Id = 5,
                                    JobTitle = "the job",
                                    LastName = "the lastName",
                                    MiddleName = "the middleName",
                                    RelationshipToCompany = "the relationship",
                                    Subsidiary = "the sub",
                                    TerminationDate = now.AddYears(1)
                                },
                                AwardQuery = new AwardQuery()
                                {
                                    AwardDate = now,
                                    AwardNumber = "the number 1",
                                    AwardType = "award type",
                                    GrantPackageCode = "the grant code",
                                    Id = 8,
                                    PlanName = "the plan name"
                                }
                            },
                            envelopeType,
                            now.AddDays(-2)
                        );
                        yield return SelectInternal(
                            new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                            new List<DocumentManagementService.RecipientQuery>() { },
                            new LinkedAwardRecipientQuery()
                            {
                                AuthType = RecipientAuth.EmailTwoFactor,
                                EnvelopeStatus = envelopeType,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                EquityHolder = new EquityHolderQuery()
                                {
                                    Department = "the dep",
                                    Email = "",
                                    EquityHolderCode = "the code",
                                    EquityHolderStatus = "the status",
                                    ExperienceGroup = "the group",
                                    FirstName = "the firstName",
                                    HireDate = now.AddYears(-1),
                                    HomeCellPhone = "the phone",
                                    Id = 5,
                                    JobTitle = "the job",
                                    LastName = "the lastName",
                                    MiddleName = "the middleName",
                                    RelationshipToCompany = "the relationship",
                                    Subsidiary = "the sub",
                                    TerminationDate = now.AddYears(1)
                                },
                                AwardQuery = new AwardQuery()
                                {
                                    AwardDate = now,
                                    AwardNumber = "the number 1",
                                    AwardType = "award type",
                                    GrantPackageCode = "the grant code",
                                    Id = 8,
                                    PlanName = "the plan name"
                                }
                            },
                            envelopeType,
                            now.AddDays(-2)
                        );
                        yield return SelectInternal(
                            new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                            new List<DocumentManagementService.RecipientQuery>() { },
                            new LinkedAwardRecipientQuery()
                            {
                                AuthType = RecipientAuth.SmsTwoFactor,
                                EnvelopeStatus = envelopeType,
                                EnvelopeStatusLastModDateTime = now.AddDays(-2),
                                EquityHolder = new EquityHolderQuery()
                                {
                                    Department = "the dep",
                                    Email = "the email",
                                    EquityHolderCode = "the code",
                                    EquityHolderStatus = "the status",
                                    ExperienceGroup = "the group",
                                    FirstName = "the firstName",
                                    HireDate = now.AddYears(-1),
                                    HomeCellPhone = "",
                                    Id = 5,
                                    JobTitle = "the job",
                                    LastName = "the lastName",
                                    MiddleName = "the middleName",
                                    RelationshipToCompany = "the relationship",
                                    Subsidiary = "the sub",
                                    TerminationDate = now.AddYears(1)
                                },
                                AwardQuery = new AwardQuery()
                                {
                                    AwardDate = now,
                                    AwardNumber = "the number 1",
                                    AwardType = "award type",
                                    GrantPackageCode = "the grant code",
                                    Id = 8,
                                    PlanName = "the plan name"
                                }
                            },
                            envelopeType,
                            now.AddDays(-2)
                        );
                    }

                    yield return SelectInternal(
                        new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                        new List<DocumentManagementService.RecipientQuery>() { },
                        new LinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.EmailTwoFactor,
                            EnvelopeStatus = null,
                            EnvelopeStatusLastModDateTime = null,
                            EquityHolder = new EquityHolderQuery()
                            {
                                Department = "the dep",
                                Email = "",
                                EquityHolderCode = "the code",
                                EquityHolderStatus = "the status",
                                ExperienceGroup = "the group",
                                FirstName = "the firstName",
                                HireDate = now.AddYears(-1),
                                HomeCellPhone = "the phone",
                                Id = 5,
                                JobTitle = "the job",
                                LastName = "the lastName",
                                MiddleName = "the middleName",
                                RelationshipToCompany = "the relationship",
                                Subsidiary = "the sub",
                                TerminationDate = now.AddYears(1)
                            },
                            AwardQuery = new AwardQuery()
                            {
                                AwardDate = now,
                                AwardNumber = "the number 1",
                                AwardType = "award type",
                                GrantPackageCode = "the grant code",
                                Id = 8,
                                PlanName = "the plan name"
                            }
                        },
                        EnvelopeStatus.Invalid,
                        null
                    );
                    yield return SelectInternal(
                        new DocumentManagementService.PackageDtoQuery() { PackageType = packageType },
                        new List<DocumentManagementService.RecipientQuery>() { },
                        new LinkedAwardRecipientQuery()
                        {
                            AuthType = RecipientAuth.SmsTwoFactor,
                            EnvelopeStatus = null,
                            EnvelopeStatusLastModDateTime = null,
                            EquityHolder = new EquityHolderQuery()
                            {
                                Department = "the dep",
                                Email = "the email",
                                EquityHolderCode = "the code",
                                EquityHolderStatus = "the status",
                                ExperienceGroup = "the group",
                                FirstName = "the firstName",
                                HireDate = now.AddYears(-1),
                                HomeCellPhone = "",
                                Id = 5,
                                JobTitle = "the job",
                                LastName = "the lastName",
                                MiddleName = "the middleName",
                                RelationshipToCompany = "the relationship",
                                Subsidiary = "the sub",
                                TerminationDate = now.AddYears(1)
                            },
                            AwardQuery = new AwardQuery()
                            {
                                AwardDate = now,
                                AwardNumber = "the number 1",
                                AwardType = "award type",
                                GrantPackageCode = "the grant code",
                                Id = 8,
                                PlanName = "the plan name"
                            }
                        },
                        EnvelopeStatus.Invalid,
                        null);
                }

                object[] SelectInternal(DocumentManagementService.PackageDtoQuery package,
                    List<DocumentManagementService.RecipientQuery> recipients,
                    LinkedAwardRecipientQuery recipientQuery,
                    EnvelopeStatus envelopeStatus,
                    DateTime? statusDateTime)
                {
                    return new object[]
                    {
                        new SelectLinkedEnvelopeDataSerializable<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(SelectLinkedData) + " " + (++id),
                            PackageDtoQuery = package,
                            Recipients =  recipients,
                            Data = recipientQuery,
                            Expected= new DocumentManagementService.LinkedAwardDtoQuery()
                            {
                                EquityHolderCode = recipientQuery.EquityHolder.EquityHolderCode,
                                FirstName = recipientQuery.EquityHolder.FirstName,
                                LastName = recipientQuery.EquityHolder.LastName,
                                MiddleName = recipientQuery.EquityHolder.MiddleName,
                                Status = envelopeStatus,
                                StatusDate = statusDateTime,
                                AwardDate = recipientQuery.AwardQuery.AwardDate,
                                AwardType = recipientQuery.AwardQuery.AwardType,
                                AwardId = recipientQuery.AwardQuery.Id,
                                AwardNumber = recipientQuery.AwardQuery.AwardNumber,
                                GrantPackageCode = recipientQuery.AwardQuery.GrantPackageCode,
                                PlanName = recipientQuery.AwardQuery.PlanName
                            }
                        }
                    };
                }
            }

            public static IEnumerable<object[]> FilterLinkedData()
            {
                DateTime now = DateTime.Now;
                int id = 0;
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc" } } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "the Abc thing", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "the Abc thing", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "", MiddleName = "the Abc thing"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "nomatch", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "nomatch", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "", MiddleName = "nomatch"},
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "the Abc thing", FirstName = "", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "the Abc thing", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "", MiddleName = "the Abc thing"},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc, efg" } } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "match aBc", FirstName = "eFg match", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "match aBc", MiddleName = "eFg match"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "no match abc", FirstName = "", MiddleName = "efg no match"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "abc no match", FirstName = "efg match", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "match abc", MiddleName = "no match efg"},
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "match aBc", FirstName = "eFg match", MiddleName = ""},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "", FirstName = "match aBc", MiddleName = "eFg match"},
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), new List<string>(){ "abc, efg, hij" } } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "match aBc", FirstName = "no match efg ", MiddleName = "hij match"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "no match ac", FirstName = "efg", MiddleName = "hij no match"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "no match abc", FirstName = "efg", MiddleName = "hi no match"},
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"},
                        }
                    }
                };

                yield return SimpleFilter(nameof(LinkedAwardDTO.EquityHolderCode), (dto, v) => dto.EquityHolderCode = v);

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Declined },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Error},
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Pending },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Processing },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Released },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Voided },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers },
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Completed },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString(), EnvelopeStatus.Voided.ToString() } } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Declined },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Error},
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Pending },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Processing },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Released },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Voided },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers },
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Completed },
                            new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Voided },
                        }
                    }
                };

                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.StatusDate).FormatCamelCase(), new List<string>(){ SerializeDateTime( now.AddDays(-1) )} } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(2) },
                        }
                        }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.StatusDate).FormatCamelCase(), new List<string>(){ null, SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(-2) },
                        }
                    }
                };
                yield return new object[]
                {
                    new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        TestName = nameof(FilterLinkedData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.StatusDate).FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                        Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate =  now.AddDays(-2)},
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(2) },
                        },
                        Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now },
                        }
                    }
                };

                foreach (object[] val in DateFilter(nameof(LinkedAwardDTO.AwardDate), (q, v) => q.AwardDate = v))
                {
                    yield return val;
                }
                yield return SimpleFilter(nameof(LinkedAwardDTO.AwardNumber), (q, v) => q.AwardNumber = v);

                var awardEnumTranslator = new AwardEnumTranslator();
                var awardTypes = Enum.GetValues(typeof(AwardType))
                    .OfType<AwardType>()
                    .Where(at => _supportedAwardTypes.Contains(at));
                var awardData = awardTypes
                    .Select(at => new DocumentManagementService.LinkedAwardDtoQuery() { AwardType = awardEnumTranslator.TranslateAwardType(at) })
                    .ToList();
                foreach (AwardType at in awardTypes)
                {
                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{nameof(LinkedAwardDTO.AwardType).FormatCamelCase(), new List<string>() { at.ToString() } } },
                            Data = awardData,
                            Expected = awardData.Where(ad => ad.AwardType == awardEnumTranslator.TranslateAwardType(at)).ToList()
                        }
                    };
                }

                yield return EnumFilter(nameof(LinkedAwardDTO.GrantPackageCode), (q, v) => q.GrantPackageCode = v);
                yield return SimpleFilter(nameof(LinkedAwardDTO.PlanName), (q, v) => q.PlanName = v);

                IEnumerable<object[]> DateFilter(string propertyName, Action<DocumentManagementService.LinkedAwardDtoQuery, DateTime> propSetter)
                {
                    var d1 = new DocumentManagementService.LinkedAwardDtoQuery();
                    var d2 = new DocumentManagementService.LinkedAwardDtoQuery();
                    var d3 = new DocumentManagementService.LinkedAwardDtoQuery();
                    propSetter(d1, now);
                    propSetter(d2, now.AddDays(-2));
                    propSetter(d3, now.AddDays(2));

                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{propertyName.FormatCamelCase(), new List<string>() { null, SerializeDateTime( now.AddDays(1) )} } },
                            Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1,
                                d2,
                                d3
                            },
                            Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1,
                                d2
                            }
                        }
                    };
                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{ propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1))} } },
                            Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1,
                                d2,
                                d3
                            },
                            Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1,
                                d3
                            }
                        }
                    };
                    yield return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>(){{ propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime( now.AddDays(1) )} } },
                            Data = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1,
                                d2,
                                d3
                            },
                            Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>()
                            {
                                d1
                            }
                        }
                    };
                }

                object[] SimpleFilter(string propertyName, Action<DocumentManagementService.LinkedAwardDtoQuery, string> propSetter)
                {
                    var match = new DocumentManagementService.LinkedAwardDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedAwardDtoQuery();
                    propSetter(match, "the Abc thing");
                    propSetter(noMatch, "noMatch");
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "abc" } } },
                            Data =  new List<DocumentManagementService.LinkedAwardDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>(){match}
                        }
                    };
                }

                object[] EnumFilter(string propertyName, Action<DocumentManagementService.LinkedAwardDtoQuery, string> propSetter)
                {
                    var match = new DocumentManagementService.LinkedAwardDtoQuery();
                    var noMatch = new DocumentManagementService.LinkedAwardDtoQuery();
                    propSetter(match, "the Abc thing");
                    propSetter(noMatch, "noMatch");
                    return new object[]
                    {
                        new FilterData<DocumentManagementService.LinkedAwardDtoQuery>()
                        {
                            TestName = nameof(FilterLinkedData) + " " + ++id,
                            Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "the Abc thing" } } },
                            Data = new List<DocumentManagementService.LinkedAwardDtoQuery>(){match, noMatch},
                            Expected = new List<DocumentManagementService.LinkedAwardDtoQuery>(){match}
                        }
                    };
                }
            }

            public static IEnumerable<object[]> SortLinkedData()
            {
                DateTime now = DateTime.Now;
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "E"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "D"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "B", MiddleName = "C"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "E", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "D", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "A", FirstName = "C", MiddleName = "B"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.DisplayName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "E", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "D", FirstName = "A", MiddleName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){LastName = "C", FirstName = "A", MiddleName = "B"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.EquityHolderCode).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "C"},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.EquityHolderCode).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){EquityHolderCode = "A"},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.Status).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status =  EnvelopeStatus.Completed},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.Status).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status =  EnvelopeStatus.Completed},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.WaitingForOthers},
                        new DocumentManagementService.LinkedAwardDtoQuery(){Status = EnvelopeStatus.Invalid},
                    },
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.StatusDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(1)},
                    },
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.StatusDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){StatusDate = now.AddDays(-1)},
                    },
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardDate).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now.AddDays(-1)},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardDate).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now.AddDays(1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now.AddDays(-1)},
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now.AddDays(-1)},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardDate = now.AddDays(1)},
                    }
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardNumber).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "A"},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardNumber).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardNumber = "C"},
                    }
                };

                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardType).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                            new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "B"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "A"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                            new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "C"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "B"},
                            new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "A"},
                    }
                };
                yield return new object[]
                {
                    new SortDTO(){SortColumn = nameof(LinkedAwardDTO.AwardType).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){AwardType = "C"}
                    }
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.GrantPackageCode).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "A"},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.GrantPackageCode).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){GrantPackageCode = "C"},
                    }
                };

                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.PlanName).FormatCamelCase(), SortDescending = true},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "C"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "A"},
                    }
                };
                yield return new object[]
                {
                        new SortDTO(){SortColumn = nameof(LinkedAwardDTO.PlanName).FormatCamelCase(), SortDescending = false},
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "C"}
                    },
                    new List<DocumentManagementService.LinkedAwardDtoQuery>()
                    {
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "A"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "B"},
                        new DocumentManagementService.LinkedAwardDtoQuery(){PlanName = "C"},
                    }
                };
            }

            public static IEnumerable<object[]> MapQueryToDTOData()
            {
                var awardEnumTranslator = new AwardEnumTranslator();
                foreach (AwardType at in Enum.GetValues(typeof(AwardType)).OfType<AwardType>().Where(t => _supportedAwardTypes.Contains(t)))
                {
                    yield return MapQueryToDTODataInternal(new DocumentManagementService.LinkedAwardDtoQuery()
                    {
                        EquityHolderCode = "the code",
                        FirstName = "the first name",
                        LastName = "the last name",
                        MiddleName = "the middle name",
                        Status = EnvelopeStatus.Completed,
                        StatusDate = DateTime.Now.AddDays(-10),
                        AwardDate = DateTime.Now.AddDays(-20),
                        AwardId = 4,
                        AwardNumber = "award number 1",
                        AwardType = awardEnumTranslator.TranslateAwardType(at),
                        GrantPackageCode = "the grant package code",
                        PlanName = "the plan name"
                    }, at);
                }

                object[] MapQueryToDTODataInternal(DocumentManagementService.LinkedAwardDtoQuery linkedAwardDtoQuery, AwardType awardType)
                {
                    return new object[] {
                        new List<DocumentManagementService.LinkedAwardDtoQuery>(){ linkedAwardDtoQuery },
                        new List<LinkedAwardDTO>()
                        {
                            new LinkedAwardDTO()
                            {
                                DisplayName = $"{linkedAwardDtoQuery.LastName}, {linkedAwardDtoQuery.FirstName} {linkedAwardDtoQuery.MiddleName}",
                                EquityHolderCode  = linkedAwardDtoQuery.EquityHolderCode,
                                FirstName = linkedAwardDtoQuery.FirstName,
                                LastName = linkedAwardDtoQuery.LastName,
                                MiddleName = linkedAwardDtoQuery.MiddleName,
                                Status =  linkedAwardDtoQuery.Status.ToString(),
                                StatusDate = linkedAwardDtoQuery.StatusDate,
                                AwardDate = linkedAwardDtoQuery.AwardDate,
                                AwardType = awardType.ToString(),
                                AwardNumber = linkedAwardDtoQuery.AwardNumber,
                                GrantPackageCode = linkedAwardDtoQuery.GrantPackageCode,
                                PlanName = linkedAwardDtoQuery.PlanName,
                                AwardId = linkedAwardDtoQuery.AwardId
                            }
                        }
                    };
                }
            }

            [Fact]
            [Trait("TestCategory", "UnitTest")]
            public void Should_SelectRecipientInfo()
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                var eqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the eqh email",
                        HomeCellPhone = "the eqh phone"
                    }
                };
                var ccEqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.SmsTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the cc eqh email",
                        HomeCellPhone = "the cc eqh phone"
                    }
                };
                var ciData = new CompanyContactInfoRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    ContactInfo = new CompanyContactInfoQuery()
                    {
                        EmailAddress = "the ci email",
                        CellPhone = "the ci phone"
                    }
                };

                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>> eqhSelector = null;
                Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>> ccEqhSelector = null;
                Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>> ciSelector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery());

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(e => eqhSelector = e),
                    Arg.Do<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(e => ccEqhSelector = e),
                    Arg.Do<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(e => ciSelector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                eqhSelector.Compile()(eqhData).Should().BeEquivalentTo(new DocumentManagementService.RecipientQuery()
                {
                    AuthType = eqhData.AuthType,
                    Cell = eqhData.EquityHolder.HomeCellPhone,
                    Email = eqhData.EquityHolder.Email
                });

                ccEqhSelector.Compile()(ccEqhData).Should().BeEquivalentTo(new DocumentManagementService.RecipientQuery()
                {
                    AuthType = ccEqhData.AuthType,
                    Cell = ccEqhData.EquityHolder.HomeCellPhone,
                    Email = ccEqhData.EquityHolder.Email
                });

                ciSelector.Compile()(ciData).Should().BeEquivalentTo(new DocumentManagementService.RecipientQuery()
                {
                    AuthType = ciData.AuthType,
                    Cell = ciData.ContactInfo.CellPhone,
                    Email = ciData.ContactInfo.EmailAddress
                });
            }

            [Theory]
            [MemberData(nameof(FilterToInvalidRecipientsData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_FilterToInvalidRecipients(List<DocumentManagementService.RecipientQuery> data, List<DocumentManagementService.RecipientQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;
                var eqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.EmailTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the eqh email",
                        HomeCellPhone = "the eqh phone"
                    }
                };
                var ccEqhData = new EquityHolderRecipientQuery()
                {
                    AuthType = RecipientAuth.SmsTwoFactor,
                    EquityHolder = new EquityHolderQuery()
                    {
                        Email = "the cc eqh email",
                        HomeCellPhone = "the cc eqh phone"
                    }
                };
                var ciData = new CompanyContactInfoRecipientQuery()
                {
                    AuthType = RecipientAuth.Portal,
                    ContactInfo = new CompanyContactInfoQuery()
                    {
                        EmailAddress = "the ci email",
                        CellPhone = "the ci phone"
                    }
                };

                Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery());

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>(f => filterFunc = f))
                    .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackageLinkedEquityHolders(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedEquityHolderRecipientQuery, DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>, IQueryable<DocumentManagementService.LinkedEquityHolderDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedEquityHolderDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository);
                (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) = uut.GetLinkedEquityHoldersEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                filterFunc(data.AsQueryable()).Should().BeEquivalentTo(expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(SelectLinkedData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SelectLinkedData(SelectLinkedEnvelopeDataSerializable<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery> selectLinkedDataSerializable)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>> selector = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(selectLinkedDataSerializable.PackageDtoQuery);

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                    .Returns(selectLinkedDataSerializable.Recipients);

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Do<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(e => selector = e),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                selector.Compile()(selectLinkedDataSerializable.Data).Should().BeEquivalentTo(selectLinkedDataSerializable.Expected);
            }

            [Theory]
            [MemberData(nameof(FilterLinkedData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_FilterLinkedData(FilterData<DocumentManagementService.LinkedAwardDtoQuery> filterData)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                SortDTO sortDto = null;

                Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>> filterFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery());

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(f => filterFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                // Breaking UUT responsibilities here because of complexity in mapping. Want to ensure this works without mocking.
                IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository, awardEnumTranslator: awardEnumTranslator);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filterData.Filter, sortDto);

                // Assert
                filterFunc(filterData.Data.AsQueryable()).Should().BeEquivalentTo(filterData.Expected.AsQueryable());
            }

            [Theory]
            [MemberData(nameof(SortLinkedData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_SortLinkedData(
                SortDTO sortDTO,
                List<DocumentManagementService.LinkedAwardDtoQuery> data,
                List<DocumentManagementService.LinkedAwardDtoQuery> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;

                Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>> filterAndSortFunc = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery());

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Do<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(f => filterAndSortFunc = f),
                    page,
                    pageSize)
                    .Returns((0, new List<DocumentManagementService.LinkedAwardDtoQuery>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDTO);

                // Assert
                var ordered = filterAndSortFunc(data.AsQueryable()).ToList();
                foreach ((DocumentManagementService.LinkedAwardDtoQuery o, DocumentManagementService.LinkedAwardDtoQuery e) in ordered.Zip(expected, (o, e) => (o, e)))
                {
                    o.Should().BeEquivalentTo(e);
                }
            }

            [Theory]
            [MemberData(nameof(MapQueryToDTOData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_MapQueryToDTO(List<DocumentManagementService.LinkedAwardDtoQuery> data,
                List<LinkedAwardDTO> expected)
            {
                // Arrange
                int companyId = 2;
                int packageId = 3;
                int pageSize = 4;
                int page = 5;
                Dictionary<string, List<string>> filter = null;
                SortDTO sortDto = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetPackage(companyId, packageId, Arg.Any<IDocumentPackageQueryContainer<DocumentManagementService.PackageDtoQuery>>())
                    .Returns(new DocumentManagementService.PackageDtoQuery());

                documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, 1, Arg.Any<Expression<Func<DyanamicPackageRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<EquityHolderRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Expression<Func<CompanyContactInfoRecipientQuery, DocumentManagementService.RecipientQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.RecipientQuery>, IQueryable<DocumentManagementService.RecipientQuery>>>())
                    .Returns(new List<DocumentManagementService.RecipientQuery>());

                documentManagementRepository.GetPackageLinkedAwards(companyId, packageId,
                    Arg.Any<Expression<Func<LinkedAwardRecipientQuery, DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    Arg.Any<Func<IQueryable<DocumentManagementService.LinkedAwardDtoQuery>, IQueryable<DocumentManagementService.LinkedAwardDtoQuery>>>(),
                    page,
                    pageSize)
                    .Returns((data.Count, data));

                IAwardEnumTranslator wardEnumTranslator = new AwardEnumTranslator();
                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository,
                    awardEnumTranslator: wardEnumTranslator);
                (List<LinkedAwardDTO> pageData, int totalCount) = uut.GetLinkedAwardEnvelopes(companyId, packageId, pageSize, page, filter, sortDto);

                // Assert
                pageData.Should().BeEquivalentTo(expected);
            }
        }

        public class GetEnvelopeEvents
        {
            public static IEnumerable<object[]> FilterData()
            {
                DateTime now = DateTime.Now;
                yield return new object[]
                {
                    new FilterData<EnvelopeEvent>()
                    {
                        TestName = "Time Stamp 1",
                        Filter = new Dictionary<string, List<string>>()
                        {
                            {nameof(EnvelopeEvent.TimeStamp).FormatCamelCase(),  new List<string>(){SerializeDateTime(now.AddDays(-1)), ""}}
                        },
                        Data = new List<EnvelopeEvent>()
                        {
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(-2)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(-1)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(1)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(2)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = null},
                        },
                        Expected = new List<EnvelopeEvent>()
                        {
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(-1)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(1)},
                            new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(2)}
                        }
                    }
                };
            }

            [Theory]
            [MemberData(nameof(FilterData))]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_Filter(FilterData<EnvelopeEvent> filterData)
            {
                // Arrange
                decimal companyId = 0;
                decimal envelopeId = 0;
                int page = 1;
                int pageSize = 0;
                SortDTO sortDTO = null;

                Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> filters = null;
                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetEnvelopeEvents(
                    companyId,
                    envelopeId,
                    Arg.Do<Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>>>(f => filters = f),
                    page,
                    pageSize)
                .Returns((0, new List<EnvelopeEvent>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<EnvelopeEvent> pageData, int filterCount) = uut.GetEnvelopeEvents(companyId, envelopeId, pageSize, page, filterData.Filter, sortDTO);

                // Assert
                var filteredData = filters(filterData.Data.AsQueryable()).ToList();
                filteredData.Should().BeEquivalentTo(filterData.Expected);
            }

            [Theory]
            [InlineData(nameof(EnvelopeEvent.EventType), false)]
            [InlineData(nameof(EnvelopeEvent.EventType), true)]
            [InlineData(nameof(EnvelopeEvent.Message), false)]
            [InlineData(nameof(EnvelopeEvent.Message), true)]
            [InlineData(nameof(EnvelopeEvent.NotificationQueueId), false)]
            [InlineData(nameof(EnvelopeEvent.NotificationQueueId), true)]
            [InlineData(nameof(EnvelopeEvent.PerformedBy), false)]
            [InlineData(nameof(EnvelopeEvent.PerformedBy), true)]
            [InlineData(nameof(EnvelopeEvent.EnvelopeRecipientId), false)]
            [InlineData(nameof(EnvelopeEvent.EnvelopeRecipientId), true)]
            [InlineData(nameof(EnvelopeEvent.TimeStamp), false)]
            [InlineData(nameof(EnvelopeEvent.TimeStamp), true)]
            [Trait("TestCategory", "UnitTest")]
            internal void Should_Sort(string propertyName, bool desc)
            {
                // Arrange
                decimal companyId = 0;
                decimal envelopeId = 0;
                int page = 1;
                int pageSize = 0;
                Dictionary<string, List<string>> filter = null;
                var sortDTO = new SortDTO()
                {
                    SortColumn = propertyName.FormatCamelCase(),
                    SortDescending = desc
                };
                
                var now = DateTime.Now;
                var data = new List<EnvelopeEvent>()
                {
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Created, PerformedBy = "Space Ghost", TimeStamp = now},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Queued, PerformedBy = "System", TimeStamp = now.AddDays(1)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Released, PerformedBy = "System", TimeStamp = now.AddDays(2)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = "System", TimeStamp = now.AddDays(3), NotificationQueueId = 5},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = "System", TimeStamp = now.AddDays(3), NotificationQueueId = 3},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.NotificationQueueIdCreated, PerformedBy = "System", TimeStamp = now.AddDays(3), NotificationQueueId = 7},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "Chief Bigwig", TimeStamp = now.AddDays(4), EnvelopeRecipientId = 6},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "John Doe", TimeStamp = now.AddDays(5), EnvelopeRecipientId = 4},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientViewed, PerformedBy = "Meatloaf", TimeStamp = now.AddDays(6), EnvelopeRecipientId = 10},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientSigned, PerformedBy = "John Doe", TimeStamp = now.AddDays(7), EnvelopeRecipientId = 4},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientApproved, PerformedBy = "Chief Bigwig", TimeStamp = now.AddDays(8), EnvelopeRecipientId = 6},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientDeclined, PerformedBy = "Meatloaf", TimeStamp = now.AddDays(9), EnvelopeRecipientId = 10},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Completed, PerformedBy = "System", TimeStamp = now.AddDays(10)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.DeletedAtVendor, PerformedBy = "System", TimeStamp = now.AddDays(11)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Voided, PerformedBy = "Space Ghost", TimeStamp = now.AddDays(12)},
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientValidationError, PerformedBy = "System", TimeStamp = now.AddDays(13), EnvelopeRecipientId = 4, MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." },
                    new EnvelopeEvent(){EventType = EnvelopeEventType.Error, PerformedBy = "System", TimeStamp = now.AddDays(14), MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." },
                    new EnvelopeEvent(){EventType = EnvelopeEventType.RecipientError, PerformedBy = "System", TimeStamp = now.AddDays(15), EnvelopeRecipientId = 10, MessageType = EnvelopeMessageType.UnknownError, Message = "The application has encountered an unknown error." }
                }.AsQueryable();

                Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> sorter = null;

                IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
                documentManagementRepository.GetEnvelopeEvents(companyId, envelopeId,
                    Arg.Do<Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>>>(s => sorter = s),
                    page,
                    pageSize)
                .Returns((0, new List<EnvelopeEvent>()));

                // Act
                DocumentManagementService uut = CreateUUT(documentManagementRepository: documentManagementRepository);
                (List<EnvelopeEvent> pageData, int filterCount) = uut.GetEnvelopeEvents(companyId, envelopeId, pageSize, page, filter, sortDTO);

                // Assert
                IQueryable<EnvelopeEvent> sorted = sorter(data);
                if (sortDTO.SortColumn == nameof(EnvelopeEvent.EventType).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.EventType);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.EventType);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.Message).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.Message);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.Message);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.NotificationQueueId).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.NotificationQueueId);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.NotificationQueueId);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.PerformedBy).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.PerformedBy);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.PerformedBy);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.EnvelopeRecipientId).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.EnvelopeRecipientId);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.EnvelopeRecipientId);
                }
                else if (sortDTO.SortColumn == nameof(EnvelopeEvent.TimeStamp).FormatCamelCase())
                {
                    if (sortDTO.SortDescending)
                        sorted.Should().BeInDescendingOrder(s => s.TimeStamp);
                    else
                        sorted.Should().BeInAscendingOrder(s => s.TimeStamp);
                }
                else
                    throw new Exception("Column not tested");
            }
        }

        private static DocumentManagementService CreateUUT(
            IDocumentManagementRepository documentManagementRepository = null,
            IDistributionPackageCreateValidator distributionCreateValidator = null,
            IEnvelopeEventValidator envelopeEventValidator = null,
            IExerciseAcceptancePackageCreateValidator exerciseAcceptanceCreateValidator = null,
            IGrantAcceptancePackageCreateValidator grantAcceptanceCreateValidator = null,
            IGrantAcceptancePackageUpdateValidator grantAcceptanceUpdateValidator = null,
            ISecurityCertificatePackageCreateValidator securityCertificatePackageCreateValidator = null,
            IPackageDeleteValidator packageDeleteValidator = null,
            ISeedCapitalAcceptancePackageCreateValidator seedCapitalAcceptanceCreateValidator = null,
            ISignaturePackageCreateValidator signatureCreateValidator = null,
            IEquityHolderEnumTranslator equityHolderEnumTranslator = null,
            IAwardEnumTranslator awardEnumTranslator = null,
            IUserManagementRepository userManagementRepository = null,
            IDocMgmtEnvelopeService envelopeService= null)
        {
            return new DocumentManagementService(
                documentManagementRepository,
                distributionCreateValidator,
                envelopeEventValidator,
                exerciseAcceptanceCreateValidator,
                grantAcceptanceCreateValidator,
                grantAcceptanceUpdateValidator,
                securityCertificatePackageCreateValidator,
                packageDeleteValidator,
                seedCapitalAcceptanceCreateValidator,
                signatureCreateValidator,
                equityHolderEnumTranslator,
                awardEnumTranslator,
                userManagementRepository,
                envelopeService);
        }

        private static object[] GetDistributionDataSelector(DistributionPackageQuery packageQuery)
        {
            PackageStatus packageStatus;
            if (packageQuery.EffectiveDate.HasValue)
            {
                packageStatus = packageQuery.EffectiveDate >= DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released;
            }
            else
            {
                packageStatus = packageQuery.TotalEnvelopes > packageQuery.TotalVoided ? PackageStatus.Released : PackageStatus.PendingRelease;
            }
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
                    LinkType =packageQuery.LinkedType,
                    Name = packageQuery.Name,
                    PackageType = PackageType.Distribution,
                    Status =  packageStatus,
                    TotalCompleted = packageQuery.TotalCompleted,
                    TotalErrors = packageQuery.TotalErrors,
                    TotalReleased = packageQuery.TotalReleased,
                    CompanyId = (int)packageQuery.CompanyId,
                    TotalEnvelopeCount =packageQuery.TotalEnvelopes,
                    PublicToParticipantPortal = packageQuery.PublicToParticipantPortal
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
                    LinkType = packageQuery.LinkedType,
                    Name = packageQuery.Name,
                    PackageType = packageType,
                    Status = packageQuery.TotalReleased > 0 ? PackageStatus.Released : PackageStatus.PendingRelease,
                    TotalCompleted = packageQuery.TotalCompleted,
                    TotalErrors = packageQuery.TotalErrors,
                    TotalReleased = packageQuery.TotalReleased,
                    CompanyId = (int)packageQuery.CompanyId,
                    TotalEnvelopeCount =packageQuery.TotalEnvelopes
                }
            };
        }
        private static string SerializeDateTime(DateTime dateTime)
        {
            return JsonConvert.DeserializeObject<string>(JsonConvert.SerializeObject(dateTime));
        }

        internal class FilterData<T> : IXunitSerializable
        {
            public string TestName { get; set; }
            public Dictionary<string, List<string>> Filter { get; set; }
            public List<T> Data { get; set; }
            public List<T> Expected { get; set; }

            public void Deserialize(IXunitSerializationInfo info)
            {
                this.TestName = info.GetValue<string>(nameof(TestName));
                this.Filter = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(info.GetValue<string>(nameof(Filter)));
                this.Data = JsonConvert.DeserializeObject<List<T>>(info.GetValue<string>(nameof(Data)));
                this.Expected = JsonConvert.DeserializeObject<List<T>>(info.GetValue<string>(nameof(Expected)));
            }

            public void Serialize(IXunitSerializationInfo info)
            {
                info.AddValue(nameof(TestName), this.TestName);
                info.AddValue(nameof(Filter), JsonConvert.SerializeObject(this.Filter));
                info.AddValue(nameof(Data), JsonConvert.SerializeObject(this.Data));
                info.AddValue(nameof(Expected), JsonConvert.SerializeObject(this.Expected));
            }

            public override string ToString()
            {
                return this.TestName;
            }
        }

        internal class SelectLinkedEnvelopeDataSerializable<TData, TExpected> : IXunitSerializable
            where TData : PackageRecipientQuery
            where TExpected : DocumentManagementService.LinkedRecipientQueryBase
        {
            public DocumentManagementService.PackageDtoQuery PackageDtoQuery { get; set; }
            public List<DocumentManagementService.RecipientQuery> Recipients { get; set; }
            public TData Data { get; set; }
            public TExpected Expected { get; set; }
            public string TestName { get; set; }

            public void Deserialize(IXunitSerializationInfo info)
            {
                this.TestName = info.GetValue<string>(nameof(TestName));
                this.PackageDtoQuery = JsonConvert.DeserializeObject<DocumentManagementService.PackageDtoQuery>(info.GetValue<string>(nameof(PackageDtoQuery)));
                this.Recipients = JsonConvert.DeserializeObject<List<DocumentManagementService.RecipientQuery>>(info.GetValue<string>(nameof(Recipients)));
                this.Data = JsonConvert.DeserializeObject<TData>(info.GetValue<string>(nameof(Data)));
                this.Expected = JsonConvert.DeserializeObject<TExpected>(info.GetValue<string>(nameof(Expected)));
            }

            public void Serialize(IXunitSerializationInfo info)
            {
                info.AddValue(nameof(TestName), this.TestName);
                info.AddValue(nameof(PackageDtoQuery), JsonConvert.SerializeObject(this.PackageDtoQuery));
                info.AddValue(nameof(Recipients), JsonConvert.SerializeObject(this.Recipients));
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
