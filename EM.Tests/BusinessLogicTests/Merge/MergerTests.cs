using EM.BusinessLogic.Merge;
using EM.BusinessLogic.Merge.Tags;
using NSubstitute;
using System;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Merge
{
    [Trait("TestCategory", "UnitTest")]
    public class MergerTests : BaseTest
    {
        private readonly Merger merge;

        public MergerTests()
        {
            // Arrange
            var mergeContext = Substitute.For<MergeContext>(new MergeContextParams());
            merge = new Merger(mergeContext);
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
    }
}
