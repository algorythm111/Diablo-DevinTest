using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Features.Enums;
using EM.Entities;
using EM.Entities.Features;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class FeatureRepositoryUnitTests
    {
        private readonly IOracleContext _oracleContext = Substitute.For<IOracleContext>();

        [Theory]
        [InlineData(FeatureCode.Onboarding)]
        [InlineData(FeatureCode.LongShares)]
        [InlineData(FeatureCode.DocumentManagement)]
        [InlineData(FeatureCode.EnablePreClearance)]
        [Trait("TestCategory", "UnitTest")]
        public void NotificationAutomationShouldBeEnabledWhenFeatureIsEnabled(FeatureCode featureCode)
        {
            // Arrange
            const int companyId = 12345;

            _oracleContext.WithMockData(c => c.EMS_FEATURES, new EMS_FEATURE
            {
                FEATURECODE = featureCode.ToString(),
                EMS_FEATURE_PARTNER = new List<EMS_FEATURE_PARTNER>
                {
                    new EMS_FEATURE_PARTNER
                    {
                        ENABLED = "Y",
                        EMS_FEATURE_PARTNER_ISSUER = new List<EMS_FEATURE_PARTNER_ISSUER>()
                        {
                            new EMS_FEATURE_PARTNER_ISSUER()
                            {
                                ENABLED = "Y",
                                COMPANYID = companyId,
                            }
                        }
                    }
                }
            });

            var featureRepository = new FeatureRepository(_oracleContext);

            // Act
            var isNotificationAutomationEnabled = featureRepository.IsNotificationAutomationEnabled(companyId);

            // Assert
            isNotificationAutomationEnabled.Should().BeTrue();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void NotificationAutomationShouldBeDisabledWhenFeaturesAreDisabled()
        {
            // Arrange
            const int companyId = 12345;

            _oracleContext.WithMockData(c => c.EMS_FEATURES, new[]
                {
                    FeatureCode.Onboarding,
                    FeatureCode.LongShares,
                    FeatureCode.DocumentManagement,
                    FeatureCode.EnablePreClearance
                }
                .Select(featureCode => new EMS_FEATURE
                {
                    FEATURECODE = featureCode.ToString(),
                    EMS_FEATURE_PARTNER = new List<EMS_FEATURE_PARTNER>
                    {
                        new EMS_FEATURE_PARTNER
                        {
                            ENABLED = "Y",
                            EMS_FEATURE_PARTNER_ISSUER = new List<EMS_FEATURE_PARTNER_ISSUER>()
                            {
                                new EMS_FEATURE_PARTNER_ISSUER()
                                {
                                    ENABLED = "N",
                                    COMPANYID = companyId,
                                }
                            }
                        }
                    }
                })
                .ToArray()
            );

            var featureRepository = new FeatureRepository(_oracleContext);

            // Act
            var isNotificationAutomationEnabled = featureRepository.IsNotificationAutomationEnabled(companyId);

            // Assert
            isNotificationAutomationEnabled.Should().BeFalse();
        }
    }
}