using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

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
                    }, now), "abc", "subcode");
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
                    yield return toTuple(ConfigurePackageData(x => { }, now), "cda", "sub code");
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
                        }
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
                    RecipientLinkType = envelopeData.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType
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
                    RecipientLinkType = packageData.DOCUMENT_PKG_RCPT_LINK.RecipientLinkType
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
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.Released);

                    yield return Map(new DocumentPackageStandAlone()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        EFFECTIVEDATE = null,
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageStandAlone()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        EFFECTIVEDATE = DateTimeOffset.Now.AddDays(2),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.PendingRelease);
                    yield return Map(new DocumentPackageStandAlone()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                        DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                        EFFECTIVEDATE = DateTimeOffset.Now.AddDays(-2),
                        ISDELETED = null,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 22,
                        NAME = "the name",
                    }, PackageStatus.Released);
                    yield return Map(new DocumentPackageStandAlone()
                    {
                        COMPANYID = 20,
                        DESCRIPTION = "the desc",
                        DOCUMENTPACKAGEID = 21,
                        DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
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
                    PublicToParticipantPortal = (package as DocumentPackageDistribution)?.PUBLICTOPARTICIPANTPORTAL == "Y",
                    Status = packageStatus,
                    TotalCompleted = package.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Completed),
                    TotalEnvelopeCount = package.DOCUMENT_ENVELOPES.Count(),
                    TotalErrors = package.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Error),
                    TotalReleased = package.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus != EnvelopeStatus.Voided)
                });
            }
        }

        private static string SerializeDateTime(DateTimeOffset dateTime)
        {
            return JsonConvert.DeserializeObject<string>(JsonConvert.SerializeObject(dateTime));
        }

    }

}
