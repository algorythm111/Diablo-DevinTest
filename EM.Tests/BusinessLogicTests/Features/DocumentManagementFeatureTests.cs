using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Features
{
    public class DocumentManagementFeatureTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FilterLookupTableCategories_Should_FilterLookupTablesIfPrivateMarketTurnedOff()
        {
            // Arrange
            var lookup1 = new LookupCategoryDomain() { Category = "Cat1" };
            var lookup2 = new LookupCategoryDomain() { Category = "Cat2" };
            IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
            IFeatureFilterRepository featureFilterRepository = Substitute.For<IFeatureFilterRepository>();
            ISchemaPropertiesRepository schemaPropertiesRepository = Substitute.For<ISchemaPropertiesRepository>();

            schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", Arg.Any<string>())
                .Returns("off"); // Return anything but ON
            featureRepository.IsFeatureEnabled(Arg.Any<FeatureCode>(), Arg.Any<decimal>())
                .Returns(new IsFeatureEnabledResult(default, true, default, default));
            featureFilterRepository.GetFilteredLookupTableCategories(FeatureFilterKey.DocumentManagementLookupTable)
                .Returns(new List<string>() { lookup1.Category });

            // Act
            DocumentManagementFeature uut = this.CreateUnitUnderTest(featureRepository, featureFilterRepository, schemaPropertiesRepository);
            List<LookupCategoryDomain> results = uut.FilterLookupTableCategories(default, new List<LookupCategoryDomain>() { lookup1, lookup2 })
                .ToList();

            // Assert
            Assert.Collection(results, r => Assert.Equal(lookup2, r));
            schemaPropertiesRepository.Received(1).GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", Arg.Any<string>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FilterLookupTableCategories_Should_FilterLookupTablesIfFeatureNotEnabledForCompany()
        {
            // Arrange
            int companyId = 42;
            var lookup1 = new LookupCategoryDomain() { Category = "Cat1" };
            var lookup2 = new LookupCategoryDomain() { Category = "Cat2" };
            IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
            IFeatureFilterRepository featureFilterRepository = Substitute.For<IFeatureFilterRepository>();
            ISchemaPropertiesRepository schemaPropertiesRepository = Substitute.For<ISchemaPropertiesRepository>();

            schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", Arg.Any<string>())
                .Returns("ON");
            featureRepository.IsFeatureEnabled(Arg.Any<FeatureCode>(), companyId)
                .Returns(new IsFeatureEnabledResult(default, false, default, default));
            featureFilterRepository.GetFilteredLookupTableCategories(FeatureFilterKey.DocumentManagementLookupTable)
                .Returns(new List<string>() { lookup2.Category });

            // Act
            DocumentManagementFeature uut = this.CreateUnitUnderTest(featureRepository, featureFilterRepository, schemaPropertiesRepository);
            List<LookupCategoryDomain> results = uut.FilterLookupTableCategories(companyId, new List<LookupCategoryDomain>() { lookup1, lookup2 })
                .ToList();

            // Assert
            Assert.Collection(results, r => Assert.Equal(lookup1, r));
            featureRepository.Received(1).IsFeatureEnabled(FeatureCode.DocumentManagement, companyId);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FilterLookupTableCategories_Should_NotFilterIfFeatureEnabledForCompany()
        {
            // Arrange
            int companyId = 42;
            var lookup1 = new LookupCategoryDomain() { Category = "Cat1" };
            var lookup2 = new LookupCategoryDomain() { Category = "Cat2" };
            IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
            IFeatureFilterRepository featureFilterRepository = Substitute.For<IFeatureFilterRepository>();
            ISchemaPropertiesRepository schemaPropertiesRepository = Substitute.For<ISchemaPropertiesRepository>();

            schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", Arg.Any<string>())
                .Returns("ON");
            featureRepository.IsFeatureEnabled(Arg.Any<FeatureCode>(), companyId)
                .Returns(new IsFeatureEnabledResult(default, true, default, default));
            featureFilterRepository.GetFilteredLookupTableCategories(FeatureFilterKey.DocumentManagementLookupTable)
                .Returns(new List<string>() { lookup2.Category });

            // Act
            DocumentManagementFeature uut = this.CreateUnitUnderTest(featureRepository, featureFilterRepository, schemaPropertiesRepository);
            List<LookupCategoryDomain> results = uut.FilterLookupTableCategories(companyId, new List<LookupCategoryDomain>() { lookup1, lookup2 })
                .ToList();

            // Assert
            Assert.Collection(results, r => Assert.Equal(lookup1, r), r => Assert.Equal(lookup2, r));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FilterAccessibleMenus_Should_FilterMenusIfPrivateMarketTurnedOff()
        {
            // Arrange
            string menu1 = "menu1";
            string menu2 = "menu2";
            IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
            IFeatureFilterRepository featureFilterRepository = Substitute.For<IFeatureFilterRepository>();
            ISchemaPropertiesRepository schemaPropertiesRepository = Substitute.For<ISchemaPropertiesRepository>();

            schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", Arg.Any<string>())
                .Returns("off"); // Return anything but ON
            featureRepository.IsFeatureEnabled(Arg.Any<FeatureCode>(), Arg.Any<decimal>())
                .Returns(new IsFeatureEnabledResult(default, true, default, default));
            featureFilterRepository.GetFilteredAccessibleMenus(FeatureFilterKey.DocumentManagementAccessibleMenus)
                .Returns(new List<string>() { menu1 });

            // Act
            DocumentManagementFeature uut = this.CreateUnitUnderTest(featureRepository, featureFilterRepository, schemaPropertiesRepository);
            List<string> results = uut.FilterAccessibleMenus(default, new List<string>() { menu1, menu2 }, null)
                .ToList();

            // Assert
            Assert.Collection(results, r => Assert.Equal(menu2, r));
            schemaPropertiesRepository.Received(1).GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", Arg.Any<string>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FilterAccessibleMenus_Should_FilterFeatureMenusIfFeatureNotEnabledForCompany()
        {
            // Arrange
            int companyId = 42;
            string menu1 = "menu1";
            string menu2 = "menu2";
            var feaCodes = new List<FeatureCode>();
            IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
            IFeatureFilterRepository featureFilterRepository = Substitute.For<IFeatureFilterRepository>();
            ISchemaPropertiesRepository schemaPropertiesRepository = Substitute.For<ISchemaPropertiesRepository>();

            schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", Arg.Any<string>())
                .Returns("ON");
            featureRepository.IsFeatureEnabled(Arg.Any<FeatureCode>(), companyId)
                .Returns(new IsFeatureEnabledResult(default, false, default, default));
            featureFilterRepository.GetFilteredAccessibleMenus(FeatureFilterKey.DocumentManagementAccessibleMenus)
                .Returns(new List<string>() { menu1 });
            featureFilterRepository.GetFilteredAccessibleMenus(FeatureFilterKey.DocumentManagementAccessibleMenusReplaced)
                .Returns(new List<string>() { menu2 });

            // Act
            DocumentManagementFeature uut = this.CreateUnitUnderTest(featureRepository, featureFilterRepository, schemaPropertiesRepository);
            List<string> results = uut.FilterAccessibleMenus(companyId, new List<string>() { menu1, menu2 }, feaCodes)
                .ToList();

            // Assert
            Assert.Collection(results, r => Assert.Equal(menu2, r));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void FilterAccessibleMenus_Should_FilterReplacedMenusIfFeatureEnabledForCompany()
        {
            // Arrange
            int companyId = 42;
            string menu1 = "menu1";
            string menu2 = "menu2";
            var feaCodes = new List<FeatureCode>() { FeatureCode.DocumentManagement };
            IFeatureRepository featureRepository = Substitute.For<IFeatureRepository>();
            IFeatureFilterRepository featureFilterRepository = Substitute.For<IFeatureFilterRepository>();
            ISchemaPropertiesRepository schemaPropertiesRepository = Substitute.For<ISchemaPropertiesRepository>();

            schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", Arg.Any<string>())
                .Returns("ON");
            featureRepository.IsFeatureEnabled(Arg.Any<FeatureCode>(), companyId)
                .Returns(new IsFeatureEnabledResult(default, true, default, default));
            featureFilterRepository.GetFilteredAccessibleMenus(FeatureFilterKey.DocumentManagementAccessibleMenus)
                .Returns(new List<string>() { menu1 });
            featureFilterRepository.GetFilteredAccessibleMenus(FeatureFilterKey.DocumentManagementAccessibleMenusReplaced)
                .Returns(new List<string>() { menu2 });

            // Act
            DocumentManagementFeature uut = this.CreateUnitUnderTest(featureRepository, featureFilterRepository, schemaPropertiesRepository);
            List<string> results = uut.FilterAccessibleMenus(companyId, new List<string>() { menu1, menu2 }, feaCodes)
                .ToList();

            // Assert
            Assert.Collection(results, r => Assert.Equal(menu1, r));
        }


        private DocumentManagementFeature CreateUnitUnderTest(IFeatureRepository featureRepository,
            IFeatureFilterRepository featureFilterRepository,
            ISchemaPropertiesRepository schemaPropertiesRepository,
            IDocumentManagementNotificationRepository documentManagementNotificationRepository = null)
        {
            return new DocumentManagementFeature(featureRepository, featureFilterRepository, schemaPropertiesRepository, documentManagementNotificationRepository);
        }
    }
}
