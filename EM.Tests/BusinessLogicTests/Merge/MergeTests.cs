using EM.BusinessLogic.Merge;
using EM.BusinessLogic.Merge.Tags;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Merge
{
    [Trait("TestCategory", "UnitTest")]
    public class MergeTests : BaseTest
    {
        private ILogger<MergeTests> logger;
        private readonly Merger merge;

        public MergeTests()
        {
            logger = GetLogger<MergeTests>();

            // Arrange
            var mergeContext = Substitute.For<MergeContext>(new MergeContextParams());
            merge = new Merger(mergeContext);
        }

        [Fact]
        public void YearTag()
        {
            var result = merge.Text("\u00a9 [[CopyrightYear]]");
            Assert.Equal($"\u00a9 {DateTime.Today.Year}", result);
        }

        [Theory]
        [InlineData("[[FirstName]]", "LastName", 0)]
        [InlineData("[[FirstName]]", "FirstName", 1)]
        [InlineData("[[FirstName]] [[FirstName]]", "FirstName", 2)]
        public void GetMergeTagsByKey(string i, string k, int c)
        {
            // Act
            var output = merge.GetMergeTokens(i, k).Count();

            // Assert
            Assert.Equal(c, output);
        }

        [Theory]
        [InlineData("[[LastName]]", 0)]
        [InlineData("[[FULLNAME]]", 1)]
        [InlineData("[[FullName]] [[DISPLAYNAME]]", 2)]
        public void GetMergeTagsByType(string i, int c)
        {
            // Act
            var output = merge.GetMergeTokens<DisplayNameTag>(i).Count();

            // Assert
            Assert.Equal(c, output);
        }

        [Theory]
        [InlineData("[[]]", 0, 0)]
        [InlineData("[[MaxShares]]", 1, 0)]
        [InlineData("[[MaxShares]] [[MaxSharesWords]]", 1, 1)]
        [InlineData("[[MaxSharesWords]] [[MaxSharesWords]]", 0, 2)]
        public void GetMergeTagsByDerivedType(string i, int e1, int e2)
        {
            // Act
            var c1 = merge.GetMergeTokens<MaxSharesTag>(i).Count();
            var c2 = merge.GetMergeTokens<MaxSharesWordsTag>(i).Count();

            // Assert
            Assert.Equal(e1, c1);
            Assert.Equal(e2, c2);
        }

        [Theory]
        [InlineData("[[HexToken:64|#]]", typeof(HexTokenTag), "#", "64")]
        [InlineData("[[DigitToken:1:2:3:4:5|12345]]", typeof(DigitTokenTag), "12345", "1", "2", "3", "4", "5")]
        public void GetMergeTagParams(string i, Type t, string d, params string[] p)
        {
            // Act
            var output = merge.GetMergeTokens(i).Single();

            // Assert
            Assert.Equal(t, output.MergeTag.GetType());
            Assert.Equal(p, output.Parameters);
            Assert.Equal(d, output.DefaultValue);
        }

        [Fact]
        public void MergePartnerTagFromCache()
        {
            // Arrange
            var dic = new Dictionary<string, string>() { { "Tag1", "Value1" }, { "Tag3", "Value3" } };
            string input = "[[Partner:Tag1]] [[Partner:Tag2|DefaultValue2]] [[Partner:Tag3|DefaultValue3]]";
            string expectedOutput = "Value1 DefaultValue2 Value3";

            var mergeContext = Substitute.For<MergeContext>(new MergeContextParams());
            mergeContext.WithPartnerDictionary(dic);

            var merge = new Merger(mergeContext);

            // Act
            var output = merge.Text(input);

            // Assert
            Assert.Equal(expectedOutput, output);
        }

        [Theory]
        [InlineData(typeof(EmailAddressTag), "[[EmailAddress]]", "mail@example.com", "mail@example.com")]
        [InlineData(typeof(EmailAddressTag), "[[FirstName]]", "John", "[[FirstName]]")]
        public void MergeTagOverrideTest(Type t, string i, string o, string e)
        {
            var mergeContext = Substitute.For<MergeContext>(new MergeContextParams())
                .Overriding(t, o);
            var merge = new Merger(mergeContext);

            var output = merge.Text(i);
            Assert.Equal(e, output);

        }

        [Theory]
        [InlineData("1/1/2021", "first of January two thousand and twenty-one")]
        [InlineData("2/2/2022", "second of February two thousand and twenty-two")]
        [InlineData("3/3/2023", "third of March two thousand and twenty-three")]
        [InlineData("4/7/2024", "seventh of April two thousand and twenty-four")]
        [InlineData("12/31/2025", "thirty-first of December two thousand and twenty-five")]
        public void DateToWordsTest(string d, string e)
        {
            var date = DateTime.Parse(d, CultureInfo.InvariantCulture);
            var r = new ToWordsConverter().Convert(date);
            Assert.Equal(e, r);
        }

        [Theory]
        [InlineData(0, "zero")]
        [InlineData(0.0, "zero")]
        [InlineData(0.1, "zero and one tenth")]
        [InlineData(1, "one")]
        [InlineData(10, "ten")]
        [InlineData(100, "one hundred")]
        [InlineData(1.1, "one and one tenth")]
        [InlineData(1.02, "one and two hundredth")]
        [InlineData(1.003, "one and three thousandth")]
        [InlineData(1.0004, "one and four ten thousandth")]
        [InlineData(1.00005, "one and five hundred thousandth")]
        [InlineData(1.000006, "one and six millionth")]
        [InlineData(1.0000007, "one and seven ten millionth")]
        [InlineData(1.00000008, "one and eight hundred millionth")]
        [InlineData(1.000000009, "one and nine billionth")]
        [InlineData(123.456, "one hundred and twenty-three and four hundred and fifty-six thousandth")]
        public void DecimalToWordsTest(decimal i, string e)
        {
            var r = new ToWordsConverter().Convert(i);
            Assert.Equal(e, r);
        }

        [Fact(Skip = "DEV Utility Test")]
        public void ListTags()
        {
            var tagType = typeof(MergeTag);
            var tagTypes = tagType.Assembly.GetTypes()
                .Where(x => x.IsVisible && !x.IsAbstract && x.Namespace == tagType.Namespace)
                .OrderBy(x => x.Name);

            var tags = tagTypes.SelectMany(x =>
            {
                var propInfo = tagType.GetProperty("Keys", BindingFlags.NonPublic | BindingFlags.Instance);

                if (propInfo != null)
                {
                    var tagInstance = (MergeTag)Activator.CreateInstance(x, new object[] { null });
                    if (propInfo.GetValue(tagInstance) is IEnumerable<string> keys)
                    {
                        if (tagInstance.Indexed)
                        {
                            return keys.SelectMany(k => Enumerable.Range(1, 10).Select(i => k + i));
                        }
                        return keys;
                    }
                }

                return Enumerable.Empty<string>();
            });


            var list = string.Join(Environment.NewLine, tags.Select(x => $"{x}: [[{x}]]"));

            logger.LogDebug(list);
        }
    }
}
