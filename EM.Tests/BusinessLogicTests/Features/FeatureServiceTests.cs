using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Lookup;
using NSubstitute;
using System.Collections.Generic;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Features
{
    public class FeatureServiceTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FilterLookupTableCategories_Should_NotThrowIfNoFeatures()
        {
            // Arrange
            IList<LookupCategoryDomain> lookupCategoryDomains = Substitute.For<IList<LookupCategoryDomain>>();

            // Act
            FeatureService uut = this.CreateUnitUnderTest(new List<IFeature>());

            // Assert
            uut.FilterLookupTableCategories(default, lookupCategoryDomains);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FilterLookupTableCategories_Should_IterateAllFeatures()
        {
            // Arrange
            var lookupCategoryDomain = new LookupCategoryDomain();
            IList<LookupCategoryDomain> lookupCategoryDomains = Substitute.For<IList<LookupCategoryDomain>>();
            IEnumerable<LookupCategoryDomain> filtered1 = Substitute.For<IEnumerable<LookupCategoryDomain>>();
            IEnumerable<LookupCategoryDomain> filtered2 = new List<LookupCategoryDomain>() { lookupCategoryDomain };
            IFeature feature1 = Substitute.For<IFeature>();
            IFeature feature2 = Substitute.For<IFeature>();

            feature1.FilterLookupTableCategories(Arg.Any<int>(), lookupCategoryDomains)
                .Returns(filtered1);
            feature2.FilterLookupTableCategories(Arg.Any<int>(), filtered1)
                .Returns(filtered2);

            // Act
            FeatureService uut = this.CreateUnitUnderTest(new List<IFeature>() { feature1, feature2 });
            IList<LookupCategoryDomain> result = uut.FilterLookupTableCategories(default, lookupCategoryDomains);

            // Assert
            Assert.Collection(result, r => Assert.Equal(lookupCategoryDomain, r));
        }

        private FeatureService CreateUnitUnderTest(IReadOnlyList<IFeature> features)
        {
            return new FeatureService(features);
        }
    }
}
