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
            var mergeContext = Substitute.For<MergeContext>(null, null, null, null, null, null, null, null);
            merge = new Merger(mergeContext);
        }

        [Theory]
        [InlineData("[[FirstName]]", "LastName", 0)]
        [InlineData("[[FirstName]]", "FirstName", 1)]
        [InlineData("[[FirstName]] [[FirstName]]", "FirstName", 2)]
        public void GetMergeTagsByKey(string i, string k, int c)
        {
            // Act
            var output = merge.GetMergeTags(i, k).Count();

            // Assert
            Assert.Equal(c, output);
        }

        [Theory]
        [InlineData("[[LastName]]", 0)]
        [InlineData("[[FirstName]]", 1)]
        [InlineData("[[FirstName]] [[FirstName]]", 2)]
        public void GetMergeTagsByType(string i, int c)
        {
            // Act
            var output = merge.GetMergeTags<FirstNameTag>(i).Count();

            // Assert
            Assert.Equal(c, output);
        }

        [Theory]
        [InlineData("[[HexToken:64|#]]", typeof(HexTokenTag), "64", "#")]
        public void GetMergeTagParams(string i, Type t, string p, string d)
        {
            // Act
            var output = merge.GetMergeTags(i).Single();

            // Assert
            Assert.Equal(t, output.MergeTag.GetType());
            Assert.Equal(p, output.Parameters[0]);
            Assert.Equal(d, output.DefaultValue);
        }
    }
}
