using EM.BusinessLogic.com.netsuite.webservices;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Lookup;
using Microsoft.Extensions.Logging;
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

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FilterAccessibleMenus_Should_NotThrowIfNoFeatures()
        {
            // Arrange
            var lookupCategoryDomains = new List<string>() { "one" };

            // Act
            FeatureService uut = this.CreateUnitUnderTest(new List<IFeature>());

            // Assert
            uut.FilterAccessibleMenus(default, lookupCategoryDomains, null);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FilterAccessibleMenus_Should_IterateAllFeatures()
        {
            // Arrange
            string menu = "menu";
            var menus = new List<string>();
            IEnumerable<string> filtered1 = Substitute.For<IEnumerable<string>>();
            IEnumerable<string> filtered2 = new List<string>() { menu };
            IFeature feature1 = Substitute.For<IFeature>();
            IFeature feature2 = Substitute.For<IFeature>();

            feature1.FilterAccessibleMenus(Arg.Any<int>(), menus, null)
                .Returns(filtered1);
            feature2.FilterAccessibleMenus(Arg.Any<int>(), filtered1, null)
                .Returns(filtered2);

            // Act
            FeatureService uut = this.CreateUnitUnderTest(new List<IFeature>() { feature1, feature2 });
            List<string> result = uut.FilterAccessibleMenus(default, menus, null);

            // Assert
            Assert.Collection(result, r => Assert.Equal(menu, r));
        }

        private FeatureService CreateUnitUnderTest(IReadOnlyList<IFeature> features,
            ILogger<FeatureService> logger = null)
        {
            return new FeatureService(features, logger);
        }
    }
}
