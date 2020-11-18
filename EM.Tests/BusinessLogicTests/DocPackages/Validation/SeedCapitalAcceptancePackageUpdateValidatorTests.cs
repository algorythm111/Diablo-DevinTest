using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.DocPackages.Validation;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentAssertions;
using FluentValidation.Results;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.DocPackages.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class SeedCapitalAcceptancePackageUpdateValidatorTests
    {
        public static IEnumerable<object[]> ValidationData()
        {
            return data().Select(d => new object[] { d });
            IEnumerable<ValidationObject> data()
            {
                // Invalid recipient link type
                yield return new ValidationObject()
                {
                    Package = new SeedCapitalAcceptancePackage()
                    {
                        Id = 10,
                        CompanyId = 1,
                        Description = "Description",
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
                        Name = "The Name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedTransactions,
                                Email = null,
                                FirstName = null,
                                Id = null,
                                LastName = null,
                                Phone = null,
                                RecipientIndex = 1,
                                Role = RecipientRole.Signer,
                                SignOrder   = 1,
                                Links = new List<ILink>()
                                {
                                    new GrantPackageCodeLink()
                                    {
                                        GrantPackageCodeId = 879,
                                        Id = null,
                                    }
                                },

                            }
                        },
                        Status = default,
                    },
                    OtherPackageGrantPackageCodes = new List<LookupRecipientLinkQuery>()
                    {
                    },
                    ValidationResult = vr =>
                    {
                        vr.IsValid.Should().BeFalse();
                        vr.Errors.Select(e => e.ErrorMessage).Should().BeEquivalentTo(new string[]
                        {
                            "Package type change is not allowed after creation.",
                            "Link type can't be changes after package has been released.",
                            "Package must have a dynamic recipient that links to grant package codes."
                        });
                    }
                };

                // Package not set
                yield return new ValidationObject()
                {
                    Package = new SeedCapitalAcceptancePackage()
                    {
                        Id = null,
                        CompanyId = 1,
                        Description = "Description",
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
                        Name = "The Name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                                Email = null,
                                FirstName = null,
                                Id = null,
                                LastName = null,
                                Phone = null,
                                RecipientIndex = 1,
                                Role = RecipientRole.Signer,
                                SignOrder   = 1,
                                Links = new List<ILink>()
                                {
                                    new GrantPackageCodeLink()
                                    {
                                        GrantPackageCodeId = 879,
                                        Id = null,
                                    }
                                },

                            }
                        },
                        Status = default,
                    },
                    OtherPackageGrantPackageCodes = new List<LookupRecipientLinkQuery>()
                    {
                    },
                    ValidationResult = vr =>
                    {
                        vr.IsValid.Should().BeFalse();
                        vr.Errors.Select(e => e.ErrorMessage).Should().Contain(new string[]
                        {
                            "'Id' must not be empty."
                        });
                    }
                };

                // Non Grant Package Code Link
                yield return new ValidationObject()
                {
                    Package = new SeedCapitalAcceptancePackage()
                    {
                        Id = 10,
                        CompanyId = 1,
                        Description = "Description",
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
                        Name = "The Name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                                Email = null,
                                FirstName = null,
                                Id = null,
                                LastName = null,
                                Phone = null,
                                RecipientIndex = 1,
                                Role = RecipientRole.Signer,
                                SignOrder   = 1,
                                Links = new List<ILink>()
                                {
                                    new EquityHolderLink()
                                    {
                                        EquityHolderId = 879,
                                        Id = null,
                                    }
                                },

                            }
                        },
                        Status = default,
                    },
                    OtherPackageGrantPackageCodes = new List<LookupRecipientLinkQuery>()
                    {
                    },
                    ValidationResult = vr =>
                    {
                        vr.IsValid.Should().BeFalse();
                        vr.Errors.Select(e => e.ErrorMessage).Should().BeEquivalentTo(new string[]
                        {
                            "Package type change is not allowed after creation.",
                            "Link type can't be changes after package has been released.",
                            "Package must be linked to Grant Package Codes."
                        });
                    }
                };

                // No Recipient
                yield return new ValidationObject()
                {
                    Package = new SeedCapitalAcceptancePackage()
                    {
                        Id = 10,
                        CompanyId = 1,
                        Description = "Description",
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
                        Name = "The Name",
                        Recipients = new List<IRecipient>()
                        {
                        },
                        Status = default,
                    },
                    OtherPackageGrantPackageCodes = new List<LookupRecipientLinkQuery>()
                    {
                    },
                    ValidationResult = vr =>
                    {
                        vr.IsValid.Should().BeFalse();
                        vr.Errors.Select(e => e.ErrorMessage).Should().BeEquivalentTo(new string[]
                        {
                            "Package type change is not allowed after creation.",
                            "Link type can't be changes after package has been released.",
                            "Package must have a dynamic recipient that links to grant package codes."
                        });
                    }
                };

                // In use grant package code
                yield return new ValidationObject()
                {
                    Package = new SeedCapitalAcceptancePackage()
                    {
                        Id = 10,
                        CompanyId = 1,
                        Description = "Description",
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
                        Name = "The Name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                                Email = null,
                                FirstName = null,
                                Id = null,
                                LastName = null,
                                Phone = null,
                                RecipientIndex = 1,
                                Role = RecipientRole.Signer,
                                SignOrder   = 1,
                                Links = new List<ILink>()
                                {
                                    new GrantPackageCodeLink()
                                    {
                                        GrantPackageCodeId = 879,
                                        Id = null,
                                    }
                                },

                            }
                        },
                        Status = default,
                    },
                    OtherPackageGrantPackageCodes = new List<LookupRecipientLinkQuery>()
                    {
                        new LookupRecipientLinkQuery()
                        {
                            Id = 879,
                            Description = "gpc",
                            LinkId = 0989,
                            Value = "gpc"
                        }
                    },
                    ValidationResult = vr =>
                    {
                        vr.IsValid.Should().BeFalse();
                        vr.Errors.Select(e => e.ErrorMessage).Should().BeEquivalentTo(new string[]
                        {
                            "Package type change is not allowed after creation.",
                            "Link type can't be changes after package has been released.",
                            "Package contains grant package codes used in other Seed Capital Packages."
                        });
                    }
                };

                // Valid
                yield return new ValidationObject()
                {
                    Package = new SeedCapitalAcceptancePackage()
                    {
                        Id = 10,
                        CompanyId = 1,
                        Description = "Description",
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
                        Name = "The Name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                                Email = null,
                                FirstName = null,
                                Id = null,
                                LastName = null,
                                Phone = null,
                                RecipientIndex = 1,
                                Role = RecipientRole.Signer,
                                SignOrder   = 1,
                                Links = new List<ILink>()
                                {
                                    new GrantPackageCodeLink()
                                    {
                                        GrantPackageCodeId = 879,
                                        Id = null,
                                    }
                                },

                            }
                        },
                        Status = default,
                    },
                    OtherPackageGrantPackageCodes = new List<LookupRecipientLinkQuery>()
                    {
                    },
                    PackageDtoQuery = new PackageDtoQuery()
                    {
                        PackageType = PackageType.SeedCapitalAcceptance
                    },
                    ValidationResult = vr =>
                    {
                        vr.Errors.Should().BeEmpty();
                        vr.IsValid.Should().BeTrue();
                    }
                };

                // Package Type Change
                yield return new ValidationObject()
                {
                    Package = new SeedCapitalAcceptancePackage()
                    {
                        Id = 10,
                        CompanyId = 1,
                        Description = "Description",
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
                        Name = "The Name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                                Email = null,
                                FirstName = null,
                                Id = null,
                                LastName = null,
                                Phone = null,
                                RecipientIndex = 1,
                                Role = RecipientRole.Signer,
                                SignOrder   = 1,
                                Links = new List<ILink>()
                                {
                                    new GrantPackageCodeLink()
                                    {
                                        GrantPackageCodeId = 879,
                                        Id = null,
                                    }
                                },

                            }
                        },
                        Status = default,
                    },
                    OtherPackageGrantPackageCodes = new List<LookupRecipientLinkQuery>()
                    {
                    },
                    PackageDtoQuery = new PackageDtoQuery()
                    {
                        PackageType = PackageType.Signature
                    },
                    ValidationResult = vr =>
                    {
                        vr.IsValid.Should().BeFalse();
                        vr.Errors.Select(e => e.ErrorMessage).Should().BeEquivalentTo(new string[]
                        {
                            "Package type change is not allowed after creation."
                        });
                    }
                };

                // Link Type Change
                yield return new ValidationObject()
                {
                    Package = new SeedCapitalAcceptancePackage()
                    {
                        Id = 10,
                        CompanyId = 1,
                        Description = "Description",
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
                        Name = "The Name",
                        Recipients = new List<IRecipient>()
                        {
                            new DynamicRecipient()
                            {
                                Authentication = RecipientAuth.Portal,
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                                Email = null,
                                FirstName = null,
                                Id = null,
                                LastName = null,
                                Phone = null,
                                RecipientIndex = 1,
                                Role = RecipientRole.Signer,
                                SignOrder   = 1,
                                Links = new List<ILink>()
                                {
                                    new GrantPackageCodeLink()
                                    {
                                        GrantPackageCodeId = 879,
                                        Id = null,
                                    }
                                },

                            }
                        },
                        Status = default,
                    },
                    OtherPackageGrantPackageCodes = new List<LookupRecipientLinkQuery>()
                    {
                    },
                    PackageDtoQuery = new PackageDtoQuery()
                    {
                        PackageType = PackageType.SeedCapitalAcceptance,
                        LinkType = RecipientDynamicType.LinkedGrants
                    },
                    ValidationResult = vr =>
                    {
                        vr.IsValid.Should().BeTrue();
                        vr.Errors.Should().BeEmpty();
                    }
                };
            }
        }

        [Theory]
        [MemberData(nameof(ValidationData))]
        public void Should_Validate(ValidationObject validationObject)
        {
            // Arrange
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.GetLinkedGrantPackageCodeDetailsNotInPackageSeedCapital((int)validationObject.Package.CompanyId, validationObject.Package.Id)
                .Returns(validationObject.OtherPackageGrantPackageCodes);
            if (validationObject.PackageDtoQuery != null && validationObject.Package.Id.HasValue)
            {
                documentManagementRepository.GetPackage(validationObject.Package.CompanyId, validationObject.Package.Id.Value, Arg.Any<IDocumentPackageQueryContainer<PackageDtoQuery>>())
                    .Returns(validationObject.PackageDtoQuery);
            }

            // Act
            SeedCapitalAcceptancePackageUpdateValidator uut = this.CreateUUT(documentManagementRepository);
            ValidationResult result = uut.Validate(validationObject.Package);

            // Assert
            validationObject.ValidationResult(result);
        }

        private SeedCapitalAcceptancePackageUpdateValidator CreateUUT(IDocumentManagementRepository documentManagementRepository)
        {
            return new SeedCapitalAcceptancePackageUpdateValidator(documentManagementRepository);
        }

        public struct ValidationObject
        {
            public SeedCapitalAcceptancePackage Package { get; set; }
            public PackageDtoQuery PackageDtoQuery { get; set; }
            public List<LookupRecipientLinkQuery> OtherPackageGrantPackageCodes { get; set; }
            public Action<ValidationResult> ValidationResult { get; set; }
        }
    }
}
