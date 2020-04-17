using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.Features;
using EM.Entities.Helpers;
using EM.Entities.Lookups;
using EM.Entities.Repositories;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class FeatureFilterRepositoryTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetFilteredLookupTableCategories_Should_JoinLookupTable()
        {
            // Arrange
            var lookup1 = new BS__LOOKUP_CATEGORY() { LOOKUPCATEGORYID = 1, LOOKUPCATEGORY = "Cat1" };
            var lookup2 = new BS__LOOKUP_CATEGORY() { LOOKUPCATEGORYID = 2, LOOKUPCATEGORY = "Cat2" };
            var lookup3 = new BS__LOOKUP_CATEGORY() { LOOKUPCATEGORYID = 3, LOOKUPCATEGORY = "Cat3" };
            var lookup4 = new BS__LOOKUP_CATEGORY() { LOOKUPCATEGORYID = 4, LOOKUPCATEGORY = "Cat4" };

            var featureFilter1 = new FEATURE_FILTER()
            {
                KEY = nameof(FeatureFilterKey.DocumentManagementLookupTable),
                REFERENCEID = lookup1.LOOKUPCATEGORYID
            };
            var featureFilter2 = new FEATURE_FILTER()
            {
                KEY = nameof(FeatureFilterKey.DocumentManagementLookupTable),
                REFERENCEID = lookup2.LOOKUPCATEGORYID
            };
            var featureFilter3 = new FEATURE_FILTER()
            {
                KEY = "SomethingElse",
                REFERENCEID = 1
            };

            IOracleContext oracleContext = Substitute.For<IOracleContext>();
            var lookupSet = this.ConfigureMockDbSet(new List<BS__LOOKUP_CATEGORY>()
            {
                lookup1, lookup2, lookup3, lookup4
            }.AsQueryable());
            oracleContext.BS__LOOKUP_CATEGORIES.Returns(lookupSet);
            var filterSet = this.ConfigureMockDbSet(new List<FEATURE_FILTER>()
            {
                featureFilter1,featureFilter2,featureFilter3
            }.AsQueryable());
            oracleContext.FEATURE_FILTERS.Returns(filterSet);

            // Act
            var uut = this.CreateUnitUnderTest(oracleContext);
            List<string> result = uut.GetFilteredLookupTableCategories(FeatureFilterKey.DocumentManagementLookupTable);

            // Assert
            Assert.Collection(result, r => Assert.Equal(r, lookup1.LOOKUPCATEGORY), r => Assert.Equal(r, lookup2.LOOKUPCATEGORY));
        }

        private FeatureFilterRepository CreateUnitUnderTest(IOracleContext oracleContext)
        {
            return new FeatureFilterRepository(oracleContext, new FeatureFilterKeyEnumTranslator());
        }

        private DbSet<T> ConfigureMockDbSet<T>(IQueryable<T> data)
            where T : class
        {
            DbSet<T> dbset = Substitute.For<DbSet<T>, IQueryable<T>>();
            ((IQueryable<T>)dbset).Provider.Returns(data.Provider);
            ((IQueryable<T>)dbset).Expression.Returns(data.Expression);
            ((IQueryable<T>)dbset).ElementType.Returns(data.ElementType);
            ((IQueryable<T>)dbset).GetEnumerator().Returns(data.GetEnumerator());
            return dbset;
        }
    }
}
