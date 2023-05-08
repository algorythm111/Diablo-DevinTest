using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Queries;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.Transactions.Queries;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.Entities.Helpers;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.BusinessLogicTests.Documents
{
    public static class DocumentManagementServiceTestData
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

        public static class GetDocumentPackages
        {
            public static IEnumerable<object[]> GetPackageNameValidationData()
            {
                yield return new object[] {
                    new DistributionPackage()
                    {
                        Description = "The description 2",
                        Documents = new List<Document>(),
                        CompanyId = 0,
                        Id = 2,
                        Name = "Test package name too long more than the 100 character limit, should throw an error and not allow this.",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                SignOrder = 1,
                                Links = new List<ILink> {
                                    new EquityHolderLink
                                    {
                                        Id = 1,
                                        EquityHolderId = 3
                                    }
                                }
                            }
                        },
                        Status = PackageStatus.Released,
                        EffectiveDate = DateTime.Today.AddDays(7),
                        PublicToParticipantPortal = false
                    }
                };
            }

            public static IEnumerable<object[]> GetDistributionPackageData()
            {
                yield return new object[] {
                    new DistributionPackage()
                    {
                        Description = "The description 1",
                        Documents = new List<Document>(),
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Authentication = RecipientAuth.Portal,
                                SignOrder = 1,
                                Links = new List<ILink> {
                                    new EquityHolderLink
                                    {
                                        Id = 1,
                                        EquityHolderId = 3
                                    }
                                }
                            }
                        },
                        Status = PackageStatus.Released,
                        EffectiveDate = DateTime.Today.AddDays(7),
                        PublicToParticipantPortal = false
                    }
                };
            }

            public static IEnumerable<object[]> GetExercisePackageData()
            {
                yield return new object[] {
                    new ExerciseAgreementPackage()
                    {
                        Description = "The description 1",
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Authentication = RecipientAuth.Portal,
                                SignOrder = 1,
                                Links = new List<ILink> {
                                    new GrantPackageCodeLink
                                    {
                                        Id = 0,
                                        GrantPackageCodeId = 1
                                    }
                                },
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes
                            }
                        },
                        Documents = new List<Document> {
                            new Document
                            {
                                UseMergeTags = false,
                                Id = 5,
                                FileName = "test.docx",
                                Name = "test",
                                DocumentIndex = 1,
                                Data = new byte[]{0x0},
                            }
                        },
                        Status = PackageStatus.Released
                    }
                };
            }

            public static IEnumerable<object[]> GetGrantPackageData()
            {
                yield return new object[] {
                    new GrantAcceptancePackage()
                    {
                        Description = "The description 1",
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Authentication = RecipientAuth.Portal,
                                SignOrder = 1,
                                Links = new List<ILink> {
                                    new GrantPackageCodeLink
                                    {
                                        Id = 1,
                                        GrantPackageCodeId = 1
                                    }
                                },
                                DynamicType = RecipientDynamicType.LinkedGrantPackageCodes
                            }
                        },
                        Documents = new List<Document> {
                            new Document
                            {
                                UseMergeTags = false,
                                Id = 5,
                                FileName = "test.docx",
                                Name = "test",
                                DocumentIndex = 1,
                                Data = new byte[]{0x0},
                            }
                        },
                        Status = PackageStatus.Released
                    }
                };
            }

            public static IEnumerable<object[]> GetCertificatePackageData()
            {
                yield return new object[] {
                    new CertificateRepresentationPackage()
                    {
                        Description = "The description 1",
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Links = new List<ILink> {
                                    new SecurityLink
                                    {
                                        Id = 0,
                                        SecurityId = 2
                                    }
                                },
                                Authentication = RecipientAuth.Portal
                            }
                        },
                        Status = PackageStatus.Released,
                        EffectiveDate = DateTime.Today.AddDays(7),
                        Documents = new List<Document> {
                            new Document
                            {
                                UseMergeTags = false,
                                Id = 5,
                                FileName = "test.docx",
                                Name = "test",
                                DocumentIndex = 1,
                                Data = new byte[]{0x0},
                            }
                        }
                    }
                };
            }

            public static IEnumerable<object[]> GetSignaturePackageData()
            {
                yield return new object[] {
                    new SignaturePackage()
                    {
                        Description = "The description 1",
                        Documents = new List<Document>(),
                        CompanyId = 0,
                        Id = 2,
                        Name = "Dist Name Invalid",
                        Recipients = new List<IRecipient> {
                            new DynamicRecipient
                            {
                                Authentication = RecipientAuth.Portal,
                                SignOrder = 1,
                                Links = new List<ILink> {
                                    new EquityHolderLink
                                    {
                                        Id = 1
                                    }
                                }
                            }
                        },
                        Status = PackageStatus.Released,
                    }
                };
            }
        }

        public static class GetEnvelopeEvents
        {
            public static IEnumerable<object[]> FilterData()
            {
                DateTimeOffset now = DateTimeOffset.Now;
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
        }

        private static string SerializeDateTime(DateTime dateTime)
        {
            return JsonConvert.DeserializeObject<string>(JsonConvert.SerializeObject(dateTime));
        }

        private static string SerializeDateTime(DateTimeOffset dateTime)
        {
            return JsonConvert.DeserializeObject<string>(JsonConvert.SerializeObject(dateTime));
        }

        private static FilterData<T> SimpleFilter_String<T>(string testName, string propertyName, Func<string, T> propSetter)
            where T : new()
        {
            var match = propSetter("the Abc thing");
            var noMatch = propSetter("noMatch");
            return new FilterData<T>()
            {
                TestName = testName,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "abc" } } },
                Data = new List<T>() { match, noMatch },
                Expected = new List<T>() { match }
            };
        }

        private static FilterData<T> StringEnumFilter<T>(string testName, string propertyName, Func<string, T> propSetter)
            where T : new()
        {
            var match = propSetter("the Abc thing");
            var noMatch = propSetter("noMatch");
            return new FilterData<T>()
            {
                TestName = testName,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { "the Abc thing" } } },
                Data = new List<T>() { match, noMatch },
                Expected = new List<T>() { match }
            };
        }

        private static IEnumerable<FilterData<T>> DateFilter<T>(string propertyName, Func<DateTime, T> propSetter, string namePrefix = null)
            where T : new()
        {
            var now = DateTime.Now;
            var d1 = propSetter(now);
            var d2 = propSetter(now.AddDays(-2));
            var d3 = propSetter(now.AddDays(2));

            int id = 0;
            yield return new FilterData<T>()
            {
                TestName = namePrefix + nameof(DateFilter) + " " + ++id,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { null, SerializeDateTime(now.AddDays(1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1, d2 }
            };
            yield return new FilterData<T>()
            {
                TestName = namePrefix + nameof(DateFilter) + " " + ++id,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1, d3 }
            };
            yield return new FilterData<T>()
            {
                TestName = namePrefix + nameof(DateFilter) + " " + ++id,
                Filter = new Dictionary<string, List<string>>() { { propertyName.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime(now.AddDays(1)) } } },
                Data = new List<T>() { d1, d2, d3 },
                Expected = new List<T>() { d1 }
            };
        }

        private static IEnumerable<FilterData<T>> GetCommonFilterData<T>(Func<int, T> entityIdSetter)
            where T : LinkedPackageRecipientQuery, new()
        {
            int id = 0;
            DateTimeOffset now = DateTimeOffset.Now;

            // Entity ID
            {
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>() { "2" } } },
                    Data = new List<T>()
                        {
                            entityIdSetter(1),
                            entityIdSetter(2),
                        },
                    Expected = new List<T>()
                        {
                            entityIdSetter(2),
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>() { "3" } } },
                    Data = new List<T>()
                        {
                            entityIdSetter(1),
                            entityIdSetter(2),
                        },
                    Expected = new List<T>()
                    {
                    }
                };
            }

            // Envelope Code
            {
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "2" } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "  2   " } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { " env-2  " } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { " ENV-2   " } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { " ENV   " } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "  2   " } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "3" } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                    {
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "anv" } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                    {
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "env-3" } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                    {
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase(), new List<string>() { "env3" } } },
                    Data = new List<T>()
                        {
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 1} },
                            new T(){ PackageEnvelope = new  PackageEnvelopeQuery(){ SequenceNumber = 2} },
                        },
                    Expected = new List<T>()
                    {
                    }
                };
            }

            // Equity Holder Code
            yield return SimpleFilter_String<T>(nameof(GetCommonFilterData) + " " + ++id, nameof(LinkedRecipientEnvelopeDTO.EquityHolderCode), (v) => new T() { EquityHolder = new EquityHolderQuery() { EquityHolderCode = v } });

            // Display Name
            {
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "abc" } } },
                    Data = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "the Abc thing", FirstName = "", MiddleName = "" } },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "the Abc thing", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "", MiddleName = "the Abc thing"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "nomatch", FirstName = "", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "nomatch", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "", MiddleName = "nomatch"} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "the Abc thing", FirstName = "", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "the Abc thing", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "", MiddleName = "the Abc thing"} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "abc, efg" } } },
                    Data = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "match aBc", FirstName = "eFg match", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "match aBc", MiddleName = "eFg match"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "no match abc", FirstName = "", MiddleName = "efg no match"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "abc no match", FirstName = "efg match", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "match abc", MiddleName = "no match efg"} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "match aBc", FirstName = "eFg match", MiddleName = ""} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "", FirstName = "match aBc", MiddleName = "eFg match"} },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase(), new List<string>() { "abc, efg, hij" } } },
                    Data = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "match aBc", FirstName = "no match efg ", MiddleName = "hij match"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "no match ac", FirstName = "efg", MiddleName = "hij no match"} },
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "no match abc", FirstName = "efg", MiddleName = "hi no match"} },
                        },
                    Expected = new List<T>()
                        {
                            new T(){EquityHolder = new EquityHolderQuery(){ LastName = "match aBc", FirstName = "eFg", MiddleName = "hij match"} },
                        }
                };
            }

            // Status
            {
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString() } } },
                    Data = new List<T>()
                        {
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Completed } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Declined } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Error} },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Invalid } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Pending } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Created } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Released } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Voided } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.WaitingForOthers } },
                        },
                    Expected = new List<T>()
                        {
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Completed } },
                        }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedRecipientEnvelopeDTO.Status).FormatCamelCase(), new List<string>() { EnvelopeStatus.Completed.ToString(), EnvelopeStatus.Voided.ToString() } } },
                    Data = new List<T>()
                        {
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Completed }       },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Declined }        },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Error}            },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Invalid }         },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Pending }         },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Created }      },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Released }        },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.Voided }          },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){ EnvelopeStatus = EnvelopeStatus.WaitingForOthers }},
                        },
                    Expected = new List<T>()
                        {
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.Completed } },
                            new T(){PackageEnvelope = new PackageEnvelopeQuery(){EnvelopeStatus = EnvelopeStatus.Voided } },
                        }
                };
            }

            // Status Date
            {
                foreach (FilterData<T> data in DateFilter<T>(nameof(LinkedRecipientEnvelopeDTO.StatusDate), (d) => new T() { PackageEnvelope = new PackageEnvelopeQuery() { EnvelopeStatusLastModDateTime = d } }))
                {
                    yield return data;
                }
            }
        }

        private static IEnumerable<FilterData<T>> GetCommonGrantFilterData<T>()
            where T : LinkedAwardRecipientEnvelopeQuery, new()
        {
            int id = 0;

            // Grant Date
            {
                foreach (FilterData<T> data in DateFilter<T>(nameof(LinkedGrantEnvelopeDTO.GrantDate), d => new T() { GrantQuery = new GrantQuery() { GrantDate = d } }))
                {
                    yield return data;
                }
            }

            // Grant Number
            yield return SimpleFilter_String<T>(nameof(GetCommonGrantFilterData) + " " + ++id, nameof(LinkedGrantEnvelopeDTO.GrantNumber), v => new T() { GrantQuery = new GrantQuery() { GrantNumber = v } });

            // Grant Package Code
            yield return StringEnumFilter<T>(nameof(GetCommonGrantFilterData) + " " + ++id, nameof(LinkedGrantEnvelopeDTO.GrantPackageCode), v => new T() { GrantQuery = new GrantQuery() { GrantPackageCode = v } });

            // Grant Status
            {
                var awardEnumTranslator = new AwardEnumTranslator();
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonGrantFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString() } } },
                    Data = new string[] { "R", "P", "A", }.Select(gs => new T() { GrantQuery = new GrantQuery() { GrantStatus = gs }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } }).ToList(),
                    Expected = new List<T>()
                    {
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "A" } , PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } },
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonGrantFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString(), GrantStatus.Repriced.ToString() } } },
                    Data = new string[] { "R", "P", "A", }.Select(gs => new T() { GrantQuery = new GrantQuery() { GrantStatus = gs }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } }).ToList(),
                    Expected = new List<T>()
                    {
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "A" }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } },
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "R" }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.StockOption } },
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonGrantFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString() } } },
                    Data = new string[] { "R", "P", "A", }.Select(gs => new T() { GrantQuery = new GrantQuery() { GrantStatus = gs }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward } }).ToList(),
                    Expected = new List<T>()
                    {
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "A" }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward }  },
                    }
                };
                yield return new FilterData<T>()
                {
                    TestName = nameof(GetCommonGrantFilterData) + " " + ++id,
                    Filter = new Dictionary<string, List<string>>() { { nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase(), new List<string>() { GrantStatus.Active.ToString(), GrantStatus.Repriced.ToString() } } },
                    Data = new string[] { "R", "P", "A", }.Select(gs => new T() { GrantQuery = new GrantQuery() { GrantStatus = gs }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward } }).ToList(),
                    Expected = new List<T>()
                    {
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "A" }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward } },
                        new T(){GrantQuery = new GrantQuery(){ GrantStatus = "R" }, PackageRecipientLink = new PackageRecipientLinkQuery() { LinkType = RecipientLinkType.RsAward } },
                    }
                };
            }

            // Grant Type
            {
                var awardEnumTranslator = new AwardEnumTranslator();
                var awardTypes = Enum.GetValues(typeof(AwardType))
                    .OfType<AwardType>()
                    .Where(at => _supportedAwardTypes.Contains(at));
                var awardData = awardTypes
                    .Select(at => new T() { GrantQuery = new GrantQuery() { GrantType = awardEnumTranslator.TranslateAwardType(at) } })
                    .ToList();
                foreach (AwardType at in awardTypes)
                {
                    yield return new FilterData<T>()
                    {
                        TestName = nameof(GetCommonGrantFilterData) + " " + ++id,
                        Filter = new Dictionary<string, List<string>>() { { nameof(LinkedGrantEnvelopeDTO.GrantType).FormatCamelCase(), new List<string>() { at.ToString() } } },
                        Data = awardData,
                        Expected = awardData.Where(ad => ad.GrantQuery.GrantType == awardEnumTranslator.TranslateAwardType(at)).ToList()
                    };
                }
            }

            // Plan Name
            yield return SimpleFilter_String<T>(nameof(GetCommonGrantFilterData) + " " + ++id, nameof(LinkedGrantEnvelopeDTO.PlanName), v => new T() { GrantQuery = new GrantQuery() { PlanName = v } });
        }
    }
}
