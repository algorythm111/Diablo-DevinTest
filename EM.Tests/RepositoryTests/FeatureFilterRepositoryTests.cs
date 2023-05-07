using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.Features;
using EM.Entities.Helpers;
using EM.Entities.Lookups;
using EM.Entities.Repositories;
using EM.Entities.Users;
using NSubstitute;
using System.Collections.Generic;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class FeatureFilterRepositoryTests
    {
        [Theory]
        [InlineData(nameof(FeatureFilterKey.DocumentManagementLookupTable), nameof(FeatureFilterKey.DocumentManagementLookupTable), FeatureFilterKey.DocumentManagementLookupTable)]
        [Trait("TestCategory", "UnitTest")]
        public void GetFilteredLookupTableCategories_Should_JoinLookupTable(string filterKey1, string filterKey2, FeatureFilterKey inputKeyForLookupFilter)
        {
            // Arrange
            var lookup1 = new BS__LOOKUP_CATEGORY() { LOOKUPCATEGORYID = 1, LOOKUPCATEGORY = "Cat1" };
            var lookup2 = new BS__LOOKUP_CATEGORY() { LOOKUPCATEGORYID = 2, LOOKUPCATEGORY = "Cat2" };
            var lookup3 = new BS__LOOKUP_CATEGORY() { LOOKUPCATEGORYID = 3, LOOKUPCATEGORY = "Cat3" };
            var lookup4 = new BS__LOOKUP_CATEGORY() { LOOKUPCATEGORYID = 4, LOOKUPCATEGORY = "Cat4" };

            var featureFilter1 = new FEATURE_FILTER()
            {
                KEY = filterKey1,
                REFERENCEID = lookup1.LOOKUPCATEGORYID
            };
            var featureFilter2 = new FEATURE_FILTER()
            {
                KEY = filterKey2,
                REFERENCEID = lookup2.LOOKUPCATEGORYID
            };
            var featureFilter3 = new FEATURE_FILTER()
            {
                KEY = "SomethingElse",
                REFERENCEID = 1
            };

            IOracleContext oracleContext = Substitute.For<IOracleContext>();
            var lookupSet = new List<BS__LOOKUP_CATEGORY>()
            {
                lookup1, lookup2, lookup3, lookup4
            };
            oracleContext.WithMockData(x => x.BS__LOOKUP_CATEGORIES, lookupSet);
            var filterSet = new List<FEATURE_FILTER>()
            {
                featureFilter1,featureFilter2,featureFilter3
            };
            oracleContext.WithMockData(x => x.FEATURE_FILTERS, filterSet);

            // Act
            var uut = this.CreateUnitUnderTest(oracleContext);
            List<string> result = uut.GetFilteredLookupTableCategories(inputKeyForLookupFilter);

            // Assert
            Assert.Collection(result, r => Assert.Equal(r, lookup1.LOOKUPCATEGORY), r => Assert.Equal(r, lookup2.LOOKUPCATEGORY));
        }

        [Theory]
        [InlineData(nameof(FeatureFilterKey.FileManagerAccessibleMenus), nameof(FeatureFilterKey.FileManagerAccessibleMenus), FeatureFilterKey.FileManagerAccessibleMenus)]
        [InlineData(nameof(FeatureFilterKey.DocumentManagementAccessibleMenus), nameof(FeatureFilterKey.DocumentManagementAccessibleMenus), FeatureFilterKey.DocumentManagementAccessibleMenus)]
        [InlineData(nameof(FeatureFilterKey.DocumentManagementAccessibleMenusReplaced), nameof(FeatureFilterKey.DocumentManagementAccessibleMenusReplaced), FeatureFilterKey.DocumentManagementAccessibleMenusReplaced)]
        [InlineData(nameof(FeatureFilterKey.InvestorViewAccessibleMenus), nameof(FeatureFilterKey.InvestorViewAccessibleMenus), FeatureFilterKey.InvestorViewAccessibleMenus)]
        [InlineData(nameof(FeatureFilterKey.ProfitInterestUnitsAccessibleMenus), nameof(FeatureFilterKey.ProfitInterestUnitsAccessibleMenus), FeatureFilterKey.ProfitInterestUnitsAccessibleMenus)]
        [Trait("TestCategory", "UnitTest")]
        public void GetFilteredAccessibleMenus_Should_JoinFilteredMenus(string filterKey1, string filterKey2, FeatureFilterKey inputKeyForMenuFilter)
        {
            // Arrange
            var route1 = new EMS_VIEW_ROUTE_SECURITY() { ROUTEID = 1, ROUTE = "Route1" };
            var route2 = new EMS_VIEW_ROUTE_SECURITY() { ROUTEID = 2, ROUTE = "Route2" };
            var route3 = new EMS_VIEW_ROUTE_SECURITY() { ROUTEID = 3, ROUTE = "Route3" };
            var route4 = new EMS_VIEW_ROUTE_SECURITY() { ROUTEID = 4, ROUTE = "Route4" };

            var featureFilter1 = new FEATURE_FILTER()
            {
                KEY = filterKey1,
                REFERENCEID = route1.ROUTEID
            };
            var featureFilter2 = new FEATURE_FILTER()
            {
                KEY = filterKey2,
                REFERENCEID = route2.ROUTEID
            };
            var featureFilter3 = new FEATURE_FILTER()
            {
                KEY = "SomethingElse",
                REFERENCEID = route3.ROUTEID
            };

            IOracleContext oracleContext = Substitute.For<IOracleContext>();
            var routeSet = new List<EMS_VIEW_ROUTE_SECURITY>()
            {
                route1, route2, route3, route4
            };
            oracleContext.WithMockData(x => x.EMS_VIEW_ROUTE_SECURITY, routeSet);
            var filterSet = new List<FEATURE_FILTER>()
            {
                featureFilter1,featureFilter2,featureFilter3
            };
            oracleContext.WithMockData(x => x.FEATURE_FILTERS, filterSet);

            // Act
            var uut = this.CreateUnitUnderTest(oracleContext);
            List<string> result = uut.GetFilteredAccessibleMenus(inputKeyForMenuFilter);

            // Assert
            Assert.Collection(result, r => Assert.Equal(r, route1.ROUTE), r => Assert.Equal(r, route2.ROUTE));
        }

        private FeatureFilterRepository CreateUnitUnderTest(IOracleContext oracleContext)
        {
            return new FeatureFilterRepository(oracleContext, new FeatureFilterKeyEnumTranslator());
        }
    }
}
