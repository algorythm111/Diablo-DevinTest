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
    public class SeedCapitalAcceptancePackageCreateValidatorTests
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
                            "Package must have a dynamic recipient that links to grant package codes."
                        });
                    }
                };

                // Package id set
                yield return new ValidationObject()
                {
                    Package = new SeedCapitalAcceptancePackage()
                    {
                        Id = 85,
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
                            "'Id. Value' should be equal to '0'."
                        });
                    }
                };

                // Non Grant Package Code Link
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
                            "Package must be linked to Grant Package Codes."
                        });
                    }
                };

                // No Recipient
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
                            "Package must have a dynamic recipient that links to grant package codes."
                        });
                    }
                };

                // In use grant package code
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
                            "Package contains grant package codes used in other Seed Capital Packages."
                        });
                    }
                };

                // Valid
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

            // Act
            SeedCapitalAcceptancePackageCreateValidator uut = this.CreateUUT(documentManagementRepository);
            ValidationResult result = uut.Validate(validationObject.Package);

            // Assert
            validationObject.ValidationResult(result);
        }

        private SeedCapitalAcceptancePackageCreateValidator CreateUUT(IDocumentManagementRepository documentManagementRepository)
        {
            return new SeedCapitalAcceptancePackageCreateValidator(documentManagementRepository);
        }

        public struct ValidationObject
        {
            public SeedCapitalAcceptancePackage Package { get; set; }
            public List<LookupRecipientLinkQuery> OtherPackageGrantPackageCodes { get; set; }
            public Action<ValidationResult> ValidationResult { get; set; }
        }
    }
}
