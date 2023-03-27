using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.Entities.Awards;
using EM.Entities.Companies;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Lookups;
using EM.Entities.Plans;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using EM.Entities.Users;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace EM.Tests.EntityTests.Repositories
{
    public static class DocumentManagementRepositoryTestData
    {
        public static class GetEnvelopeDocumentLibraryList
        {
            public static IEnumerable<object[]> Should_SelectEnvelopeData()
            {
                return data().Select(x => new object[] { x.envelopeData, x.attachmentId, x.subCode, x.expected }).ToList();
                IEnumerable<(DocumentEnvelopeRecipientLinkDocumentDatas envelopeData, string attachmentId, string subCode, EnvelopeDocumentLibraryDTO expected)> data()
                {
                    var now = DateTimeOffset.Now;
                    yield return toTuple(ConfigureEnvelopeData(e =>
                    {
                    }, now), "abc", null);
                    yield return toTuple(ConfigureEnvelopeData(e =>
                    {
                        e.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType = RecipientLinkType.StockOption;
                        e.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus = EnvelopeStatus.Released;
                    }, now), "abc", "subcode");
                }

                (DocumentEnvelopeRecipientLinkDocumentDatas envelopeData, string attachmentId, string subCode, EnvelopeDocumentLibraryDTO expected) toTuple(DocumentEnvelopeRecipientLinkDocumentDatas envelopeData, string attachmentId, string subCode)
                {
                    return (envelopeData, attachmentId, subCode, Map(envelopeData, attachmentId, subCode));
                }
            }

            public static IEnumerable<object[]> Should_SelectPackageData()
            {
                return datas().Select(x => new object[] { x.packageData, x.attachmentId, x.subCode, x.expected }).ToList();
                IEnumerable<(DocumentPackageRecipientDocumentDatas packageData, string attachmentId, string subCode, EnvelopeDocumentLibraryDTO expected)> datas()
                {
                    var now = DateTimeOffset.Now;
                    yield return toTuple(ConfigurePackageData(x => { }, now), "cda", null);
                    yield return toTuple(ConfigurePackageData(x =>
                    {
                        x.DOCUMENT_PKG_RCPT_LINK = new DocumentPackageRecipientLinkStockOption()
                        {
                            DocumentPackageRecipentDynamic = x.DOCUMENT_PKG_RCPT_LINK.DocumentPackageRecipentDynamic
                        };
                    }, now), "cda", "sub code");
                }

                (DocumentPackageRecipientDocumentDatas packageData, string attachmentId, string subCode, EnvelopeDocumentLibraryDTO expected) toTuple(DocumentPackageRecipientDocumentDatas packageData, string attachmentId, string subCode)
                {
                    return (packageData, attachmentId, subCode, Map(packageData, attachmentId, subCode));
                }
            }

            public static IEnumerable<object[]> Should_FilterData()
            {
                DateTimeOffset now = DateTimeOffset.Now;
                return datas().Select(x => new object[] { x.data, x.filters, x.expected });

                IEnumerable<(List<EnvelopeDocumentLibraryDTO> data,
                    Dictionary<string, List<string>> filters,
                    List<EnvelopeDocumentLibraryDTO> expected)> datas()
                {
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "beta" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "gamma" },
                        },
                        new Dictionary<string, List<string>>()
                        {
                            {nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), new List<string>(){ "B"} }
                        },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){ AttachedIdentifier = "beta" },
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "ALPHA" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "BETA" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "GAMMA" },
                        },
                        new Dictionary<string, List<string>>()
                        {
                            {nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), new List<string>(){ "b"} }
                        },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "BETA" },
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.CompanyContact },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption },
                        },
                        new Dictionary<string, List<string>>()
                        {
                            {nameof(EnvelopeDocumentLibraryDTO.RecipientLinkType).FormatCamelCase(), new List<string>(){ RecipientLinkType.EquityHolder.ToString(), RecipientLinkType.StockOption.ToString()} }
                        },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption },
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "beta" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "gamma" },
                        },
                        new Dictionary<string, List<string>>()
                        {
                            {nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifierSubCode).FormatCamelCase(), new List<string>(){ "B"} }
                        },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){ AttachedIdentifierSubCode = "beta" },
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "ALPHA" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "BETA" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "GAMMA" },
                        },
                        new Dictionary<string, List<string>>()
                        {
                            {nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifierSubCode).FormatCamelCase(), new List<string>(){ "b"} }
                        },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "BETA" },
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "beta" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "gamma" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.CompanyContact },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "ALPHA" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "BETA" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "GAMMA" },
                        },
                        new Dictionary<string, List<string>>()
                        {
                            {nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), new List<string>(){ "b"} },
                            {nameof(EnvelopeDocumentLibraryDTO.RecipientLinkType).FormatCamelCase(), new List<string>(){ RecipientLinkType.EquityHolder.ToString(), RecipientLinkType.StockOption.ToString()} },
                            {nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifierSubCode).FormatCamelCase(), new List<string>(){ "b"} },
                        },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "beta" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "BETA" },
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "beta" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifier = "gamma" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.CompanyContact },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "ALPHA" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "ISO" },
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "GAMMA" },
                        },
                        new Dictionary<string, List<string>>()
                        {
                            {nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), new List<string>(){ "ISO"} },
                            {nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifierSubCode).FormatCamelCase(), new List<string>(){ "ISO" } },
                        },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){AttachedIdentifierSubCode = "ISO" },
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){PackageType = PackageType.StandAlone},
                            new EnvelopeDocumentLibraryDTO(){PackageType = PackageType.ExerciseAgreement},
                            new EnvelopeDocumentLibraryDTO(){PackageType = PackageType.Distribution},
                        },
                        new Dictionary<string, List<string>>()
                        {
                            {nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), new List<string>(){ "Non"} },
                        },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){PackageType = PackageType.StandAlone},
                        });
                    yield return Filter(x => x.Category, x => new EnvelopeDocumentLibraryDTO() { Category = x });
                    yield return Filter(x => x.DocumentCode, x => new EnvelopeDocumentLibraryDTO() { DocumentCode = x });
                    yield return Filter(x => x.DocumentFriendlyName, x => new EnvelopeDocumentLibraryDTO() { DocumentFriendlyName = x });
                    yield return Filter(x => x.EnvelopeCode, x => new EnvelopeDocumentLibraryDTO() { EnvelopeCode = x });
                    foreach (var f in Filter(x => x.EnvelopeStatus, x => new EnvelopeDocumentLibraryDTO() { EnvelopeStatus = x })) yield return f;
                    foreach (var f in Filter(x => x.EnvelopeStatusDate, x => new EnvelopeDocumentLibraryDTO() { EnvelopeStatusDate = x })) yield return f;
                    yield return Filter(x => x.PackageName, x => new EnvelopeDocumentLibraryDTO() { PackageName = x });
                    foreach (var f in Filter(x => x.PackageType, x => new EnvelopeDocumentLibraryDTO() { PackageType = x })) yield return f;
                }
            }

            public static IEnumerable<object[]> Should_SortData()
            {
                DateTimeOffset now = DateTimeOffset.Now;
                return datas().Select(x => new object[] { x.data, x.sortDto, x.expected });

                IEnumerable<(List<EnvelopeDocumentLibraryDTO> data,
                    SortDTO sortDto,
                    List<EnvelopeDocumentLibraryDTO> expected)> datas()
                {
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "a" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "a"},
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "a"},
                        },
                        new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), SortDescending = false },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "a"},
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "a"},
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "a" },
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "gamma" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "beta" },
                        },
                            new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), SortDescending = false },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "beta" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "gamma" },
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "beta" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "omega" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "gamma" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "zulu" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "kapa" },
                        },
                            new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), SortDescending = false },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "gamma" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "omega" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "kapa" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "zulu" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "beta" },
                        });

                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "a" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "a"},
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "a"},
                        },
                        new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), SortDescending = true },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "a" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "a"},
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "a"},
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "gamma" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "beta" },
                        },
                            new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), SortDescending = true },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "gamma" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "beta" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "alpha" },
                        });
                    yield return (
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "beta" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "gamma" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "omega" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "kapa" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "zulu" },
                        },
                            new SortDTO() { SortColumn = nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), SortDescending = true },
                        new List<EnvelopeDocumentLibraryDTO>()
                        {
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "beta" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.StockOption, AttachedIdentifier = "alpha" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "zulu" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.RsAward, AttachedIdentifier = "kapa" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "omega" },
                            new EnvelopeDocumentLibraryDTO(){RecipientLinkType = RecipientLinkType.EquityHolder, AttachedIdentifier = "gamma" },
                        });
                    foreach (var f in Sort(x => x.Category, x => new EnvelopeDocumentLibraryDTO() { Category = x })) yield return f;
                    foreach (var f in Sort(x => x.DocumentCode, x => new EnvelopeDocumentLibraryDTO() { DocumentCode = x })) yield return f;
                    foreach (var f in Sort(x => x.DocumentFriendlyName, x => new EnvelopeDocumentLibraryDTO() { DocumentFriendlyName = x })) yield return f;
                    foreach (var f in Sort(x => x.EnvelopeCode, x => new EnvelopeDocumentLibraryDTO() { EnvelopeCode = x })) yield return f;
                    foreach (var f in Sort(x => x.EnvelopeStatus, x => new EnvelopeDocumentLibraryDTO() { EnvelopeStatus = x })) yield return f;
                    foreach (var f in Sort(x => x.EnvelopeStatusDate, x => new EnvelopeDocumentLibraryDTO() { EnvelopeStatusDate = x })) yield return f;
                    foreach (var f in Sort(x => x.PackageName, x => new EnvelopeDocumentLibraryDTO() { PackageName = x })) yield return f;
                    foreach (var f in Sort(x => x.PackageType, x => new EnvelopeDocumentLibraryDTO() { PackageType = x })) yield return f;
                }
            }

            private static (List<EnvelopeDocumentLibraryDTO> data, Dictionary<string, List<string>> filters, List<EnvelopeDocumentLibraryDTO> expected)
                Filter(Expression<Func<EnvelopeDocumentLibraryDTO, string>> propertySelector, Func<string, EnvelopeDocumentLibraryDTO> propertySetter)
            {
                if (!(propertySelector.Body is MemberExpression me))
                {
                    throw new ArgumentException($"Expression '{propertySelector}' does not refer to a method");
                }

                Func<EnvelopeDocumentLibraryDTO, string> f = propertySelector.Compile();

                var data = new string[] { "b", "c", "a" }.Select(x => propertySetter(x)).ToList();

                return (data,
                   new Dictionary<string, List<string>>() { { me.Member.Name.FormatCamelCase(), new List<string>() { "c" } } },
                   data.Where(d => f(d).ToUpper() == "C").ToList());
            }

            private static IEnumerable<(List<EnvelopeDocumentLibraryDTO> data, Dictionary<string, List<string>> filters, List<EnvelopeDocumentLibraryDTO> expected)>
                Filter<TEnum>(Expression<Func<EnvelopeDocumentLibraryDTO, TEnum>> propertySelector, Func<TEnum, EnvelopeDocumentLibraryDTO> propertySetter)
                where TEnum : Enum
            {
                if (!(propertySelector.Body is MemberExpression me))
                {
                    throw new ArgumentException($"Expression '{propertySelector}' does not refer to a method");
                }

                Func<EnvelopeDocumentLibraryDTO, TEnum> f = propertySelector.Compile();

                IEnumerable<TEnum> enums = Enum.GetValues(typeof(TEnum)).OfType<TEnum>();
                var data = enums.Select(x => propertySetter(x)).ToList();

                return enums.Select(x =>
                    (data,
                   new Dictionary<string, List<string>>() { { me.Member.Name.FormatCamelCase(), new List<string>() { x.ToString() } } },
                   data.Where(d => f(d).Equals(x)).ToList()
                   )
                );
            }

            private static IEnumerable<(List<EnvelopeDocumentLibraryDTO> data, Dictionary<string, List<string>> filters, List<EnvelopeDocumentLibraryDTO> expected)>
                Filter(Expression<Func<EnvelopeDocumentLibraryDTO, DateTimeOffset>> propertySelector, Func<DateTimeOffset, EnvelopeDocumentLibraryDTO> propertySetter)
            {
                if (!(propertySelector.Body is MemberExpression me))
                {
                    throw new ArgumentException($"Expression '{propertySelector}' does not refer to a method");
                }

                Func<EnvelopeDocumentLibraryDTO, DateTimeOffset> f = propertySelector.Compile();

                DateTimeOffset now = DateTimeOffset.Now;
                var dates = new DateTimeOffset[] { now.AddDays(-2), now, now.AddDays(2) };
                var data = dates.Select(x => propertySetter(x)).ToList();

                yield return (data,
                   new Dictionary<string, List<string>>() { { me.Member.Name.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)) } } },
                   data.Where(d => f(d) >= now.AddDays(-1)).ToList()
                );
                yield return (data,
                   new Dictionary<string, List<string>>() { { me.Member.Name.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(1)) } } },
                   data.Where(d => f(d) >= now.AddDays(1)).ToList()
                );
                yield return (data,
                   new Dictionary<string, List<string>>() { { me.Member.Name.FormatCamelCase(), new List<string>() { null, SerializeDateTime(now.AddDays(2)) } } },
                   data.Where(d => f(d) <= now.AddDays(2)).ToList()
                );
                yield return (data,
                   new Dictionary<string, List<string>>() { { me.Member.Name.FormatCamelCase(), new List<string>() { null, SerializeDateTime(now.AddDays(1)) } } },
                   data.Where(d => f(d) <= now.AddDays(1)).ToList()
                );
                yield return (data,
                   new Dictionary<string, List<string>>() { { me.Member.Name.FormatCamelCase(), new List<string>() { SerializeDateTime(now.AddDays(-1)), SerializeDateTime(now.AddDays(1)) } } },
                   data.Where(d => now.AddDays(-1) <= f(d) && f(d) <= now.AddDays(1)).ToList()
                );
            }


            private static IEnumerable<(List<EnvelopeDocumentLibraryDTO> data, SortDTO sortDto, List<EnvelopeDocumentLibraryDTO> expected)>
                Sort(Expression<Func<EnvelopeDocumentLibraryDTO, string>> propertySelector, Func<string, EnvelopeDocumentLibraryDTO> propertySetter)
            {
                if (!(propertySelector.Body is MemberExpression me))
                {
                    throw new ArgumentException($"Expression '{propertySelector}' does not refer to a method");
                }

                Func<EnvelopeDocumentLibraryDTO, string> f = propertySelector.Compile();

                var data = new string[] { "b", "c", "a" }.Select(x => propertySetter(x)).ToList();

                yield return (data,
                   new SortDTO() { SortColumn = me.Member.Name.FormatCamelCase(), SortDescending = false },
                   data.OrderBy(propertySelector.Compile()).ToList());
                yield return (data,
                   new SortDTO() { SortColumn = me.Member.Name.FormatCamelCase(), SortDescending = true },
                   data.OrderByDescending(propertySelector.Compile()).ToList());
            }

            private static IEnumerable<(List<EnvelopeDocumentLibraryDTO> data, SortDTO sortDto, List<EnvelopeDocumentLibraryDTO> expected)>
                Sort<TEnum>(Expression<Func<EnvelopeDocumentLibraryDTO, TEnum>> propertySelector, Func<TEnum, EnvelopeDocumentLibraryDTO> propertySetter)
                where TEnum : Enum
            {
                if (!(propertySelector.Body is MemberExpression me))
                {
                    throw new ArgumentException($"Expression '{propertySelector}' does not refer to a method");
                }

                Func<EnvelopeDocumentLibraryDTO, TEnum> f = propertySelector.Compile();

                IEnumerable<TEnum> enums = Enum.GetValues(typeof(TEnum)).OfType<TEnum>();
                var data = enums.Select(x => propertySetter(x)).ToList();

                return enums.Select(x =>
                    (data,
                    new SortDTO() { SortColumn = me.Member.Name.FormatCamelCase(), SortDescending = false },
                    data.OrderBy(propertySelector.Compile()).ToList()))
                .Concat(enums.Select(x =>
                    (data,
                    new SortDTO() { SortColumn = me.Member.Name.FormatCamelCase(), SortDescending = true },
                    data.OrderByDescending(propertySelector.Compile()).ToList())));
            }

            private static IEnumerable<(List<EnvelopeDocumentLibraryDTO> data, SortDTO sortDto, List<EnvelopeDocumentLibraryDTO> expected)>
                Sort(Expression<Func<EnvelopeDocumentLibraryDTO, DateTimeOffset>> propertySelector, Func<DateTimeOffset, EnvelopeDocumentLibraryDTO> propertySetter)
            {
                if (!(propertySelector.Body is MemberExpression me))
                {
                    throw new ArgumentException($"Expression '{propertySelector}' does not refer to a method");
                }

                Func<EnvelopeDocumentLibraryDTO, DateTimeOffset> f = propertySelector.Compile();

                DateTimeOffset now = DateTimeOffset.Now;
                var dates = new DateTimeOffset[] { now.AddDays(2), now.AddDays(-2), now };
                var data = dates.Select(x => propertySetter(x)).ToList();

                yield return (data,
                    new SortDTO() { SortColumn = me.Member.Name.FormatCamelCase(), SortDescending = false },
                    data.OrderBy(propertySelector.Compile()).ToList());
                yield return (data,
                    new SortDTO() { SortColumn = me.Member.Name.FormatCamelCase(), SortDescending = true },
                    data.OrderByDescending(propertySelector.Compile()).ToList());

            }

            private static DocumentEnvelopeRecipientLinkDocumentDatas ConfigureEnvelopeData(Action<DocumentEnvelopeRecipientLinkDocumentDatas> configure, DateTimeOffset now)
            {
                var data = new DocumentEnvelopeRecipientLinkDocumentDatas()
                {
                    DOCUMENT_ENVELOPE_DOCUMENT = new DOCUMENT_ENVELOPE_DOCUMENT()
                    {
                        EMS_PARTICIPANT_DOCUMENT_Signed = new EMS_PARTICIPANT_DOCUMENT()
                        {
                            DOCID = 11,
                            DOCNUMBER = 875,
                            DOCTITLE = "the title",
                            EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT()
                            {
                                CATEGORY = "the cat",
                                PREFIX = "the pre"
                            },
                        }
                    },
                    DOCUMENT_ENVELOPE_RCPT_LINK = new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        RecipientLinkType = RecipientLinkType.EquityHolder,
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 12,
                                EnvelopeStatus = EnvelopeStatus.Completed,
                                DOCUMENT_PACKAGE = new DocumentPackageSignature()
                                {
                                    DOCUMENTPACKAGEID = 13,
                                    NAME = "the name",
                                },
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 101
                                },
                                DOCUMENT_ENVELOPE_EVENTS = new List<DOCUMENT_ENVELOPE_EVENT>()
                                        {
                                            new DOCUMENT_ENVELOPE_EVENT()
                                            {
                                                EnvelopeEventType = EnvelopeEventType.Created,
                                                TIMESTAMP = now.AddDays(-1)
                                            },
                                            new DOCUMENT_ENVELOPE_EVENT()
                                            {
                                                TIMESTAMP = now.AddDays(2)
                                            },
                                            new DOCUMENT_ENVELOPE_EVENT()
                                            {
                                                TIMESTAMP = now.AddDays(1)
                                            },
                                        }
                            }
                        }
                    }
                };
                configure(data);
                return data;
            }

            private static DocumentPackageRecipientDocumentDatas ConfigurePackageData(Action<DocumentPackageRecipientDocumentDatas> configure, DateTimeOffset now)
            {
                var data = new DocumentPackageRecipientDocumentDatas()
                {
                    DOCUMENT_PACKAGE_DOCUMENT = new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        EMS_PARTICIPANT_DOCUMENT = new EMS_PARTICIPANT_DOCUMENT()
                        {
                            DOCID = 11,
                            DOCNUMBER = 876,
                            DOCTITLE = "the title",
                            EMS_PARTICIPANT_DOCUMENT_CAT = new EMS_PARTICIPANT_DOCUMENT_CAT()
                            {
                                CATEGORY = "the cat",
                                PREFIX = "the pref",
                            }
                        },
                        DOCUMENT_PACKAGE = new DocumentPackageStandAlone()
                        {
                            DOCUMENTPACKAGEID = 12,
                            NAME = "the name",
                            EFFECTIVEDATE = now.AddDays(-2)
                        },
                        LASTMODDATETIME = now.UtcDateTime.AddDays(-1),
                    },
                    DOCUMENT_PKG_RCPT_LINK = new DocumentPackageRecipientLinkEquityHolder()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageStandAlone()
                            {
                                DOCUMENTPACKAGEID = 12,
                                NAME = "the name",
                                EFFECTIVEDATE = now.AddDays(-2)
                            }
                        }
                    }
                };
                configure(data);
                return data;
            }

            private static EnvelopeDocumentLibraryDTO Map(DocumentEnvelopeRecipientLinkDocumentDatas envelopeData, string attachmentId, string subCode)
            {
                return new EnvelopeDocumentLibraryDTO()
                {
                    AttachedIdentifier = attachmentId,
                    AttachedIdentifierSubCode = subCode,
                    Category = envelopeData.DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed.EMS_PARTICIPANT_DOCUMENT_CAT.CATEGORY,
                    DocumentCode = $"{envelopeData.DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX}{envelopeData.DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed.DOCNUMBER:00000000}",
                    DocumentFriendlyName = envelopeData.DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed.DOCTITLE,
                    EnvelopeCode = $"ENV-{envelopeData.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE_RELEASE.COUNTER}",
                    EnvelopeId = (int)envelopeData.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID,
                    EnvelopeStatus = envelopeData.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus,
                    EnvelopeStatusDate = envelopeData.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_ENVELOPE_EVENTS.Max(ee => ee.TIMESTAMP),
                    Id = (int)envelopeData.DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed.DOCID,
                    PackageId = (int)envelopeData.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                    PackageName = envelopeData.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.NAME,
                    PackageType = envelopeData.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.PackageType,
                    RecipientLinkType = envelopeData.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType,
                    CreateDateTime = envelopeData.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_ENVELOPE_EVENTS.FirstOrDefault(x => x.EnvelopeEventType == EnvelopeEventType.Created).TIMESTAMP,
                };
            }

            private static EnvelopeDocumentLibraryDTO Map(DocumentPackageRecipientDocumentDatas packageData, string attachmentId, string subCode)
            {
                return new EnvelopeDocumentLibraryDTO()
                {
                    AttachedIdentifier = attachmentId,
                    AttachedIdentifierSubCode = subCode,
                    Category = packageData.DOCUMENT_PACKAGE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_CAT.CATEGORY,
                    DocumentCode = $"{packageData.DOCUMENT_PACKAGE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX}{packageData.DOCUMENT_PACKAGE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT.DOCNUMBER:00000000}",
                    DocumentFriendlyName = packageData.DOCUMENT_PACKAGE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT.DOCTITLE,
                    EnvelopeCode = null,
                    EnvelopeId = null,
                    EnvelopeStatus = EnvelopeStatus.Uploaded,
                    EnvelopeStatusDate = (packageData.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE as DocumentPackageExtended).EFFECTIVEDATE.Value,
                    Id = (int)packageData.DOCUMENT_PACKAGE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT.DOCID,
                    PackageId = (int)packageData.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                    PackageName = packageData.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE.NAME,
                    PackageType = packageData.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE.PackageType,
                    RecipientLinkType = packageData.DOCUMENT_PKG_RCPT_LINK.RecipientLinkType,
                    CreateDateTime = packageData.DOCUMENT_PACKAGE_DOCUMENT.LASTMODDATETIME,
                };
            }
        }

        public static class GetPackages
        {
            public static IEnumerable<object[]> Should_SelectData()
            {
                return datas().Select(d => new object[] { d.Item1, d.Item2 });
                IEnumerable<(DOCUMENT_PACKAGE, PackageDTO)> datas()
                {
                    yield return Map(new DocumentPackageCertificateRepresentation()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        EFFECTIVEDATE = null,
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageCertificateRepresentation()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        EFFECTIVEDATE = DateTimeOffset.Now.AddDays(2),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageCertificateRepresentation()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        EFFECTIVEDATE = DateTimeOffset.Now.AddDays(-2),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.Released);
                    yield return Map(new DocumentPackageCertificateRepresentation()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                        {
                            new DocumentPackageRecipientDynamic()
                            {
                                RecipientDynamicType = RecipientDynamicType.LinkedGrants
                            }
                        },
                        EFFECTIVEDATE = null,
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);

                    yield return Map(new DocumentPackageDistribution()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        EFFECTIVEDATE = null,
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        PUBLICTOPARTICIPANTPORTAL = "N",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageDistribution()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        EFFECTIVEDATE = DateTimeOffset.Now.AddDays(2),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        PUBLICTOPARTICIPANTPORTAL = "Y",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageDistribution()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        EFFECTIVEDATE = DateTimeOffset.Now.AddDays(-2),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        PUBLICTOPARTICIPANTPORTAL = "N",
                    }, PackageStatus.Released);
                    yield return Map(new DocumentPackageDistribution()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                        {
                            new DocumentPackageRecipientDynamic()
                            {
                                RecipientDynamicType = RecipientDynamicType.LinkedGrants
                            }
                        },
                        EFFECTIVEDATE = null,
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        PUBLICTOPARTICIPANTPORTAL = "N",
                    }, PackageStatus.PendingRelease);

                    yield return Map(new DocumentPackageExerciseAgreement()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        EXERCISEPACKAGECODEID = 23,
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageExerciseAgreement()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                        {
                            new DocumentPackageRecipientDynamic()
                            {
                                RecipientDynamicType = RecipientDynamicType.LinkedGrantPackageCodes
                            }
                        },
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        EXERCISEPACKAGECODEID = 23,
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageExerciseAgreement()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                        {
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                        },
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        EXERCISEPACKAGECODEID = 23,
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageExerciseAgreement()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                        {
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Completed},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Error},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Error},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                        },
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        EXERCISEPACKAGECODEID = 23,
                    }, PackageStatus.Released);

                    yield return Map(new DocumentPackageGrantAcceptance()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        GRANTPACKAGECODEID = 23,
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageGrantAcceptance()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                        {
                            new DocumentPackageRecipientDynamic()
                            {
                                RecipientDynamicType = RecipientDynamicType.LinkedPlans
                            }
                        },
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        GRANTPACKAGECODEID = 23,
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageGrantAcceptance()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                        {
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                        },
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        GRANTPACKAGECODEID = 23,
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageGrantAcceptance()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                        {
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Completed},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Error},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Error},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                        },
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                        GRANTPACKAGECODEID = 23,
                    }, PackageStatus.Released);

                    yield return Map(new DocumentPackageSeedCapitalAcceptance()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageSeedCapitalAcceptance()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                        {
                            new DocumentPackageRecipientDynamic()
                            {
                                RecipientDynamicType = RecipientDynamicType.LinkedSecurities
                            }
                        },
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageSeedCapitalAcceptance()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                        {
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                        },
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageSeedCapitalAcceptance()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                        {
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Completed},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Error},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Error},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                        },
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.Released);

                    yield return Map(new DocumentPackageSignature()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageSignature()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                        {
                            new DocumentPackageRecipientDynamic()
                            {
                                RecipientDynamicType = RecipientDynamicType.LinkedSecurities
                            }
                        },
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageSignature()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                        {
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                        },
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageSignature()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
                        {
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Completed},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Error},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Error},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                            new DOCUMENT_ENVELOPE(){EnvelopeStatus = EnvelopeStatus.Voided},
                        },
                        DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.Released);
                }
            }

            public static IEnumerable<object[]> Should_FilterData()
            {
                return datas().Select(d => new object[] { d });
                IEnumerable<FilterData<PackageDTO>> datas()
                {
                    DateTimeOffset now = DateTimeOffset.Now;
                    yield return FilterData<PackageDTO>.SimpleFilter_String(x => x.Name, x => new PackageDTO() { Name = x });
                    yield return FilterData<PackageDTO>.SimpleFilter_String(x => x.Description, x => new PackageDTO() { Description = x });
                    foreach (FilterData<PackageDTO> x in FilterData<PackageDTO>.SimpleFilter_Enum(x => x.LinkedType, x => new PackageDTO() { LinkedType = x })) yield return x;
                    foreach (FilterData<PackageDTO> x in FilterData<PackageDTO>.SimpleFilter_Enum(x => x.PackageType, x => new PackageDTO() { PackageType = x })) yield return x;
                    foreach (FilterData<PackageDTO> x in FilterData<PackageDTO>.SimpleFilter_Enum(x => x.Status, x => new PackageDTO() { Status = x })) yield return x;
                    yield return FilterData<PackageDTO>.SimpleFilter_Number(x => x.TotalCompleted, x => new PackageDTO() { TotalCompleted = x });
                    yield return FilterData<PackageDTO>.SimpleFilter_Number(x => x.TotalReleased, x => new PackageDTO() { TotalReleased = x });
                    yield return FilterData<PackageDTO>.SimpleFilter_Number(x => x.TotalErrors, x => new PackageDTO() { TotalErrors = x });
                    foreach (FilterData<PackageDTO> x in FilterData<PackageDTO>.SimleFilter_Date(x => x.EffectiveDate, x => new PackageDTO() { EffectiveDate = x })) yield return x;
                }
            }

            public static IEnumerable<object[]> Should_SortData()
            {
                return datas().SelectMany(d => d.Select(d1 => new object[] { d1 }));
                IEnumerable<IEnumerable<SortData<PackageDTO>>> datas()
                {
                    yield return SortData<PackageDTO>.StringSort(x => x.Name, s => new PackageDTO() { Name = s });
                    yield return SortData<PackageDTO>.StringSort(x => x.Description, s => new PackageDTO() { Description = s });
                    yield return SortData<PackageDTO>.EnumSort(x => x.LinkedType, s => new PackageDTO() { LinkedType = s });
                    yield return SortData<PackageDTO>.EnumSort(x => x.PackageType, s => new PackageDTO() { PackageType = s });
                    yield return SortData<PackageDTO>.EnumSort(x => x.Status, s => new PackageDTO() { Status = s });
                    yield return SortData<PackageDTO>.NumberSort(x => x.TotalCompleted, s => new PackageDTO() { TotalCompleted = s });
                    yield return SortData<PackageDTO>.NumberSort(x => x.TotalReleased, s => new PackageDTO() { TotalReleased = s });
                    yield return SortData<PackageDTO>.NumberSort(x => x.TotalErrors, s => new PackageDTO() { TotalErrors = s });
                    yield return SortData<PackageDTO>.DateSort(x => x.EffectiveDate, s => new PackageDTO() { EffectiveDate = s });
                }
            }

            private static (DOCUMENT_PACKAGE, PackageDTO) Map(DOCUMENT_PACKAGE package, PackageStatus packageStatus)
            {
                return (package, new PackageDTO()
                {
                    CompanyId = package.COMPANYID,
                    Description = package.DESCRIPTION,
                    EffectiveDate = (package as DocumentPackageExtended)?.EFFECTIVEDATE,
                    Id = package.DOCUMENTPACKAGEID,
                    LastModDateTime = package.LASTMODDATETIME,
                    LastModUserId = (int?)package.LASTMODUSERID,
                    LinkedType = package.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>().FirstOrDefault()?.RecipientDynamicType,
                    Name = package.NAME,
                    PackageType = package.PackageType,
                    PublicToParticipantPortal = package is DocumentPackageDistribution ? (package as DocumentPackageDistribution).PUBLICTOPARTICIPANTPORTAL == "Y" : (bool?)null,
                    Status = packageStatus,
                    TotalCompleted = package.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Completed),
                    TotalEnvelopeCount = package.DOCUMENT_ENVELOPES.Count(),
                    TotalErrors = package.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Error),
                    TotalReleased = package.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus != EnvelopeStatus.Voided)
                });
            }
        }

        public static class GetEquityHolderEnvelopesByEquityHolder
        {
            public static IEnumerable<object[]> Should_SelectData()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkEquityHolder prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EquityHolderDataContainer entity, LinkedEquityHolderEnvelopeDTO expected)> data()
                {
                    yield return (new DocumentPackageRecipientLinkEquityHolder()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    }, null,
                    new EquityHolderDataContainer()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        }
                    },
                    new LinkedEquityHolderEnvelopeDTO()
                    {
                        Department = null,
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        EquityHolderStatus = "eqh status",
                        ExperienceGroup = null,
                        FirstName = "EQH First",
                        HireDate = null,
                        JobTitle = null,
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.EquityHolder,
                        MiddleName = "EQH Middle",
                        RelationshipToCompany = "eqh relationship",
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                        Subsidiary = null,
                        TerminationDate = null
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new EquityHolderDataContainer()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        Department = new EMS_EQUITYHOLDER_LOOKUP_CATEG() { BS__LOOKUP_VALUE = new Entities.Lookups.BS__LOOKUP_VALUE() { VALUE = "eqh dep" } },
                        ExperienceGroup = new EMS_EQUITYHOLDER_LOOKUP_CATEG() { BS__LOOKUP_VALUE = new Entities.Lookups.BS__LOOKUP_VALUE() { VALUE = "eqh eg" } },
                        JobTitle = new EMS_EQUITYHOLDER_LOOKUP_CATEG() { BS__LOOKUP_VALUE = new Entities.Lookups.BS__LOOKUP_VALUE() { VALUE = "eqh jt" } },
                        SubsidiaryCode = new EMS_EQUITYHOLDER_LOOKUP_CATEG() { BS__LOOKUP_VALUE = new Entities.Lookups.BS__LOOKUP_VALUE() { VALUE = "eqh sub" } },
                    },
                    new LinkedEquityHolderEnvelopeDTO()
                    {
                        Department = "eqh dep",
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        EquityHolderStatus = "eqh status",
                        ExperienceGroup = "eqh eg",
                        FirstName = "EQH First",
                        HireDate = DateTime.Now.Date.AddDays(-100),
                        JobTitle = "eqh jt",
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.EquityHolder,
                        MiddleName = "EQH Middle",
                        RelationshipToCompany = "eqh relationship",
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        Subsidiary = "eqh sub",
                        TerminationDate = DateTime.Now.Date.AddDays(-20)
                    });

                    yield return (new DocumentPackageRecipientLinkEquityHolder()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new EquityHolderDataContainer()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        Department = new EMS_EQUITYHOLDER_LOOKUP_CATEG() { BS__LOOKUP_VALUE = new Entities.Lookups.BS__LOOKUP_VALUE() { VALUE = "eqh dep" } },
                        ExperienceGroup = new EMS_EQUITYHOLDER_LOOKUP_CATEG() { BS__LOOKUP_VALUE = new Entities.Lookups.BS__LOOKUP_VALUE() { VALUE = "eqh eg" } },
                        JobTitle = new EMS_EQUITYHOLDER_LOOKUP_CATEG() { BS__LOOKUP_VALUE = new Entities.Lookups.BS__LOOKUP_VALUE() { VALUE = "eqh jt" } },
                        SubsidiaryCode = new EMS_EQUITYHOLDER_LOOKUP_CATEG() { BS__LOOKUP_VALUE = new Entities.Lookups.BS__LOOKUP_VALUE() { VALUE = "eqh sub" } },
                    },
                    new LinkedEquityHolderEnvelopeDTO()
                    {
                        Department = "eqh dep",
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        EquityHolderStatus = "eqh status",
                        ExperienceGroup = "eqh eg",
                        FirstName = "EQH First",
                        HireDate = DateTime.Now.Date.AddDays(-100),
                        JobTitle = "eqh jt",
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.EquityHolder,
                        MiddleName = "EQH Middle",
                        RelationshipToCompany = "eqh relationship",
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        Subsidiary = "eqh sub",
                        TerminationDate = DateTime.Now.Date.AddDays(-20)
                    });
                }
            }
        }

        public static class GetLinkedGrantsEnvelopesByGrant
        {
            public static IEnumerable<object[]> Should_SelectData_StockOption()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkStockOption prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, BS__EMS_OPTION_GRANT entity, LinkedGrantEnvelopeDTO expected)> data()
                {
                    yield return (new DocumentPackageRecipientLinkStockOption()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    }, null,
                    new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        GRANTDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTID = 5,
                        GRANTNUMBER = "15",
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        }
                    },
                    new LinkedGrantEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.StockOption,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        GRANTDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTID = 5,
                        GRANTNUMBER = "15",
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        }
                    },
                    new LinkedGrantEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.StockOption,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });

                    yield return (new DocumentPackageRecipientLinkStockOption()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        GRANTDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTID = 5,
                        GRANTNUMBER = "15",
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        }
                    },
                    new LinkedGrantEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Cancelled.ToString(),
                        GrantType = AwardType.NQSO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.StockOption,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });
                }
            }
            public static IEnumerable<object[]> Should_SelectData_RsAward()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkStockOption prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_RS_AWARD entity, LinkedGrantEnvelopeDTO expected)> data()
                {
                    yield return (new DocumentPackageRecipientLinkStockOption()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    }, null,
                    new EMS_RS_AWARD()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        AWARDDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        },
                        RSAWARDID = 5,
                        AWARDNUMBER = "15"
                    },
                    new LinkedGrantEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsAward,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new EMS_RS_AWARD()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        AWARDDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        },
                        RSAWARDID = 5,
                        AWARDNUMBER = "15"
                    },
                    new LinkedGrantEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsAward,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });

                    yield return (new DocumentPackageRecipientLinkStockOption()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new EMS_RS_AWARD()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        AWARDDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        },
                        RSAWARDID = 5,
                        AWARDNUMBER = "15"
                    },
                    new LinkedGrantEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Cancelled.ToString(),
                        GrantType = AwardType.NQSO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsAward,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });
                }
            }
        }

        public static class GetLinkedGrantsEnvelopesByPlan
        {
            public static IEnumerable<object[]> Should_SelectData_StockOption()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkPlan prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, BS__EMS_OPTION_GRANT entity, LinkedPlanEnvelopeDTO expected)> data()
                {
                    yield return (new DocumentPackageRecipientLinkPlan()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    }, null,
                    new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        GRANTDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTID = 5,
                        GRANTNUMBER = "15",
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        }
                    },
                    new LinkedPlanEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.StockOption,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        SequenceNumber = 56,
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        GRANTDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTID = 5,
                        GRANTNUMBER = "15",
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        }
                    },
                    new LinkedPlanEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.StockOption,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        SequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });

                    yield return (new DocumentPackageRecipientLinkPlan()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        GRANTDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTID = 5,
                        GRANTNUMBER = "15",
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        }
                    },
                    new LinkedPlanEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Cancelled.ToString(),
                        GrantType = AwardType.NQSO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.StockOption,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        SequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });
                }
            }
            public static IEnumerable<object[]> Should_SelectData_RsAward()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkPlan prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_RS_AWARD entity, LinkedPlanEnvelopeDTO expected)> data()
                {
                    yield return (new DocumentPackageRecipientLinkPlan()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,
                        }
                    }, null,
                    new EMS_RS_AWARD()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        AWARDDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56,
                        },
                        RSAWARDID = 5,
                        AWARDNUMBER = "15"
                    },
                    new LinkedPlanEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsAward,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        SequenceNumber = 56,
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new EMS_RS_AWARD()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        AWARDDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        },
                        RSAWARDID = 5,
                        AWARDNUMBER = "15"
                    },
                    new LinkedPlanEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsAward,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        SequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });

                    yield return (new DocumentPackageRecipientLinkPlan()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new EMS_RS_AWARD()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        AWARDDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        },
                        RSAWARDID = 5,
                        AWARDNUMBER = "15"
                    },
                    new LinkedPlanEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Cancelled.ToString(),
                        GrantType = AwardType.NQSO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsAward,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        SequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });
                }
            }
        }

        public static class GetLinkedGrantsEnvelopesByGrantPackageCode
        {
            public static IEnumerable<object[]> Should_SelectData_StockOption()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkGrantPackageCode prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, BS__EMS_OPTION_GRANT entity, LinkedGrantPackageCodeEnvelopeDTO expected)> data()
                {
                    yield return (new DocumentPackageRecipientLinkGrantPackageCode()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    }, null,
                    new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        GRANTDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTID = 5,
                        GRANTNUMBER = "15",
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        }
                    },
                    new LinkedGrantPackageCodeEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.StockOption,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        GRANTDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTID = 5,
                        GRANTNUMBER = "15",
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        }
                    },
                    new LinkedGrantPackageCodeEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.StockOption,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });

                    yield return (new DocumentPackageRecipientLinkGrantPackageCode()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        GRANTDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTID = 5,
                        GRANTNUMBER = "15",
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        }
                    },
                    new LinkedGrantPackageCodeEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Cancelled.ToString(),
                        GrantType = AwardType.NQSO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.StockOption,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });
                }
            }
            public static IEnumerable<object[]> Should_SelectData_RsAward()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkGrantPackageCode prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_RS_AWARD entity, LinkedGrantPackageCodeEnvelopeDTO expected)> data()
                {
                    yield return (new DocumentPackageRecipientLinkGrantPackageCode()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,
                        }
                    }, null,
                    new EMS_RS_AWARD()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        AWARDDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56,
                        },
                        RSAWARDID = 5,
                        AWARDNUMBER = "15"
                    },
                    new LinkedGrantPackageCodeEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsAward,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new EMS_RS_AWARD()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        AWARDDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        },
                        RSAWARDID = 5,
                        AWARDNUMBER = "15"
                    },
                    new LinkedGrantPackageCodeEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsAward,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });

                    yield return (new DocumentPackageRecipientLinkGrantPackageCode()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new EMS_RS_AWARD()
                    {
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 5,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last"
                        },
                        AWARDDATE = DateTime.Now.Date.AddDays(-100),
                        GRANTPACKAGECODEID = 111,
                        BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                        {
                            STOCKOPTIONPLANID = 89,
                            STOCKOPTIONPLANNAME = "The Plan",
                            SEQUENCENUM = 56
                        },
                        RSAWARDID = 5,
                        AWARDNUMBER = "15"
                    },
                    new LinkedGrantPackageCodeEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Cancelled.ToString(),
                        GrantType = AwardType.NQSO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsAward,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });
                }
            }
        }

        public static class GetLinkedCompanyContactsEnvelopesByDistributionGroup
        {
            public static IEnumerable<object[]> Should_SelectData()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkDistributionGroup prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, COMPANY_CONTACT entity, LinkedDistributionGroupEnvelopeDTO expected)> data()
                {
                    // Equity Holder
                    yield return (new DocumentPackageRecipientLinkDistributionGroup()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    null,
                    new COMPANY_CONTACT()
                    {
                        ID = 5,
                        EquityHolder = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 115,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last",
                            BS__EMS_COMPANY = new BS__EMS_COMPANY()
                            {
                                COMPANYNAME = "eqh company"
                            }
                        }
                    },
                    new LinkedDistributionGroupEnvelopeDTO()
                    {
                        CompanyName = "eqh company",
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.CompanyContact,
                        MiddleName = "EQH Middle",
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                        Title = null,
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new COMPANY_CONTACT()
                    {
                        ID = 5,
                        EquityHolder = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 115,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last",
                            BS__EMS_COMPANY = new BS__EMS_COMPANY()
                            {
                                COMPANYNAME = "eqh company"
                            }
                        }
                    },
                    new LinkedDistributionGroupEnvelopeDTO()
                    {
                        CompanyName = "eqh company",
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.CompanyContact,
                        MiddleName = "EQH Middle",
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        Title = "eqh title"
                    });

                    yield return (new DocumentPackageRecipientLinkDistributionGroup()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,
                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new COMPANY_CONTACT()
                    {
                        ID = 5,
                        EquityHolder = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 115,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last",
                            BS__EMS_COMPANY = new BS__EMS_COMPANY()
                            {
                                COMPANYNAME = "eqh company"
                            }
                        }
                    },
                    new LinkedDistributionGroupEnvelopeDTO()
                    {
                        CompanyName = "eqh company",
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.CompanyContact,
                        MiddleName = "EQH Middle",
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        Title = null,
                    });

                    // Contact Info 
                    yield return (new DocumentPackageRecipientLinkDistributionGroup()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    null,
                    new COMPANY_CONTACT()
                    {
                        ID = 5,
                        ContactInfo = new BS__EMS_CONTACT_INFO()
                        {
                            FIRSTNAME = "CI First",
                            MIDDLEINITIAL = "CI Middle",
                            LASTNAME = "CI Last",
                        },
                    },
                    new LinkedDistributionGroupEnvelopeDTO()
                    {
                        CompanyName = null,
                        DisplayName = "CI Last, CI First CI Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = null,
                        FirstName = "CI First",
                        LastName = "CI Last",
                        LinkType = RecipientLinkType.CompanyContact,
                        MiddleName = "CI Middle",
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                        Title = null,
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new COMPANY_CONTACT()
                    {
                        ID = 5,
                        ContactInfo = new BS__EMS_CONTACT_INFO()
                        {
                            FIRSTNAME = "CI First",
                            MIDDLEINITIAL = "CI Middle",
                            LASTNAME = "CI Last",
                        },
                        COMPANYNAME = "ci company",
                        JobTitleLookupValue = new BS__LOOKUP_VALUE()
                        {
                            VALUE = "ci title"
                        }
                    },
                    new LinkedDistributionGroupEnvelopeDTO()
                    {
                        CompanyName = "ci company",
                        DisplayName = "CI Last, CI First CI Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = null,
                        FirstName = "CI First",
                        LastName = "CI Last",
                        LinkType = RecipientLinkType.CompanyContact,
                        MiddleName = "CI Middle",
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        Title = "ci title",
                    });

                    yield return (new DocumentPackageRecipientLinkDistributionGroup()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,
                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new COMPANY_CONTACT()
                    {
                        ID = 5,
                        ContactInfo = new BS__EMS_CONTACT_INFO()
                        {
                            FIRSTNAME = "CI First",
                            MIDDLEINITIAL = "CI Middle",
                            LASTNAME = "CI Last",
                        },
                        COMPANYNAME = "ci company",
                        JobTitleLookupValue = new BS__LOOKUP_VALUE()
                        {
                            VALUE = "ci title"
                        }
                    },
                    new LinkedDistributionGroupEnvelopeDTO()
                    {
                        CompanyName = "ci company",
                        DisplayName = "CI Last, CI First CI Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = null,
                        FirstName = "CI First",
                        LastName = "CI Last",
                        LinkType = RecipientLinkType.CompanyContact,
                        MiddleName = "CI Middle",
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        Title = "ci title",
                    });
                }
            }
        }

        public static class GetLinkedTransactionEnvelopesByTransaction
        {
            public static IEnumerable<object[]> Should_SelectData_StockOptionExercise()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkExercise prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, BS__EMS_STOCK_OPTION_EXERCISE entity, LinkedTransactionEnvelopeDTO expected)> data()
                {
                    yield return (new DocumentPackageRecipientLinkExercise()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENTPACKAGEID = 81,
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    null,
                    new BS__EMS_STOCK_OPTION_EXERCISE()
                    {
                        EXERCISEID = 5,
                        BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                        {
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                FIRSTNAME = "EQH First",
                                MIDDLENAME = "EQH Middle",
                                LASTNAME = "EQH Last",
                                EQUITYHOLDERCODE = "eqh code",
                            },
                            GRANTDATE = DateTime.Now.Date.AddDays(-100),
                            BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                            {
                                STOCKOPTIONPLANID = 89,
                                STOCKOPTIONPLANNAME = "The Plan",
                                SEQUENCENUM = 56,
                            },
                            GRANTID = 7,
                            GRANTNUMBER = "15",
                            GRANTPACKAGECODEID = 1008
                        },
                        EXERCISEDATE = DateTime.Now.Date.AddDays(-105),
                        EXERCISESEQUENCENO = 80,
                        SHARESEXERCISED = 100,
                    },
                    new LinkedTransactionEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.Exercise,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                        GrantId = 7,
                        PackageId = 81,
                        TransactionDate = DateTime.Now.Date.AddDays(-105),
                        TransactionId = 5,
                        TransactionSequenceNumber = 80,
                        TransactionShares = 100,
                        TransactionStatus = TransactionStatus.Committed.ToString(),
                        TransactionType = TransactionType.OptionExercise.ToString(),
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                },
                                DOCUMENT_PACKAGE = new DocumentPackageSignature()
                                {
                                    DOCUMENTPACKAGEID = 81
                                }
                            }
                        }
                    },
                    new BS__EMS_STOCK_OPTION_EXERCISE()
                    {
                        EXERCISEID = 5,
                        BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                        {
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                FIRSTNAME = "EQH First",
                                MIDDLENAME = "EQH Middle",
                                LASTNAME = "EQH Last",
                                EQUITYHOLDERCODE = "eqh code",
                            },
                            GRANTDATE = DateTime.Now.Date.AddDays(-100),
                            BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                            {
                                STOCKOPTIONPLANID = 89,
                                STOCKOPTIONPLANNAME = "The Plan",
                                SEQUENCENUM = 56,
                            },
                            GRANTID = 7,
                            GRANTNUMBER = "15",
                            GRANTPACKAGECODEID = 1008
                        },
                        EXERCISEDATE = DateTime.Now.Date.AddDays(-105),
                        EXERCISESEQUENCENO = 80,
                        SHARESEXERCISED = 100,
                    },
                    new LinkedTransactionEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.Exercise,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        GrantId = 7,
                        PackageId = 81,
                        TransactionDate = DateTime.Now.Date.AddDays(-105),
                        TransactionId = 5,
                        TransactionSequenceNumber = 80,
                        TransactionShares = 100,
                        TransactionStatus = TransactionStatus.Committed.ToString(),
                        TransactionType = TransactionType.OptionExercise.ToString(),
                    });

                    yield return (new DocumentPackageRecipientLinkExercise()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                                DOCUMENTPACKAGEID = 81
                            },
                            RecipientAuth = RecipientAuth.Portal,
                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                },
                                DOCUMENT_PACKAGE = new DocumentPackageSignature()
                                {
                                    DOCUMENTPACKAGEID = 81
                                }
                            }
                        }
                    },
                    new BS__EMS_STOCK_OPTION_EXERCISE()
                    {
                        EXERCISEID = 5,
                        BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                        {
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                FIRSTNAME = "EQH First",
                                MIDDLENAME = "EQH Middle",
                                LASTNAME = "EQH Last",
                                EQUITYHOLDERCODE = "eqh code",
                            },
                            GRANTDATE = DateTime.Now.Date.AddDays(-100),
                            BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                            {
                                STOCKOPTIONPLANID = 89,
                                STOCKOPTIONPLANNAME = "The Plan",
                                SEQUENCENUM = 56,
                            },
                            GRANTID = 7,
                            GRANTNUMBER = "15",
                            GRANTPACKAGECODEID = 1008
                        },
                        EXERCISEDATE = DateTime.Now.Date.AddDays(-105),
                        EXERCISESEQUENCENO = 80,
                        SHARESEXERCISED = 100,
                    },
                    new LinkedTransactionEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Cancelled.ToString(),
                        GrantType = AwardType.NQSO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.Exercise,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        GrantId = 7,
                        PackageId = 81,
                        TransactionDate = DateTime.Now.Date.AddDays(-105),
                        TransactionId = 5,
                        TransactionSequenceNumber = 80,
                        TransactionShares = 100,
                        TransactionStatus = TransactionStatus.Committed.ToString(),
                        TransactionType = TransactionType.OptionExercise.ToString(),
                    });
                }
            }
            public static IEnumerable<object[]> Should_SelectData_RsEvent()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkRsEvent prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_RS_TAXABLE_EVENT entity, LinkedTransactionEnvelopeDTO expected)> data()
                {
                    yield return (new DocumentPackageRecipientLinkRsEvent()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENTPACKAGEID = 81,
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    null,
                    new EMS_RS_TAXABLE_EVENT()
                    {
                        RSTAXABLEEVENTID = 5,
                        EMS_RS_AWARD = new EMS_RS_AWARD()
                        {
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                FIRSTNAME = "EQH First",
                                MIDDLENAME = "EQH Middle",
                                LASTNAME = "EQH Last",
                                EQUITYHOLDERCODE = "eqh code",
                            },
                            AWARDDATE = DateTime.Now.Date.AddDays(-100),
                            BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                            {
                                STOCKOPTIONPLANID = 89,
                                STOCKOPTIONPLANNAME = "The Plan",
                                SEQUENCENUM = 56,
                            },
                            RSAWARDID = 7,
                            AWARDNUMBER = "15",
                            GRANTPACKAGECODEID = 1008
                        },
                        EVENTDATE = DateTime.Now.Date.AddDays(-105),
                        SHARESTAXED = 100,
                    },
                    new LinkedTransactionEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.RSA.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsEvent,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                        GrantId = 7,
                        PackageId = 81,
                        TransactionDate = DateTime.Now.Date.AddDays(-105),
                        TransactionId = 5,
                        TransactionSequenceNumber = null,
                        TransactionShares = 100,
                        TransactionStatus = null,
                        TransactionType = TransactionType.OptionExercise.ToString(),
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                },
                                DOCUMENT_PACKAGE = new DocumentPackageSignature()
                                {
                                    DOCUMENTPACKAGEID = 81
                                }
                            }
                        }
                    },
                    new EMS_RS_TAXABLE_EVENT()
                    {
                        RSTAXABLEEVENTID = 5,
                        EMS_RS_AWARD = new EMS_RS_AWARD()
                        {
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                FIRSTNAME = "EQH First",
                                MIDDLENAME = "EQH Middle",
                                LASTNAME = "EQH Last",
                                EQUITYHOLDERCODE = "eqh code",
                            },
                            AWARDDATE = DateTime.Now.Date.AddDays(-100),
                            BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                            {
                                STOCKOPTIONPLANID = 89,
                                STOCKOPTIONPLANNAME = "The Plan",
                                SEQUENCENUM = 56,
                            },
                            RSAWARDID = 7,
                            AWARDNUMBER = "15",
                            GRANTPACKAGECODEID = 1008
                        },
                        EVENTDATE = DateTime.Now.Date.AddDays(-105),
                        SHARESTAXED = 100,
                    },
                    new LinkedTransactionEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsEvent,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        GrantId = 7,
                        PackageId = 81,
                        TransactionDate = DateTime.Now.Date.AddDays(-105),
                        TransactionId = 5,
                        TransactionSequenceNumber = null,
                        TransactionShares = 100,
                        TransactionStatus = null,
                        TransactionType = TransactionType.OptionExercise.ToString(),
                    });

                    yield return (new DocumentPackageRecipientLinkRsEvent()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                                DOCUMENTPACKAGEID = 81
                            },
                            RecipientAuth = RecipientAuth.Portal,
                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                },
                                DOCUMENT_PACKAGE = new DocumentPackageSignature()
                                {
                                    DOCUMENTPACKAGEID = 81
                                }
                            }
                        }
                    },
                    new EMS_RS_TAXABLE_EVENT()
                    {
                        RSTAXABLEEVENTID = 5,
                        EMS_RS_AWARD = new EMS_RS_AWARD()
                        {
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                FIRSTNAME = "EQH First",
                                MIDDLENAME = "EQH Middle",
                                LASTNAME = "EQH Last",
                                EQUITYHOLDERCODE = "eqh code",
                            },
                            AWARDDATE = DateTime.Now.Date.AddDays(-100),
                            BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                            {
                                STOCKOPTIONPLANID = 89,
                                STOCKOPTIONPLANNAME = "The Plan",
                                SEQUENCENUM = 56,
                            },
                            RSAWARDID = 7,
                            AWARDNUMBER = "15",
                            GRANTPACKAGECODEID = 1008
                        },
                        EVENTDATE = DateTime.Now.Date.AddDays(-105),
                        SHARESTAXED = 100,
                    },
                    new LinkedTransactionEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Cancelled.ToString(),
                        GrantType = AwardType.NQSO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.RsEvent,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        GrantId = 7,
                        PackageId = 81,
                        TransactionDate = DateTime.Now.Date.AddDays(-105),
                        TransactionId = 5,
                        TransactionSequenceNumber = null,
                        TransactionShares = 100,
                        TransactionStatus = null,
                        TransactionType = TransactionType.OptionExercise.ToString(),
                    });
                }
            }
            public static IEnumerable<object[]> Should_SelectData_PIU()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkPIURepurchase prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_STOCK_REPURCHASE entity, LinkedTransactionEnvelopeDTO expected)> data()
                {
                    yield return (new DocumentPackageRecipientLinkPIURepurchase()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENTPACKAGEID = 81,
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,

                        }
                    },
                    null,
                    new EMS_STOCK_REPURCHASE()
                    {
                        ID = 5,
                        EMS_RS_AWARD = new EMS_RS_AWARD()
                        {
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                FIRSTNAME = "EQH First",
                                MIDDLENAME = "EQH Middle",
                                LASTNAME = "EQH Last",
                                EQUITYHOLDERCODE = "eqh code",
                            },
                            AWARDDATE = DateTime.Now.Date.AddDays(-100),
                            BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                            {
                                STOCKOPTIONPLANID = 89,
                                STOCKOPTIONPLANNAME = "The Plan",
                                SEQUENCENUM = 56,
                            },
                            RSAWARDID = 7,
                            AWARDNUMBER = "15",
                            GRANTPACKAGECODEID = 1008
                        },
                        REPURCHASEDATE = DateTime.Now.Date.AddDays(-105),
                        SHARESREPURCHASED = 100,
                    },
                    new LinkedTransactionEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.RSA.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.PIURepurchase,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                        GrantId = 7,
                        PackageId = 81,
                        TransactionDate = DateTime.Now.Date.AddDays(-105),
                        TransactionId = 5,
                        TransactionSequenceNumber = null,
                        TransactionShares = 100,
                        TransactionStatus = null,
                        TransactionType = TransactionType.OptionExercise.ToString(),
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                },
                                DOCUMENT_PACKAGE = new DocumentPackageSignature()
                                {
                                    DOCUMENTPACKAGEID = 81
                                }
                            }
                        }
                    },
                    new EMS_STOCK_REPURCHASE()
                    {
                        ID = 5,
                        EMS_RS_AWARD = new EMS_RS_AWARD()
                        {
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                FIRSTNAME = "EQH First",
                                MIDDLENAME = "EQH Middle",
                                LASTNAME = "EQH Last",
                                EQUITYHOLDERCODE = "eqh code",
                            },
                            AWARDDATE = DateTime.Now.Date.AddDays(-100),
                            BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                            {
                                STOCKOPTIONPLANID = 89,
                                STOCKOPTIONPLANNAME = "The Plan",
                                SEQUENCENUM = 56,
                            },
                            RSAWARDID = 7,
                            AWARDNUMBER = "15",
                            GRANTPACKAGECODEID = 1008
                        },
                        REPURCHASEDATE = DateTime.Now.Date.AddDays(-105),
                        SHARESREPURCHASED = 100,
                    },
                    new LinkedTransactionEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Active.ToString(),
                        GrantType = AwardType.ISO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.PIURepurchase,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        GrantId = 7,
                        PackageId = 81,
                        TransactionDate = DateTime.Now.Date.AddDays(-105),
                        TransactionId = 5,
                        TransactionSequenceNumber = null,
                        TransactionShares = 100,
                        TransactionStatus = null,
                        TransactionType = TransactionType.OptionExercise.ToString(),
                    });

                    yield return (new DocumentPackageRecipientLinkPIURepurchase()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSignature()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                                DOCUMENTPACKAGEID = 81
                            },
                            RecipientAuth = RecipientAuth.Portal,
                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                },
                                DOCUMENT_PACKAGE = new DocumentPackageSignature()
                                {
                                    DOCUMENTPACKAGEID = 81
                                }
                            }
                        }
                    },
                    new EMS_STOCK_REPURCHASE()
                    {
                        ID = 5,
                        EMS_RS_AWARD = new EMS_RS_AWARD()
                        {
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                FIRSTNAME = "EQH First",
                                MIDDLENAME = "EQH Middle",
                                LASTNAME = "EQH Last",
                                EQUITYHOLDERCODE = "eqh code",
                            },
                            AWARDDATE = DateTime.Now.Date.AddDays(-100),
                            BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN()
                            {
                                STOCKOPTIONPLANID = 89,
                                STOCKOPTIONPLANNAME = "The Plan",
                                SEQUENCENUM = 56,
                            },
                            RSAWARDID = 7,
                            AWARDNUMBER = "15",
                            GRANTPACKAGECODEID = 1008
                        },
                        REPURCHASEDATE = DateTime.Now.Date.AddDays(-105),
                        SHARESREPURCHASED = 100,
                    },
                    new LinkedTransactionEnvelopeDTO()
                    {
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantDate = DateTime.Now.Date.AddDays(-100),
                        GrantNumber = "15",
                        GrantPackageCode = "gpc1",
                        GrantStatus = GrantStatus.Cancelled.ToString(),
                        GrantType = AwardType.NQSO.ToString(),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.PIURepurchase,
                        MiddleName = "EQH Middle",
                        PlanId = 89,
                        PlanName = "The Plan",
                        PlanSequenceNumber = 56,
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                        GrantId = 7,
                        PackageId = 81,
                        TransactionDate = DateTime.Now.Date.AddDays(-105),
                        TransactionId = 5,
                        TransactionSequenceNumber = null,
                        TransactionShares = 100,
                        TransactionStatus = null,
                        TransactionType = TransactionType.OptionExercise.ToString(),
                    });
                }
            }
        }

        public static class GetLinkedSeedCapitalIssueEnvelopesByGrantPackageCodeForSeedCapitalAcceptance
        {
            public static IEnumerable<object[]> Should_SelectData()
            {
                return data().Select(x => new object[] { x.prl, x.erl, x.entity, x.expected });

                IEnumerable<(DocumentPackageRecipientLinkGrantPackageCode prl, DOCUMENT_ENVELOPE_RCPT_LINK erl, EMS_SEEDCAPITAL_SECURITY_ISSUE entity, LinkedSeedCapitalIssuanceEnvelopeDTO expected)> data()
                {
                    // Equity Holder
                    yield return (new DocumentPackageRecipientLinkGrantPackageCode()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSeedCapitalAcceptance()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,
                        }
                    },
                    null,
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                    {
                        ID = 5,
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 115,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last",
                        },
                        BS__EMS_SECURITIES = new BS__EMS_SECURITIES()
                        {
                            SECURITYNAME = "conv sec name"
                        },
                        DEBTIDNUMBER = "debt id number",
                        DEBTISSUED = 852,
                        GRANTACTIONSETUPCODE = (int)GrantActionSetup.None,
                        GRANTPKGCODE = 10008,
                        ISSUEDATE = DateTime.Now.Date.AddDays(-103),
                        EmsSeedCapital = new EmsSeedCapital()
                        {
                            SecurityName = "seed cap security name"
                        }
                    },
                    new LinkedSeedCapitalIssuanceEnvelopeDTO()
                    {
                        ConversionSecurityName = "conv sec name",
                        DebtIdNumber = "debt id number",
                        DebtIssued = 852,
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = null,
                        EnvelopeId = null,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantActionSetup = GrantActionSetup.None.ToString(),
                        GrantPackageCode = "gpc code",
                        IssueDate = DateTime.Now.Date.AddDays(-103),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.SeedCapitalIssue,
                        MiddleName = "EQH Middle",
                        SecurityName = "seed cap security name",
                        Status = EnvelopeStatus.Pending,
                        StatusDate = null,
                    });

                    yield return (null, new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                    {
                        ID = 5,
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 115,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last",
                        },
                        BS__EMS_SECURITIES = new BS__EMS_SECURITIES()
                        {
                            SECURITYNAME = "conv sec name"
                        },
                        DEBTIDNUMBER = "debt id number",
                        DEBTISSUED = 852,
                        GRANTACTIONSETUPCODE = (int)GrantActionSetup.None,
                        ISSUEDATE = DateTime.Now.Date.AddDays(-103),
                        EmsSeedCapital = new EmsSeedCapital()
                        {
                            SecurityName = "seed cap security name"
                        }
                    },
                    new LinkedSeedCapitalIssuanceEnvelopeDTO()
                    {
                        ConversionSecurityName = "conv sec name",
                        DebtIdNumber = "debt id number",
                        DebtIssued = 852,
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantActionSetup = GrantActionSetup.None.ToString(),
                        GrantPackageCode = null,
                        IssueDate = DateTime.Now.Date.AddDays(-103),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.SeedCapitalIssue,
                        MiddleName = "EQH Middle",
                        SecurityName = "seed cap security name",
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });

                    yield return (new DocumentPackageRecipientLinkGrantPackageCode()
                    {
                        DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                        {
                            DOCUMENT_PACKAGE = new DocumentPackageSeedCapitalAcceptance()
                            {
                                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                            },
                            RecipientAuth = RecipientAuth.Portal,
                        }
                    },
                    new DOCUMENT_ENVELOPE_RCPT_LINK()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENT_ENVELOPE = new DOCUMENT_ENVELOPE()
                            {
                                DOCUMENTENVELOPEID = 20,
                                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                                {
                                    COUNTER = 80
                                }
                            }
                        }
                    },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                    {
                        ID = 5,
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                        {
                            EQUITYHOLDERID = 115,
                            EQUITYHOLDERCODE = "eqh code",
                            FIRSTNAME = "EQH First",
                            MIDDLENAME = "EQH Middle",
                            LASTNAME = "EQH Last",
                        },
                        BS__EMS_SECURITIES = new BS__EMS_SECURITIES()
                        {
                            SECURITYNAME = "conv sec name"
                        },
                        DEBTIDNUMBER = "debt id number",
                        DEBTISSUED = 852,
                        GRANTACTIONSETUPCODE = (int)GrantActionSetup.None,
                        ISSUEDATE = DateTime.Now.Date.AddDays(-103),
                        EmsSeedCapital = new EmsSeedCapital()
                        {
                            SecurityName = "seed cap security name"
                        }
                    },
                    new LinkedSeedCapitalIssuanceEnvelopeDTO()
                    {
                        ConversionSecurityName = "conv sec name",
                        DebtIdNumber = "debt id number",
                        DebtIssued = 852,
                        DisplayName = "EQH Last, EQH First EQH Middle",
                        EntityId = 5,
                        EnvelopeCode = "ENV-80",
                        EnvelopeId = 20,
                        EquityHolderCode = "eqh code",
                        FirstName = "EQH First",
                        GrantActionSetup = GrantActionSetup.None.ToString(),
                        GrantPackageCode = null,
                        IssueDate = DateTime.Now.Date.AddDays(-103),
                        LastName = "EQH Last",
                        LinkType = RecipientLinkType.SeedCapitalIssue,
                        MiddleName = "EQH Middle",
                        SecurityName = "seed cap security name",
                        Status = EnvelopeStatus.Released,
                        StatusDate = DateTime.Now.AddDays(-5),
                    });
                }
            }
        }

        public static class LinkedRecipientEnvelopeDTOData<T> where T : LinkedRecipientEnvelopeDTO, new()
        {
            public static IEnumerable<object[]> Should_Filter()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<FilterData<T>> data()
                {
                    return new List<FilterData<T>>()
                    {
                        FilterData<T>.SimpleFilter_Number(x => x.EnvelopeId, x => new T { EnvelopeId = x }),
                        FilterData<T>.SimpleFilter_Number(x => x.EntityId, x => new T { EntityId = x }),
                        FilterData<T>.SimpleFilter_String(x => x.EnvelopeCode, x => new T { EnvelopeCode = x }),
                        FilterData<T>.SimpleFilter_String(x => x.EquityHolderCode, x => new T { EquityHolderCode = x }),
                        FilterData<T>.SimpleFilter_String(x => x.DisplayName, x => new T { DisplayName = x }),
                        FilterData<T>.SimpleFilter_String(x => x.FirstName, x => new T { FirstName = x }),
                        FilterData<T>.SimpleFilter_String(x => x.MiddleName, x => new T { MiddleName = x }),
                        FilterData<T>.SimpleFilter_String(x => x.LastName, x => new T { LastName = x }),
                    }
                    .Concat(FilterData<T>.SimpleFilter_Enum<EnvelopeStatus>(x => x.Status, x => new T { Status = x }))
                    .Concat(FilterData<T>.SimleFilter_Date(x => x.StatusDate, x => new T { StatusDate = x }))
                    .Concat(FilterData<T>.SimpleFilter_Enum<RecipientLinkType>(x => x.LinkType, x => new T { LinkType = x }))
                    ;
                }
            }
            public static IEnumerable<object[]> Should_Sort()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<SortData<T>> data()
                {
                    return SortData<T>.NumberSort(x => x.EnvelopeId, x => new T() { EnvelopeId = x })
                        .Concat(SortData<T>.NumberSort(x => x.EntityId, x => new T() { EntityId = x }))
                        .Concat(SortData<T>.StringSort(x => x.EnvelopeCode, x => new T() { EnvelopeCode = x }))
                        .Concat(SortData<T>.StringSort(x => x.EquityHolderCode, x => new T() { EquityHolderCode = x }))
                        .Concat(SortData<T>.StringSort(x => x.DisplayName, x => new T() { DisplayName = x }))
                        .Concat(SortData<T>.StringSort(x => x.FirstName, x => new T() { FirstName = x }))
                        .Concat(SortData<T>.StringSort(x => x.MiddleName, x => new T() { MiddleName = x }))
                        .Concat(SortData<T>.StringSort(x => x.LastName, x => new T() { LastName = x }))
                        .Concat(SortData<T>.EnumSort(x => x.Status, x => new T() { Status = x }))
                        .Concat(SortData<T>.DateSort(x => x.StatusDate, x => new T() { StatusDate = x }))
                        .Concat(SortData<T>.EnumSort(x => x.LinkType, x => new T() { LinkType = x }))
                    ;
                }
            }
        }

        public static class LinkedEquityHolderEnvelopeDTOData
        {
            public static IEnumerable<object[]> Should_Filter()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<FilterData<LinkedEquityHolderEnvelopeDTO>> data()
                {
                    return new List<FilterData<LinkedEquityHolderEnvelopeDTO>>()
                    {
                        FilterData<LinkedEquityHolderEnvelopeDTO>.SimpleFilter_StringEnum(x => x.Department, x => new LinkedEquityHolderEnvelopeDTO { Department = x }),
                        FilterData<LinkedEquityHolderEnvelopeDTO>.SimpleFilter_StringEnum(x => x.ExperienceGroup, x => new LinkedEquityHolderEnvelopeDTO { ExperienceGroup = x }),
                        FilterData<LinkedEquityHolderEnvelopeDTO>.SimpleFilter_StringEnum(x => x.JobTitle, x => new LinkedEquityHolderEnvelopeDTO { JobTitle = x }),
                        FilterData<LinkedEquityHolderEnvelopeDTO>.SimpleFilter_StringEnum(x => x.Subsidiary, x => new LinkedEquityHolderEnvelopeDTO { Subsidiary = x }),
                    }
                    .Concat(FilterData<LinkedEquityHolderEnvelopeDTO>.SimleFilter_Date(x => x.HireDate, x => new LinkedEquityHolderEnvelopeDTO { HireDate = x }))
                    .Concat(FilterData<LinkedEquityHolderEnvelopeDTO>.SimleFilter_Date(x => x.TerminationDate, x => new LinkedEquityHolderEnvelopeDTO { TerminationDate = x }))
                    .Concat(FilterData<LinkedEquityHolderEnvelopeDTO>.SimpleFilter_StringEnum<EquityHolderRelationship>(x => x.RelationshipToCompany, x => new LinkedEquityHolderEnvelopeDTO { RelationshipToCompany = x }))
                    .Concat(FilterData<LinkedEquityHolderEnvelopeDTO>.SimpleFilter_StringEnum<EquityHolderStatus>(x => x.EquityHolderStatus, x => new LinkedEquityHolderEnvelopeDTO { EquityHolderStatus = x }))
                    ;
                }
            }
            public static IEnumerable<object[]> Should_Sort()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<SortData<LinkedEquityHolderEnvelopeDTO>> data()
                {
                    return SortData<LinkedEquityHolderEnvelopeDTO>.StringSort(x => x.Department, x => new LinkedEquityHolderEnvelopeDTO() { Department = x })
                        .Concat(SortData<LinkedEquityHolderEnvelopeDTO>.StringSort(x => x.ExperienceGroup, x => new LinkedEquityHolderEnvelopeDTO() { Department = x }))
                        .Concat(SortData<LinkedEquityHolderEnvelopeDTO>.StringSort(x => x.JobTitle, x => new LinkedEquityHolderEnvelopeDTO() { Department = x }))
                        .Concat(SortData<LinkedEquityHolderEnvelopeDTO>.StringSort(x => x.Subsidiary, x => new LinkedEquityHolderEnvelopeDTO() { Department = x }))
                        .Concat(SortData<LinkedEquityHolderEnvelopeDTO>.DateSort(x => x.HireDate, x => new LinkedEquityHolderEnvelopeDTO { HireDate = x }))
                        .Concat(SortData<LinkedEquityHolderEnvelopeDTO>.DateSort(x => x.TerminationDate, x => new LinkedEquityHolderEnvelopeDTO { TerminationDate = x }))
                        .Concat(SortData<LinkedEquityHolderEnvelopeDTO>.StringSort(x => x.RelationshipToCompany, x => new LinkedEquityHolderEnvelopeDTO { RelationshipToCompany = x }))
                        .Concat(SortData<LinkedEquityHolderEnvelopeDTO>.StringSort(x => x.EquityHolderStatus, x => new LinkedEquityHolderEnvelopeDTO { EquityHolderStatus = x }))
                    ;
                }
            }
        }

        public static class LinkedGrantEnvelopeDTOData<T> where T : LinkedGrantEnvelopeDTO, new()
        {
            public static IEnumerable<object[]> Should_Filter()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<FilterData<T>> data()
                {
                    return new List<FilterData<T>>()
                    {
                        FilterData<T>.SimpleFilter_StringEnum(x => x.GrantPackageCode, x => new T { GrantPackageCode = x }),
                        FilterData<T>.SimpleFilter_String(x => x.GrantNumber, x => new T { GrantNumber = x }),
                        FilterData<T>.SimpleFilter_String(x => x.PlanName, x => new T { PlanName = x }),
                        FilterData<T>.SimpleFilter_Number(x => x.PlanId, x => new T { PlanId = x }),
                        FilterData<T>.SimpleFilter_Number(x => x.PlanSequenceNumber, x => new T { PlanSequenceNumber = x }),
                    }
                    .Concat(FilterData<T>.SimleFilter_Date(x => x.GrantDate, x => new T { GrantDate = x }))
                    .Concat(FilterData<T>.SimpleFilter_StringEnum<GrantStatus>(x => x.GrantStatus, x => new T { GrantStatus = x }))
                    .Concat(FilterData<T>.SimpleFilter_StringEnum<AwardType>(x => x.GrantType, x => new T { GrantType = x }))
                    ;
                }
            }
            public static IEnumerable<object[]> Should_Sort()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<SortData<T>> data()
                {
                    return SortData<T>.DateSort(x => x.GrantDate, x => new T() { GrantDate = x })
                        .Concat(SortData<T>.StringSort(x => x.GrantNumber, x => new T() { GrantNumber = x }))
                        .Concat(SortData<T>.StringSort(x => x.GrantPackageCode, x => new T() { GrantPackageCode = x }))
                        .Concat(SortData<T>.StringSort(x => x.GrantStatus, x => new T() { GrantStatus = x }))
                        .Concat(SortData<T>.StringSort(x => x.GrantType, x => new T() { GrantType = x }))
                        .Concat(SortData<T>.StringSort(x => x.PlanName, x => new T() { PlanName = x }))
                        .Concat(SortData<T>.StringSort(x => x.PlanName, x => new T() { PlanName = x }))
                        .Concat(SortData<T>.NumberSort(x => x.PlanId, x => new T { PlanId = x }))
                        .Concat(SortData<T>.NumberSort(x => x.PlanSequenceNumber, x => new T { PlanSequenceNumber = x }))
                    ;
                }
            }
        }

        public static class LinkedPlanEnvelopeDTOData
        {
            public static IEnumerable<object[]> Should_Filter()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<FilterData<LinkedPlanEnvelopeDTO>> data()
                {
                    return new List<FilterData<LinkedPlanEnvelopeDTO>>()
                    {
                        FilterData<LinkedPlanEnvelopeDTO>.SimpleFilter_Number(x => x.SequenceNumber, x => new LinkedPlanEnvelopeDTO { SequenceNumber = x }),
                    }
                    ;
                }
            }
            public static IEnumerable<object[]> Should_Sort()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<SortData<LinkedPlanEnvelopeDTO>> data()
                {
                    return SortData<LinkedPlanEnvelopeDTO>.NumberSort(x => x.SequenceNumber, x => new LinkedPlanEnvelopeDTO() { SequenceNumber = x })
                    ;
                }
            }
        }

        public static class LinkedDistributionGroupEnvelopeDTOData
        {
            public static IEnumerable<object[]> Should_Filter()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<FilterData<LinkedDistributionGroupEnvelopeDTO>> data()
                {
                    return new List<FilterData<LinkedDistributionGroupEnvelopeDTO>>()
                    {
                        FilterData<LinkedDistributionGroupEnvelopeDTO>.SimpleFilter_String(x => x.CompanyName, x => new LinkedDistributionGroupEnvelopeDTO { CompanyName = x }),
                        FilterData<LinkedDistributionGroupEnvelopeDTO>.SimpleFilter_String(x => x.Title, x => new LinkedDistributionGroupEnvelopeDTO { Title = x }),
                    }
                    ;
                }
            }
            public static IEnumerable<object[]> Should_Sort()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<SortData<LinkedDistributionGroupEnvelopeDTO>> data()
                {
                    return SortData<LinkedDistributionGroupEnvelopeDTO>.StringSort(x => x.CompanyName, x => new LinkedDistributionGroupEnvelopeDTO() { CompanyName = x })
                        .Concat(SortData<LinkedDistributionGroupEnvelopeDTO>.StringSort(x => x.Title, x => new LinkedDistributionGroupEnvelopeDTO() { Title = x }))
                    ;
                }
            }
        }

        public static class LinkedTransactionEnvelopeDTOData
        {
            public static IEnumerable<object[]> Should_Filter()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<FilterData<LinkedTransactionEnvelopeDTO>> data()
                {
                    return new List<FilterData<LinkedTransactionEnvelopeDTO>>()
                    {
                        FilterData<LinkedTransactionEnvelopeDTO>.SimpleFilter_Number(x => x.PackageId, x => new LinkedTransactionEnvelopeDTO { PackageId = x }),
                        FilterData<LinkedTransactionEnvelopeDTO>.SimpleFilter_Number(x => x.GrantId, x => new LinkedTransactionEnvelopeDTO { GrantId = x }),
                        FilterData<LinkedTransactionEnvelopeDTO>.SimpleFilter_Number(x => x.TransactionSequenceNumber, x => new LinkedTransactionEnvelopeDTO { TransactionSequenceNumber = x }),
                        FilterData<LinkedTransactionEnvelopeDTO>.SimpleFilter_Number(x => x.TransactionShares, x => new LinkedTransactionEnvelopeDTO { TransactionShares = x }),
                        FilterData<LinkedTransactionEnvelopeDTO>.SimpleFilter_Number(x => x.TransactionId, x => new LinkedTransactionEnvelopeDTO { TransactionId = x }),
                    }
                    .Concat(FilterData<LinkedTransactionEnvelopeDTO>.SimleFilter_Date(x => x.TransactionDate, x => new LinkedTransactionEnvelopeDTO { TransactionDate = x }))
                    .Concat(FilterData<LinkedTransactionEnvelopeDTO>.SimpleFilter_StringEnum<TransactionStatus>(x => x.TransactionStatus, x => new LinkedTransactionEnvelopeDTO { TransactionStatus = x }))
                    .Concat(FilterData<LinkedTransactionEnvelopeDTO>.SimpleFilter_StringEnum<TransactionType>(x => x.TransactionType, x => new LinkedTransactionEnvelopeDTO { TransactionType = x }))
                    ;
                }
            }
            public static IEnumerable<object[]> Should_Sort()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<SortData<LinkedTransactionEnvelopeDTO>> data()
                {
                    return SortData<LinkedTransactionEnvelopeDTO>.NumberSort(x => x.GrantId, x => new LinkedTransactionEnvelopeDTO() { GrantId = x })
                    .Concat(SortData<LinkedTransactionEnvelopeDTO>.NumberSort(x => x.PackageId, x => new LinkedTransactionEnvelopeDTO() { PackageId = x }))
                    .Concat(SortData<LinkedTransactionEnvelopeDTO>.DateSort(x => x.TransactionDate, x => new LinkedTransactionEnvelopeDTO() { TransactionDate = x }))
                    .Concat(SortData<LinkedTransactionEnvelopeDTO>.NumberSort(x => x.TransactionSequenceNumber, x => new LinkedTransactionEnvelopeDTO() { TransactionSequenceNumber = x }))
                    .Concat(SortData<LinkedTransactionEnvelopeDTO>.NumberSort(x => x.TransactionShares, x => new LinkedTransactionEnvelopeDTO() { TransactionShares = x }))
                    .Concat(SortData<LinkedTransactionEnvelopeDTO>.StringSort(x => x.TransactionStatus, x => new LinkedTransactionEnvelopeDTO() { TransactionStatus = x }))
                    .Concat(SortData<LinkedTransactionEnvelopeDTO>.StringSort(x => x.TransactionType, x => new LinkedTransactionEnvelopeDTO() { TransactionType = x }))
                    .Concat(SortData<LinkedTransactionEnvelopeDTO>.NumberSort(x => x.TransactionId, x => new LinkedTransactionEnvelopeDTO() { TransactionId = x }))
                    ;
                }
            }
        }

        public static class LinkedSeedCapitalIssuanceEnvelopeDTOData
        {
            public static IEnumerable<object[]> Should_Filter()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<FilterData<LinkedSeedCapitalIssuanceEnvelopeDTO>> data()
                {
                    return new List<FilterData<LinkedSeedCapitalIssuanceEnvelopeDTO>>()
                    {
                        FilterData<LinkedSeedCapitalIssuanceEnvelopeDTO>.SimpleFilter_String(x => x.ConversionSecurityName, x => new LinkedSeedCapitalIssuanceEnvelopeDTO { ConversionSecurityName = x }),
                        FilterData<LinkedSeedCapitalIssuanceEnvelopeDTO>.SimpleFilter_String(x => x.DebtIdNumber, x => new LinkedSeedCapitalIssuanceEnvelopeDTO { DebtIdNumber = x }),
                        FilterData<LinkedSeedCapitalIssuanceEnvelopeDTO>.SimpleFilter_Number(x => x.DebtIssued, x => new LinkedSeedCapitalIssuanceEnvelopeDTO { DebtIssued = x }),
                        FilterData<LinkedSeedCapitalIssuanceEnvelopeDTO>.SimpleFilter_String(x => x.SecurityName, x => new LinkedSeedCapitalIssuanceEnvelopeDTO { SecurityName = x }),
                        FilterData<LinkedSeedCapitalIssuanceEnvelopeDTO>.SimpleFilter_StringEnum(x => x.GrantPackageCode, x => new LinkedSeedCapitalIssuanceEnvelopeDTO { GrantPackageCode = x }),
                    }
                    .Concat(FilterData<LinkedSeedCapitalIssuanceEnvelopeDTO>.SimpleFilter_StringEnum<GrantActionSetup>(x => x.GrantActionSetup, x => new LinkedSeedCapitalIssuanceEnvelopeDTO { GrantActionSetup = x }))
                    .Concat(FilterData<LinkedSeedCapitalIssuanceEnvelopeDTO>.SimleFilter_Date(x => x.IssueDate, x => new LinkedSeedCapitalIssuanceEnvelopeDTO { IssueDate = x }))
                    ;
                }
            }
            public static IEnumerable<object[]> Should_Sort()
            {
                return data().Select(x => new object[] { x });
                IEnumerable<SortData<LinkedSeedCapitalIssuanceEnvelopeDTO>> data()
                {
                    return SortData<LinkedSeedCapitalIssuanceEnvelopeDTO>.StringSort(x => x.ConversionSecurityName, x => new LinkedSeedCapitalIssuanceEnvelopeDTO() { ConversionSecurityName = x })
                        .Concat(SortData<LinkedSeedCapitalIssuanceEnvelopeDTO>.StringSort(x => x.DebtIdNumber, x => new LinkedSeedCapitalIssuanceEnvelopeDTO() { DebtIdNumber = x }))
                        .Concat(SortData<LinkedSeedCapitalIssuanceEnvelopeDTO>.NumberSort(x => x.DebtIssued, x => new LinkedSeedCapitalIssuanceEnvelopeDTO() { DebtIssued = x }))
                        .Concat(SortData<LinkedSeedCapitalIssuanceEnvelopeDTO>.StringSort(x => x.GrantActionSetup, x => new LinkedSeedCapitalIssuanceEnvelopeDTO() { GrantActionSetup = x }))
                        .Concat(SortData<LinkedSeedCapitalIssuanceEnvelopeDTO>.StringSort(x => x.GrantPackageCode, x => new LinkedSeedCapitalIssuanceEnvelopeDTO() { GrantPackageCode = x }))
                        .Concat(SortData<LinkedSeedCapitalIssuanceEnvelopeDTO>.DateSort(x => x.IssueDate, x => new LinkedSeedCapitalIssuanceEnvelopeDTO() { IssueDate = x }))
                        .Concat(SortData<LinkedSeedCapitalIssuanceEnvelopeDTO>.StringSort(x => x.SecurityName, x => new LinkedSeedCapitalIssuanceEnvelopeDTO() { SecurityName = x }))
                    ;
                }
            }
        }

        public static class GetLinkedEquityHolderEnvelopeValidationsByEquityHolder
        {
            public static IEnumerable<object[]> Should_Validate()
            {
                return data().Select(x => new object[] { x.entity, x.equityholderRecipients, x.companyContactRecipients, x.packageDocuments, x.expected });
                IEnumerable<(DocumentPackageRecipientLinkEquityHolder entity,
                List<DocumentPackageRecipientEquityHolder> equityholderRecipients,
                List<DocumentPackageRecipientCompanyContact> companyContactRecipients,
                List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments,
                List<LinkedEnvelopeValidationDTO> expected)> data()
                {
                    yield return (
                        new DocumentPackageRecipientLinkEquityHolder()
                        {
                            EQUITYHOLDERID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                EQUITYHOLDERID = 7,
                                EMAILADDRESS = "invalid",
                                FIRSTNAME = "eqh first",
                                LASTNAME = "eqh last",
                                MIDDLENAME = "eqh middle",
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkEquityHolder()
                        {
                            EQUITYHOLDERID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                EQUITYHOLDERID = 7,
                                EMAILADDRESS = "valid@valid.com",
                                FIRSTNAME = "eqh first",
                                LASTNAME = "eqh last",
                                MIDDLENAME = "eqh middle",
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = null,
                                RecipientIndex = 0,
                                RecipientRole = 0,
                                SignOrder = 0,
                                ValidationMessage = $"Package requires at least one document."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkEquityHolder()
                        {
                            EQUITYHOLDERID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.SmsTwoFactor
                            },
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                EQUITYHOLDERID = 7,
                                EMAILADDRESS = "valid@valid.com",
                                FIRSTNAME = "eqh first",
                                LASTNAME = "eqh last",
                                MIDDLENAME = "eqh middle",
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkEquityHolder()
                        {
                            EQUITYHOLDERID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                EQUITYHOLDERID = 7,
                                EMAILADDRESS = "valid@valid.com",
                                FIRSTNAME = "eqh first",
                                LASTNAME = "eqh last",
                                MIDDLENAME = "eqh middle",
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>()
                        {
                            new DocumentPackageRecipientEquityHolder()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first static",
                                    LASTNAME = "eqh last static"
                                }
                            }
                        },
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkEquityHolder()
                        {
                            EQUITYHOLDERID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                EQUITYHOLDERID = 7,
                                EMAILADDRESS = "valid@valid.com",
                                FIRSTNAME = "eqh first",
                                LASTNAME = "eqh last",
                                MIDDLENAME = "eqh middle",
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    EquityHolder = new EMS_EQUITYHOLDER()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first static",
                                        LASTNAME = "eqh last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkEquityHolder()
                        {
                            EQUITYHOLDERID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                            {
                                EQUITYHOLDERID = 7,
                                EMAILADDRESS = "valid@valid.com",
                                FIRSTNAME = "eqh first",
                                LASTNAME = "eqh last",
                                MIDDLENAME = "eqh middle",
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.EmailTwoFactor,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    ContactInfo = new BS__EMS_CONTACT_INFO()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "ci first static",
                                        LASTNAME = "ci last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last static, ci first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                }
            }
        }

        public static class GetLinkedGrantEnvelopeValidationsByGrant
        {
            public static IEnumerable<object[]> Should_Validate_Option()
            {
                return data().Select(x => new object[] { x.entity, x.equityholderRecipients, x.companyContactRecipients, x.packageDocuments, x.expected });
                IEnumerable<(DocumentPackageRecipientLinkStockOption entity,
                List<DocumentPackageRecipientEquityHolder> equityholderRecipients,
                List<DocumentPackageRecipientCompanyContact> companyContactRecipients,
                List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments,
                List<LinkedEnvelopeValidationDTO> expected)> data()
                {
                    yield return (
                        new DocumentPackageRecipientLinkStockOption()
                        {
                            GRANTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                            {
                                GRANTID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                        });
                    yield return (
                        new DocumentPackageRecipientLinkStockOption()
                        {
                            GRANTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                            {
                                GRANTID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.None,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = @"Grant Action Setup is ""None""."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkStockOption()
                        {
                            GRANTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                            {
                                GRANTID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "invalid",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkStockOption()
                        {
                            GRANTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                            {
                                GRANTID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = null,
                                RecipientIndex = 0,
                                RecipientRole = 0,
                                SignOrder = 0,
                                ValidationMessage = $"Package requires at least one document."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkStockOption()
                        {
                            GRANTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.SmsTwoFactor
                            },
                            BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                            {
                                GRANTID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkStockOption()
                        {
                            GRANTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                            {
                                GRANTID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>()
                        {
                            new DocumentPackageRecipientEquityHolder()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first static",
                                    LASTNAME = "eqh last static"
                                }
                            }
                        },
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkStockOption()
                        {
                            GRANTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                            {
                                GRANTID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    EquityHolder = new EMS_EQUITYHOLDER()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first static",
                                        LASTNAME = "eqh last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkStockOption()
                        {
                            GRANTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                            {
                                GRANTID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.EmailTwoFactor,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    ContactInfo = new BS__EMS_CONTACT_INFO()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "ci first static",
                                        LASTNAME = "ci last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last static, ci first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                }
            }
            public static IEnumerable<object[]> Should_Validate_RsAward()
            {
                return data().Select(x => new object[] { x.entity, x.equityholderRecipients, x.companyContactRecipients, x.packageDocuments, x.expected });
                IEnumerable<(DocumentPackageRecipientLinkRsAward entity,
                List<DocumentPackageRecipientEquityHolder> equityholderRecipients,
                List<DocumentPackageRecipientCompanyContact> companyContactRecipients,
                List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments,
                List<LinkedEnvelopeValidationDTO> expected)> data()
                {
                    yield return (
                        new DocumentPackageRecipientLinkRsAward()
                        {
                            RSAWARDID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_AWARD = new EMS_RS_AWARD()
                            {
                                RSAWARDID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>() { });
                    yield return (
                        new DocumentPackageRecipientLinkRsAward()
                        {
                            RSAWARDID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_AWARD = new EMS_RS_AWARD()
                            {
                                RSAWARDID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.None,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = @"Grant Action Setup is ""None""."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsAward()
                        {
                            RSAWARDID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_AWARD = new EMS_RS_AWARD()
                            {
                                RSAWARDID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "invalid",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsAward()
                        {
                            RSAWARDID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_AWARD = new EMS_RS_AWARD()
                            {
                                RSAWARDID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = null,
                                RecipientIndex = 0,
                                RecipientRole = 0,
                                SignOrder = 0,
                                ValidationMessage = $"Package requires at least one document."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsAward()
                        {
                            RSAWARDID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.SmsTwoFactor
                            },
                            EMS_RS_AWARD = new EMS_RS_AWARD()
                            {
                                RSAWARDID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsAward()
                        {
                            RSAWARDID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_AWARD = new EMS_RS_AWARD()
                            {
                                RSAWARDID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>()
                        {
                            new DocumentPackageRecipientEquityHolder()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first static",
                                    LASTNAME = "eqh last static"
                                }
                            }
                        },
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsAward()
                        {
                            RSAWARDID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_AWARD = new EMS_RS_AWARD()
                            {
                                RSAWARDID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    EquityHolder = new EMS_EQUITYHOLDER()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first static",
                                        LASTNAME = "eqh last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsAward()
                        {
                            RSAWARDID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_AWARD = new EMS_RS_AWARD()
                            {
                                RSAWARDID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                STOCKOPTIONPLANID = 89,
                                GRANTPACKAGECODEID = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.EmailTwoFactor,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    ContactInfo = new BS__EMS_CONTACT_INFO()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "ci first static",
                                        LASTNAME = "ci last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last static, ci first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                }
            }
        }

        public static class GetLinkedGrantEnvelopeValidationsByPlan
        {
            public static IEnumerable<object[]> Should_Validate_Option() => GetLinkedGrantEnvelopeValidationsByGrant.Should_Validate_Option();
            public static IEnumerable<object[]> Should_Validate_RsAward() => GetLinkedGrantEnvelopeValidationsByGrant.Should_Validate_RsAward();
        }

        public static class GetLinkedGrantEnvelopeValidationsByGrantPackageCode
        {
            public static IEnumerable<object[]> Should_Validate_Option() => GetLinkedGrantEnvelopeValidationsByGrant.Should_Validate_Option();
            public static IEnumerable<object[]> Should_Validate_RsAward() => GetLinkedGrantEnvelopeValidationsByGrant.Should_Validate_RsAward();
        }

        public static class GetLinkedDistributionGroupEnvelopeValidations
        {
            public static IEnumerable<object[]> Should_Validate_Eqh()
            {
                return data().Select(x => new object[] { x.entity, x.equityholderRecipients, x.companyContactRecipients, x.packageDocuments, x.expected });
                IEnumerable<(DocumentPackageRecipientLinkCompanyContact entity,
                List<DocumentPackageRecipientEquityHolder> equityholderRecipients,
                List<DocumentPackageRecipientCompanyContact> companyContactRecipients,
                List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments,
                List<LinkedEnvelopeValidationDTO> expected)> data()
                {
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                EquityHolder = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "invalid",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.SmsTwoFactor
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                EquityHolder = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "invalid",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                    EMS_EQUITYHOLDER_LOCATION = new List<EMS_EQUITYHOLDER_LOCATION>()
                                    {
                                        new EMS_EQUITYHOLDER_LOCATION(){CELLPHONE = "invalid"}
                                    }
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.SmsTwoFactor}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                EquityHolder = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = null,
                                RecipientIndex = 0,
                                RecipientRole = 0,
                                SignOrder = 0,
                                ValidationMessage = $"Package requires at least one document."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                EquityHolder = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>()
                        {
                            new DocumentPackageRecipientEquityHolder()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first static",
                                    LASTNAME = "eqh last static"
                                }
                            }
                        },
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                EquityHolder = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    EquityHolder = new EMS_EQUITYHOLDER()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first static",
                                        LASTNAME = "eqh last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                EquityHolder = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.EmailTwoFactor,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    ContactInfo = new BS__EMS_CONTACT_INFO()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "ci first static",
                                        LASTNAME = "ci last static"
                                    },
                                    DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                                },
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last static, ci first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                }
            }
            public static IEnumerable<object[]> Should_Validate_CI()
            {
                return data().Select(x => new object[] { x.entity, x.equityholderRecipients, x.companyContactRecipients, x.packageDocuments, x.expected });
                IEnumerable<(DocumentPackageRecipientLinkCompanyContact entity,
                List<DocumentPackageRecipientEquityHolder> equityholderRecipients,
                List<DocumentPackageRecipientCompanyContact> companyContactRecipients,
                List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments,
                List<LinkedEnvelopeValidationDTO> expected)> data()
                {
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                ContactInfo = new BS__EMS_CONTACT_INFO()
                                {
                                    EMAILADDRESS = "invalid",
                                    FIRSTNAME = "ci first",
                                    LASTNAME = "ci last",
                                    MIDDLEINITIAL = "ci middle",
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last, ci first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.SmsTwoFactor
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                ContactInfo = new BS__EMS_CONTACT_INFO()
                                {
                                    EMAILADDRESS = "invalid",
                                    FIRSTNAME = "ci first",
                                    LASTNAME = "ci last",
                                    MIDDLEINITIAL = "ci middle",
                                    CELLPHONE = "invalid"
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last, ci first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.SmsTwoFactor}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                ContactInfo = new BS__EMS_CONTACT_INFO()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "ci first",
                                    LASTNAME = "ci last",
                                    MIDDLEINITIAL = "ci middle",
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = null,
                                RecipientIndex = 0,
                                RecipientRole = 0,
                                SignOrder = 0,
                                ValidationMessage = $"Package requires at least one document."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                ContactInfo = new BS__EMS_CONTACT_INFO()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "ci first",
                                    LASTNAME = "ci last",
                                    MIDDLEINITIAL = "ci middle",
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>()
                        {
                            new DocumentPackageRecipientEquityHolder()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first static",
                                    LASTNAME = "eqh last static"
                                }
                            }
                        },
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last, ci first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                ContactInfo = new BS__EMS_CONTACT_INFO()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "ci first",
                                    LASTNAME = "ci last",
                                    MIDDLEINITIAL = "ci middle",
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    EquityHolder = new EMS_EQUITYHOLDER()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first static",
                                        LASTNAME = "eqh last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last, ci first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkCompanyContact()
                        {
                            COMPANYCONTACTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            COMPANY_CONTACT = new COMPANY_CONTACT()
                            {
                                ID = 7,
                                ContactInfo = new BS__EMS_CONTACT_INFO()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "ci first",
                                    LASTNAME = "ci last",
                                    MIDDLEINITIAL = "ci middle",
                                },
                                DistributionGroups = new List<COMPANY_CONTACT_DISTGROUP>() { new COMPANY_CONTACT_DISTGROUP() { ID = 20 } },
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.EmailTwoFactor,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    ContactInfo = new BS__EMS_CONTACT_INFO()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "ci first static",
                                        LASTNAME = "ci last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last, ci first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last static, ci first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                }
            }
        }

        public static class GetLinkedTransactionEnvelopeValidations
        {
            public static IEnumerable<object[]> Should_Validate_OptionExercise()
            {
                return data().Select(x => new object[] { x.entity, x.equityholderRecipients, x.companyContactRecipients, x.packageDocuments, x.expected });
                IEnumerable<(DocumentPackageRecipientLinkExercise entity,
                List<DocumentPackageRecipientEquityHolder> equityholderRecipients,
                List<DocumentPackageRecipientCompanyContact> companyContactRecipients,
                List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments,
                List<LinkedEnvelopeValidationDTO> expected)> data()
                {
                    yield return (
                        new DocumentPackageRecipientLinkExercise()
                        {
                            EXERCISEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE()
                            {
                                EXERCISEID = 7,
                                BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                                {
                                    GRANTID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                        });
                    yield return (
                        new DocumentPackageRecipientLinkExercise()
                        {
                            EXERCISEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE()
                            {
                                EXERCISEID = 7,
                                BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                                {
                                    GRANTID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "invalid",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkExercise()
                        {
                            EXERCISEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE()
                            {
                                EXERCISEID = 7,
                                BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                                {
                                    GRANTID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = null,
                                RecipientIndex = 0,
                                RecipientRole = 0,
                                SignOrder = 0,
                                ValidationMessage = $"Package requires at least one document."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkExercise()
                        {
                            EXERCISEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.SmsTwoFactor
                            },
                            BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE()
                            {
                                EXERCISEID = 7,
                                BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                                {
                                    GRANTID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkExercise()
                        {
                            EXERCISEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE()
                            {
                                EXERCISEID = 7,
                                BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                                {
                                    GRANTID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>()
                        {
                            new DocumentPackageRecipientEquityHolder()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first static",
                                    LASTNAME = "eqh last static"
                                }
                            }
                        },
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkExercise()
                        {
                            EXERCISEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE()
                            {
                                EXERCISEID = 7,
                                BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                                {
                                    GRANTID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    EquityHolder = new EMS_EQUITYHOLDER()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first static",
                                        LASTNAME = "eqh last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkExercise()
                        {
                            EXERCISEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE()
                            {
                                EXERCISEID = 7,
                                BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT()
                                {
                                    GRANTID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.EmailTwoFactor,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    ContactInfo = new BS__EMS_CONTACT_INFO()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "ci first static",
                                        LASTNAME = "ci last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last static, ci first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                }
            }
            public static IEnumerable<object[]> Should_Validate_RsEvent()
            {
                return data().Select(x => new object[] { x.entity, x.equityholderRecipients, x.companyContactRecipients, x.packageDocuments, x.expected });
                IEnumerable<(DocumentPackageRecipientLinkRsEvent entity,
                List<DocumentPackageRecipientEquityHolder> equityholderRecipients,
                List<DocumentPackageRecipientCompanyContact> companyContactRecipients,
                List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments,
                List<LinkedEnvelopeValidationDTO> expected)> data()
                {
                    yield return (
                        new DocumentPackageRecipientLinkRsEvent()
                        {
                            RSTAXABLEEVENTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_TAXABLE_EVENT = new EMS_RS_TAXABLE_EVENT()
                            {
                                RSTAXABLEEVENTID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>() { });
                    yield return (
                        new DocumentPackageRecipientLinkRsEvent()
                        {
                            RSTAXABLEEVENTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_TAXABLE_EVENT = new EMS_RS_TAXABLE_EVENT()
                            {
                                RSTAXABLEEVENTID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "invalid",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsEvent()
                        {
                            RSTAXABLEEVENTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_TAXABLE_EVENT = new EMS_RS_TAXABLE_EVENT()
                            {
                                RSTAXABLEEVENTID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = null,
                                RecipientIndex = 0,
                                RecipientRole = 0,
                                SignOrder = 0,
                                ValidationMessage = $"Package requires at least one document."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsEvent()
                        {
                            RSTAXABLEEVENTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.SmsTwoFactor
                            },
                            EMS_RS_TAXABLE_EVENT = new EMS_RS_TAXABLE_EVENT()
                            {
                                RSTAXABLEEVENTID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsEvent()
                        {
                            RSTAXABLEEVENTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_TAXABLE_EVENT = new EMS_RS_TAXABLE_EVENT()
                            {
                                RSTAXABLEEVENTID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>()
                        {
                            new DocumentPackageRecipientEquityHolder()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first static",
                                    LASTNAME = "eqh last static"
                                }
                            }
                        },
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsEvent()
                        {
                            RSTAXABLEEVENTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_TAXABLE_EVENT = new EMS_RS_TAXABLE_EVENT()
                            {
                                RSTAXABLEEVENTID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    EquityHolder = new EMS_EQUITYHOLDER()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first static",
                                        LASTNAME = "eqh last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkRsEvent()
                        {
                            RSTAXABLEEVENTID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_RS_TAXABLE_EVENT = new EMS_RS_TAXABLE_EVENT()
                            {
                                RSTAXABLEEVENTID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.EmailTwoFactor,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    ContactInfo = new BS__EMS_CONTACT_INFO()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "ci first static",
                                        LASTNAME = "ci last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last static, ci first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                }
            }
            public static IEnumerable<object[]> Should_Validate_PIU()
            {
                return data().Select(x => new object[] { x.entity, x.equityholderRecipients, x.companyContactRecipients, x.packageDocuments, x.expected });
                IEnumerable<(DocumentPackageRecipientLinkPIURepurchase entity,
                List<DocumentPackageRecipientEquityHolder> equityholderRecipients,
                List<DocumentPackageRecipientCompanyContact> companyContactRecipients,
                List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments,
                List<LinkedEnvelopeValidationDTO> expected)> data()
                {
                    yield return (
                        new DocumentPackageRecipientLinkPIURepurchase()
                        {
                            STOCKREPURCHASEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_STOCK_REPURCHASE = new EMS_STOCK_REPURCHASE()
                            {
                                ID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>() { });
                    yield return (
                        new DocumentPackageRecipientLinkPIURepurchase()
                        {
                            STOCKREPURCHASEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_STOCK_REPURCHASE = new EMS_STOCK_REPURCHASE()
                            {
                                ID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "invalid",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkPIURepurchase()
                        {
                            STOCKREPURCHASEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_STOCK_REPURCHASE = new EMS_STOCK_REPURCHASE()
                            {
                                ID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = null,
                                RecipientIndex = 0,
                                RecipientRole = 0,
                                SignOrder = 0,
                                ValidationMessage = $"Package requires at least one document."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkPIURepurchase()
                        {
                            STOCKREPURCHASEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.SmsTwoFactor
                            },
                            EMS_STOCK_REPURCHASE = new EMS_STOCK_REPURCHASE()
                            {
                                ID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkPIURepurchase()
                        {
                            STOCKREPURCHASEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_STOCK_REPURCHASE = new EMS_STOCK_REPURCHASE()
                            {
                                ID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>()
                        {
                            new DocumentPackageRecipientEquityHolder()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first static",
                                    LASTNAME = "eqh last static"
                                }
                            }
                        },
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkPIURepurchase()
                        {
                            STOCKREPURCHASEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_STOCK_REPURCHASE = new EMS_STOCK_REPURCHASE()
                            {
                                ID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    EquityHolder = new EMS_EQUITYHOLDER()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first static",
                                        LASTNAME = "eqh last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkPIURepurchase()
                        {
                            STOCKREPURCHASEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_STOCK_REPURCHASE = new EMS_STOCK_REPURCHASE()
                            {
                                ID = 7,
                                EMS_RS_AWARD = new EMS_RS_AWARD()
                                {
                                    RSAWARDID = 7,
                                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                    {
                                        EQUITYHOLDERID = 7,
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first",
                                        LASTNAME = "eqh last",
                                        MIDDLENAME = "eqh middle",
                                    },
                                    GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                    STOCKOPTIONPLANID = 89,
                                    GRANTPACKAGECODEID = 189,
                                }
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.EmailTwoFactor,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    ContactInfo = new BS__EMS_CONTACT_INFO()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "ci first static",
                                        LASTNAME = "ci last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last static, ci first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                }
            }
        }

        public static class GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations
        {
            public static IEnumerable<object[]> Should_Validate()
            {
                return data().Select(x => new object[] { x.entity, x.equityholderRecipients, x.companyContactRecipients, x.packageDocuments, x.expected });
                IEnumerable<(DocumentPackageRecipientLinkSeedCapitalIssue entity,
                List<DocumentPackageRecipientEquityHolder> equityholderRecipients,
                List<DocumentPackageRecipientCompanyContact> companyContactRecipients,
                List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments,
                List<LinkedEnvelopeValidationDTO> expected)> data()
                {
                    yield return (
                        new DocumentPackageRecipientLinkSeedCapitalIssue()
                        {
                            SEEDCAPITALISSUANCEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_SEEDCAPITAL_SECURITY_ISSUE = new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                            {
                                ID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                GRANTPKGCODE = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                        });
                    yield return (
                        new DocumentPackageRecipientLinkSeedCapitalIssue()
                        {
                            SEEDCAPITALISSUANCEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_SEEDCAPITAL_SECURITY_ISSUE = new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                            {
                                ID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.None,
                                GRANTPKGCODE = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = @"Grant Action Setup is ""None""."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkSeedCapitalIssue()
                        {
                            SEEDCAPITALISSUANCEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_SEEDCAPITAL_SECURITY_ISSUE = new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                            {
                                ID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "invalid",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                GRANTPKGCODE = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid email. Valid email required for {RecipientAuth.Portal}."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkSeedCapitalIssue()
                        {
                            SEEDCAPITALISSUANCEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_SEEDCAPITAL_SECURITY_ISSUE = new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                            {
                                ID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                GRANTPKGCODE = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>(),
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = null,
                                RecipientIndex = 0,
                                RecipientRole = 0,
                                SignOrder = 0,
                                ValidationMessage = $"Package requires at least one document."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkSeedCapitalIssue()
                        {
                            SEEDCAPITALISSUANCEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.SmsTwoFactor
                            },
                            EMS_SEEDCAPITAL_SECURITY_ISSUE = new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                            {
                                ID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                GRANTPKGCODE = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Invalid authentication type. Participant Portal must be used for this recipient."
                            }
                        });
                    yield return (
                        new DocumentPackageRecipientLinkSeedCapitalIssue()
                        {
                            SEEDCAPITALISSUANCEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_SEEDCAPITAL_SECURITY_ISSUE = new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                            {
                                ID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                GRANTPKGCODE = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>()
                        {
                            new DocumentPackageRecipientEquityHolder()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first static",
                                    LASTNAME = "eqh last static"
                                }
                            }
                        },
                        new List<DocumentPackageRecipientCompanyContact>(),
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkSeedCapitalIssue()
                        {
                            SEEDCAPITALISSUANCEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_SEEDCAPITAL_SECURITY_ISSUE = new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                            {
                                ID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                GRANTPKGCODE = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.Portal,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    EquityHolder = new EMS_EQUITYHOLDER()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "eqh first static",
                                        LASTNAME = "eqh last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last static, eqh first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                    yield return (
                        new DocumentPackageRecipientLinkSeedCapitalIssue()
                        {
                            SEEDCAPITALISSUANCEID = 7,
                            DocumentPackageRecipentDynamic = new DocumentPackageRecipientDynamic()
                            {
                                RECIPIENTINDEX = 8,
                                RecipientRole = RecipientRole.Signer,
                                SIGNORDER = 1,
                                RecipientAuth = RecipientAuth.Portal
                            },
                            EMS_SEEDCAPITAL_SECURITY_ISSUE = new EMS_SEEDCAPITAL_SECURITY_ISSUE()
                            {
                                ID = 7,
                                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER()
                                {
                                    EQUITYHOLDERID = 7,
                                    EMAILADDRESS = "valid@valid.com",
                                    FIRSTNAME = "eqh first",
                                    LASTNAME = "eqh last",
                                    MIDDLENAME = "eqh middle",
                                },
                                GRANTACTIONSETUPCODE = (int)GrantActionSetup.AcceptanceRequested,
                                GRANTPKGCODE = 189,
                            }
                        },
                        new List<DocumentPackageRecipientEquityHolder>(),
                        new List<DocumentPackageRecipientCompanyContact>()
                        {
                            new DocumentPackageRecipientCompanyContact()
                            {
                                RECIPIENTINDEX = 7,
                                SIGNORDER = 2,
                                RecipientRole = RecipientRole.CarbonCopy,
                                RecipientAuth = RecipientAuth.EmailTwoFactor,
                                COMPANY_CONTACT = new COMPANY_CONTACT()
                                {
                                    ContactInfo = new BS__EMS_CONTACT_INFO()
                                    {
                                        EMAILADDRESS = "valid@valid.com",
                                        FIRSTNAME = "ci first static",
                                        LASTNAME = "ci last static"
                                    }
                                }
                            }
                        },
                        new List<DOCUMENT_PACKAGE_DOCUMENT>() { new DOCUMENT_PACKAGE_DOCUMENT() },
                        new List<LinkedEnvelopeValidationDTO>()
                        {
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "eqh last, eqh first",
                                RecipientIndex = 8,
                                RecipientRole = RecipientRole.Signer,
                                SignOrder = 1,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                            new LinkedEnvelopeValidationDTO()
                            {
                                DisplayName = "ci last static, ci first static",
                                RecipientIndex =7,
                                RecipientRole = RecipientRole.CarbonCopy,
                                SignOrder = 2,
                                ValidationMessage = $"Duplicate email. Email address may not be a duplicate of another recipient."
                            },
                        });
                }
            }
        }


        private static string SerializeDateTime(DateTimeOffset dateTime)
        {
            return JsonConvert.DeserializeObject<string>(JsonConvert.SerializeObject(dateTime));
        }

    }

}
