using EM.Entities.Extensions;
using EM.Utilities.Extensions;
using FluentAssertions;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.EntityTests.Extensions
{
    enum TestEnum
    {
        First,
        Second,
        Third
    }

    [Trait("TestCategory", "UnitTest")]
    public class ExpressionExtensionsTests
    {
        [Theory]
        [InlineData(TestEnum.First)]
        [InlineData(TestEnum.Second)]
        [InlineData(TestEnum.Third)]
        internal void GetEnumFilter_Should_FilterSingle(TestEnum testEnum)
        {
            // Arrange
            var data = Enum.GetValues(typeof(TestEnum)).OfType<TestEnum>()
                .Select(x => new TestEnumContainer() { TheEnum = x })
                .ToList();

            // Act
            Expression<Func<TestEnumContainer, bool>> ex = PredicateBuilder.True<TestEnumContainer>()
                .AndEnumFilter(x => x.TheEnum, (x, x1) => x.TheEnum == x1,
                new Dictionary<string, List<string>>()
                {
                    {nameof(TestEnumContainer.TheEnum).FormatCamelCase(), new List<string>(){ testEnum.ToString()} }
                })
                .Expand();
            var res = data.AsQueryable().Where(ex).ToList();

            // Assert
            res.Should()
                .ContainSingle()
                .Which
                .TheEnum
                .Should()
                .Be(testEnum);
        }

        [Fact]
        internal void GetEnumFilter_Should_FilterMultiple()
        {
            // Arrange
            var data = Enum.GetValues(typeof(TestEnum)).OfType<TestEnum>()
                .Select(x => new TestEnumContainer() { TheEnum = x })
                .ToList();

            // Act
            Expression<Func<TestEnumContainer, bool>> ex = PredicateBuilder.True<TestEnumContainer>()
                .AndEnumFilter(x => x.TheEnum, (x, x1) => x.TheEnum == x1,
                new Dictionary<string, List<string>>()
                {
                    {nameof(TestEnumContainer.TheEnum).FormatCamelCase(), Enum.GetValues(typeof(TestEnum)).OfType<TestEnum>().Skip(1).Select(x => x.ToString()).ToList() }
                });
            var res = data.AsQueryable().Where(ex).ToList();

            // Assert
            res.Should().BeEquivalentTo(data.Where(d => d.TheEnum != TestEnum.First));
        }

        [Fact]
        internal void GetEnumFilter_Should_FilterAll()
        {
            // Arrange
            var data = Enum.GetValues(typeof(TestEnum)).OfType<TestEnum>()
                .Select(x => new TestEnumContainer() { TheEnum = x })
                .ToList();

            // Act
            Expression<Func<TestEnumContainer, bool>> ex = PredicateBuilder.True<TestEnumContainer>()
                .AndEnumFilter(x => x.TheEnum, (x, x1) => x.TheEnum == x1,
                new Dictionary<string, List<string>>()
                {
                    {nameof(TestEnumContainer.TheEnum).FormatCamelCase(), Enum.GetValues(typeof(TestEnum)).OfType<TestEnum>().Select(x => x.ToString()).ToList() }
                });
            var res = data.AsQueryable().Where(ex).ToList();

            // Assert
            res.Should().BeEquivalentTo(data);
        }

        [Fact]
        internal void GetEnumFilter_Should_FilterNone()
        {
            // Arrange
            var data = Enum.GetValues(typeof(TestEnum)).OfType<TestEnum>()
                .Select(x => new TestEnumContainer() { TheEnum = x })
                .ToList();

            // Act
            Expression<Func<TestEnumContainer, bool>> ex = PredicateBuilder.True<TestEnumContainer>()
                .AndEnumFilter(x => x.TheEnum, (x, x1) => x.TheEnum == x1, null);
            var res = data.AsQueryable().Where(ex).ToList();

            // Assert
            res.Should().BeEquivalentTo(data);
        }

        private class TestEnumContainer
        {
            public TestEnum TheEnum { get; set; }
        }
    }
}
