using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.DocPackages.Validation;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Documents.Enums;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.DocPackages.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class StandAlonePackageCreateValidatorTests
    {
        public static IEnumerable<object[]> ValidationData()
        {
            return data().Select(d => new object[] { d.standAlonePackage, d.valid, d.errorMessages });

            IEnumerable<(StandAlonePackage standAlonePackage, bool valid, List<string> errorMessages)> data()
            {
                // General empty package
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>(),
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>(),
                        Status = default
                    },
                    false,
                    new List<string>()
                    {
                        "At least one document must be attached.",
                        "Must link to one recipient",
                    }
                );

                // Invalid recipient types
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new CompanyContactRecipient()
                            {
                                Authentication = RecipientAuth.EmailTwoFactor,
                                CompanyContactId = 3,
                                Email = "the email",
                                FirstName = "the first name",
                                Id = 4,
                                LastName = "the last name",
                                Phone = "the phone",
                                RecipientIndex = 5,
                                Role = RecipientRole.Approver,
                                SignOrder = 6,
                            },
                            new EquityHolderRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                Email = "the email eqh",
                                EquityHolderId = 7,
                                FirstName = "the first name eqh",
                                Id = 8,
                                LastName = "the last name eqh",
                                Phone = "the phone",
                                RecipientIndex = 9,
                                Role = RecipientRole.Signer,
                                SignOrder = 10,
                            }
                        },
                        Status = default
                    },
                    false,
                    new List<string>()
                    {
                        "Must link to one recipient",
                    }
                );
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new EquityHolderRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                Email = "the email eqh",
                                EquityHolderId = 7,
                                FirstName = "the first name eqh",
                                Id = 8,
                                LastName = "the last name eqh",
                                Phone = "the phone",
                                RecipientIndex = 9,
                                Role = RecipientRole.Signer,
                                SignOrder = 10,
                            }
                        },
                        Status = default
                    },
                    false,
                    new List<string>()
                    {
                        "Must link to one recipient",
                    }
                );
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new CompanyContactRecipient()
                            {
                                Authentication = RecipientAuth.EmailTwoFactor,
                                CompanyContactId = 3,
                                Email = "the email",
                                FirstName = "the first name",
                                Id = 4,
                                LastName = "the last name",
                                Phone = "the phone",
                                RecipientIndex = 5,
                                Role = RecipientRole.Signer,
                                SignOrder = 6,
                            },
                        },
                        Status = default
                    },
                    false,
                    new List<string>()
                    {
                        "Must link to one recipient",
                    }
                );

                // Invalid link types
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedCompanyContacts,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new CompanyContactLink()
                                    {
                                        CompanyContactId = 18,
                                        Id = 19,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                        },
                        Status = default
                    },
                    false,
                    new List<string>()
                    {
                        "Invalid Link Type",
                    }
                );
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedDistributionGroups,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new DistributionGroupLink()
                                    {
                                        DistributionGroupId = 18,
                                        Id = 19,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                        },
                        Status = default
                    },
                    false,
                    new List<string>()
                    {
                        "Invalid Link Type",
                    }
                );
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new GrantPackageCodeLink()
                                    {
                                        GrantPackageCodeId = 18,
                                        Id = 19,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                        },
                        Status = default
                    },
                    false,
                    new List<string>()
                    {
                        "Invalid Link Type",
                    }
                );
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedPlans,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new PlanLink()
                                    {
                                        StockOptionPlanId = 18,
                                        Id = 19,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                        },
                        Status = default
                    },
                    false,
                    new List<string>()
                    {
                        "Invalid Link Type",
                    }
                );
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedSecurities,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new SecurityLink()
                                    {
                                        SecurityId = 18,
                                        Id = 19,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                        },
                        Status = default
                    },
                    false,
                    new List<string>()
                    {
                        "Invalid Link Type",
                    }
                );

                // Valid Link types but invalid count
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedEquityHolders,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new EquityHolderLink()
                                    {
                                        EquityHolderId = 18,
                                        Id = 19,
                                    },
                                    new EquityHolderLink()
                                    {
                                        EquityHolderId = 20,
                                        Id = 21,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                        },
                        Status = default
                    },
                    false,
                    new List<string>()
                    {
                        "Must link to one recipient",
                    }
                );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new ExerciseLink()
                                    {
                                        ExerciseId = 18,
                                        Id = 19,
                                    },
                                    new ExerciseLink()
                                    {
                                        ExerciseId = 20,
                                        Id = 21,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     false,
                     new List<string>()
                     {
                        "Must link to one recipient",
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrants,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new RsAwardLink()
                                    {
                                        RsAwardId = 18,
                                        Id = 19,
                                    },
                                    new RsAwardLink()
                                    {
                                        RsAwardId = 20,
                                        Id = 21,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     false,
                     new List<string>()
                     {
                        "Must link to one recipient",
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrants,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new StockOptionLink()
                                    {
                                        GrantId = 18,
                                        Id = 19,
                                    },
                                    new StockOptionLink()
                                    {
                                        GrantId = 20,
                                        Id = 21,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     false,
                     new List<string>()
                     {
                        "Must link to one recipient",
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedSecurityIssues,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new SecurityIssueLink()
                                    {
                                        SecurityIssueId = 18,
                                        Id = 19,
                                    },
                                    new SecurityIssueLink()
                                    {
                                        SecurityIssueId = 20,
                                        Id = 21,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     false,
                     new List<string>()
                     {
                        "Must link to one recipient",
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedSeedCapitalIssues,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new SeedCapitalIssueLink()
                                    {
                                        SeedCapitalIssuanceId = 18,
                                        Id = 19,
                                    },
                                    new SeedCapitalIssueLink()
                                    {
                                        SeedCapitalIssuanceId = 20,
                                        Id = 21,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     false,
                     new List<string>()
                     {
                        "Must link to one recipient",
                     }
                 );

                // Valid Link types
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Id = null,
                        IsValid = false,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedEquityHolders,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new EquityHolderLink()
                                    {
                                        EquityHolderId = 18,
                                        Id = 19,
                                    },
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                        },
                        Status = default
                    },
                    true,
                    new List<string>()
                    {
                    }
                );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new ExerciseLink()
                                    {
                                        ExerciseId = 20,
                                        Id = 21,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     true,
                     new List<string>()
                     {
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrants,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new RsAwardLink()
                                    {
                                        RsAwardId = 18,
                                        Id = 19,
                                    },
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     true,
                     new List<string>()
                     {
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrants,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new StockOptionLink()
                                    {
                                        GrantId = 18,
                                        Id = 19,
                                    },
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     true,
                     new List<string>()
                     {
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedSecurityIssues,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new SecurityIssueLink()
                                    {
                                        SecurityIssueId = 20,
                                        Id = 21,
                                    }
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     true,
                     new List<string>()
                     {
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedSeedCapitalIssues,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new SeedCapitalIssueLink()
                                    {
                                        SeedCapitalIssuanceId = 18,
                                        Id = 19,
                                    },
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     true,
                     new List<string>()
                     {
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedTransactions,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new RsEventLink()
                                    {
                                        RsTaxableEventId = 18,
                                        Id = 19,
                                    },
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     true,
                     new List<string>()
                     {
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                            new Document()
                            {
                                CategoryId =   14,
                                ContentLength = 10,
                                ContentType =  "t",
                                Data = new byte[]{ 123, 124 },
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Id = null,
                         IsValid = false,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedTransactions,
                                Email = null,
                                FirstName = null,
                                Id = 11,
                                LastName = null,
                                Links = new List<ILink>()
                                {
                                    new PIURepurchaseLink()
                                    {
                                        StockRepurchaseId = 18,
                                        Id = 19,
                                    },
                                },
                                Phone = null,
                                RecipientIndex = 12,
                                Role = RecipientRole.Signer,
                                SignOrder = 13
                            },
                         },
                         Status = default
                     },
                     true,
                     new List<string>()
                     {
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                             new Document()
                             {
                                 CategoryId = 14,
                                 ContentLength = 10,
                                 ContentType = "t",
                                 Data = new byte[] { 123, 124 },
                                 Description = "desc",
                                 DocId = 15,
                                 DocumentIndex = 16,
                                 FileName = "file name",
                                 Id = 17,
                                 Name = "friendly name",
                                 UseMergeTags = true,
                             }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                Links = new List<ILink>(),
                                DynamicType = RecipientDynamicType.LinkedNone,
                                SignOrder = 13
                            },
                         },
                     },
                     true,
                     new List<string>()
                     {
                     }
                 );
                yield return (
                     new StandAlonePackage()
                     {
                         CompanyId = 1,
                         Description = "the desc",
                         Documents = new List<Document>()
                         {
                             new Document()
                             {
                                 CategoryId = 14,
                                 ContentLength = 10,
                                 ContentType = "t",
                                 Data = new byte[] { 123, 124 },
                                 Description = "desc",
                                 DocId = 15,
                                 DocumentIndex = 16,
                                 FileName = "file name",
                                 Id = 17,
                                 Name = "friendly name",
                                 UseMergeTags = true,
                             }
                         },
                         EffectiveDate = DateTimeOffset.Now,
                         Name = "the name",
                         Recipients = new List<IRecipient>()
                         {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                Links = new List<ILink>()
                                {
                                    new PIURepurchaseLink()
                                    {
                                        StockRepurchaseId = 18,
                                        Id = 19,
                                    },
                                },
                                DynamicType = RecipientDynamicType.LinkedNone,
                                SignOrder = 13
                            },
                         },
                     },
                     false,
                     new List<string>()
                     {
                         "Must not link to any recipients"
                     }
                 );
                yield return (
                    new StandAlonePackage()
                    {
                        CompanyId = 1,
                        Description = "the desc",
                        Documents = new List<Document>()
                        {
                            new Document()
                            {
                                CategoryId = 14,
                                ContentLength = 10,
                                ContentType = "t",
                                Data = new byte[] {123, 124},
                                Description = "desc",
                                DocId = 15,
                                DocumentIndex = 16,
                                FileName = "file name",
                                Id = 17,
                                Name = "friendly name",
                                UseMergeTags = true,
                            }
                        },
                        EffectiveDate = DateTimeOffset.Now,
                        Name = "the name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                Links = new List<ILink>(),
                                DynamicType = RecipientDynamicType.LinkedNone,
                            },
                        },
                    },
                    false,
                    new List<string>()
                    {
                        "'Sign Order' must be greater than '0'."
                    }
                );
            }
        }

        [Theory]
        [MemberData(nameof(ValidationData))]
        public void Should_Validate(StandAlonePackage standAlonePackage, bool valid, List<string> errorMessages)
        {
            // Arrange
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();

            // Act
            var uut = this.CreateUUT(documentManagementRepository);
            var result = uut.Validate(standAlonePackage);

            // Assert
            result.IsValid.Should().Be(valid);
            result.Errors.Select(e => e.ErrorMessage).Should().BeEquivalentTo(errorMessages);
        }

        private StandAlonePackageCreateValidator CreateUUT(IDocumentManagementRepository documentManagementRepository = null)
        {
            return new StandAlonePackageCreateValidator(documentManagementRepository);
        }
    }
}
