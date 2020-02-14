using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.DTO.Securities;
using EM.Tests.Fixtures;
using EM.Utilities.Extensions;
using Xunit;

// ReSharper disable InconsistentNaming
// ReSharper disable JoinDeclarationAndInitializer

namespace EM.Tests.MappingTests
{
    public class SecurityMapperTests
    {
        public SecurityMapperTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void CanCreateSecurityBusinessObjectWithExpectedDefaultEnumValues()
        {
            // Arrange
            const DividendsAccrualFrequencyType expectedDividendsAccrualFrequencyType = DividendsAccrualFrequencyType.NA;
            const DividendsPaidUponType expectedDividendsPaidUponTypeValue = DividendsPaidUponType.Neither;
            Security security;

            // Act
            security = CreateValidSecurity();

            // Assert
            Assert.NotNull(security);
            Assert.Equal(expectedDividendsAccrualFrequencyType, security.DividendsAccrualFrequency);
            Assert.Equal(expectedDividendsPaidUponTypeValue, security.DividendsPaidConvertible);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void CanMapDividendsAccrualFrequencyPropertyFromSecurityDTOToSecuritySuccessfully()
        {
            // Arrange
            const DividendsAccrualFrequencyType defaultDividendsAccrualFrequency = default(DividendsAccrualFrequencyType);
            const DividendsAccrualFrequencyType annually = DividendsAccrualFrequencyType.Annually;
            const DividendsAccrualFrequencyType daily = DividendsAccrualFrequencyType.Daily;
            const DividendsAccrualFrequencyType monthly = DividendsAccrualFrequencyType.Monthly;
            const DividendsAccrualFrequencyType na = DividendsAccrualFrequencyType.NA;
            const DividendsAccrualFrequencyType quarterly = DividendsAccrualFrequencyType.Quarterly;
            const DividendsAccrualFrequencyType semiAnnually = DividendsAccrualFrequencyType.SemiAnnually;
            
            var      dto = CreateValidSecurityDto();
            Security securityDefault, annuallySecurity, dailySecurity, monthlySecurity, naSecurity, quarterlySecurity, semiAnnuallySecurity;

            // Act
            securityDefault = Mapper.Map<SecurityDTO, Security>(dto);
            dto.DividendsAccrualFrequency = annually.GetDescription();
            annuallySecurity = Mapper.Map<SecurityDTO, Security>(dto);
            dto.DividendsAccrualFrequency = daily.GetDescription();
            dailySecurity = Mapper.Map<SecurityDTO, Security>(dto);
            dto.DividendsAccrualFrequency = monthly.GetDescription();
            monthlySecurity = Mapper.Map<SecurityDTO, Security>(dto);
            dto.DividendsAccrualFrequency = na.GetDescription();
            naSecurity = Mapper.Map<SecurityDTO, Security>(dto);
            dto.DividendsAccrualFrequency = quarterly.GetDescription();
            quarterlySecurity = Mapper.Map<SecurityDTO, Security>(dto);
            dto.DividendsAccrualFrequency = semiAnnually.GetDescription();
            semiAnnuallySecurity = Mapper.Map<SecurityDTO, Security>(dto);

            // Assert
            Assert.NotNull(securityDefault);
            Assert.Equal(dto.Id, securityDefault.Id);
            Assert.Equal(defaultDividendsAccrualFrequency, securityDefault.DividendsAccrualFrequency);

            Assert.NotNull(annuallySecurity);
            Assert.Equal(annually, annuallySecurity.DividendsAccrualFrequency);
            Assert.NotNull(dailySecurity);
            Assert.Equal(daily, dailySecurity.DividendsAccrualFrequency);
            Assert.NotNull(monthlySecurity);
            Assert.Equal(monthly, monthlySecurity.DividendsAccrualFrequency);
            Assert.NotNull(naSecurity);
            Assert.Equal(na, naSecurity.DividendsAccrualFrequency);
            Assert.NotNull(quarterlySecurity);
            Assert.Equal(quarterly, quarterlySecurity.DividendsAccrualFrequency);
            Assert.NotNull(semiAnnuallySecurity);
            Assert.Equal(semiAnnually, semiAnnuallySecurity.DividendsAccrualFrequency);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void CanMapDividendsPaidConvertiblePropertyFromSecurityDTOToSecuritySuccessfully()
        {
            // Arrange
            const DividendsPaidUponType defaultDividendsPaidUponTypeValue = default(DividendsPaidUponType);
            const DividendsPaidUponType both = DividendsPaidUponType.Both;
            const DividendsPaidUponType conversion = DividendsPaidUponType.Conversion;
            const DividendsPaidUponType liquidation = DividendsPaidUponType.Liquidation;
            const DividendsPaidUponType neither = DividendsPaidUponType.Neither;

            var      dto = CreateValidSecurityDto();
            Security securityDefault, bothSecurity, conversionSecurity, liquidationSecurity, neitherSecurity;

            // Act
            securityDefault = Mapper.Map<SecurityDTO, Security>(dto);
            dto.DividendsPaidConvertible = both.GetDescription();
            bothSecurity = Mapper.Map<SecurityDTO, Security>(dto);
            dto.DividendsPaidConvertible = conversion.GetDescription();
            conversionSecurity = Mapper.Map<SecurityDTO, Security>(dto);
            dto.DividendsPaidConvertible = liquidation.GetDescription();
            liquidationSecurity = Mapper.Map<SecurityDTO, Security>(dto);
            dto.DividendsPaidConvertible = neither.GetDescription();
            neitherSecurity = Mapper.Map<SecurityDTO, Security>(dto);

            // Assert
            Assert.NotNull(securityDefault);
            Assert.Equal(dto.Id, securityDefault.Id);
            Assert.Equal(defaultDividendsPaidUponTypeValue, securityDefault.DividendsPaidConvertible);

            Assert.NotNull(bothSecurity);
            Assert.Equal(both, bothSecurity.DividendsPaidConvertible);
            Assert.NotNull(conversionSecurity);
            Assert.Equal(conversion, conversionSecurity.DividendsPaidConvertible);
            Assert.NotNull(liquidationSecurity);
            Assert.Equal(liquidation, liquidationSecurity.DividendsPaidConvertible);
            Assert.NotNull(neitherSecurity);
            Assert.Equal(neither, neitherSecurity.DividendsPaidConvertible);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void CanMapDividendsAccrualFrequencyPropertyFromSecurityToSecurityDTOSuccessfully()
        {
            // Arrange
            const DividendsAccrualFrequencyType defaultDividendsAccrualFrequency = default(DividendsAccrualFrequencyType);
            const DividendsAccrualFrequencyType annually                         = DividendsAccrualFrequencyType.Annually;
            const DividendsAccrualFrequencyType daily                            = DividendsAccrualFrequencyType.Daily;
            const DividendsAccrualFrequencyType monthly                          = DividendsAccrualFrequencyType.Monthly;
            const DividendsAccrualFrequencyType na                               = DividendsAccrualFrequencyType.NA;
            const DividendsAccrualFrequencyType quarterly                        = DividendsAccrualFrequencyType.Quarterly;
            const DividendsAccrualFrequencyType semiAnnually                     = DividendsAccrualFrequencyType.SemiAnnually;

            var security = CreateValidSecurity();
            SecurityDTO dtoDefault,
                annuallySecurity,
                dailySecurity,
                monthlySecurity,
                naSecurity,
                quarterlySecurity,
                semiAnnuallySecurity;

            // Act
            dtoDefault = Mapper.Map<Security, SecurityDTO>(security);
            security.DividendsAccrualFrequency = annually;
            annuallySecurity = Mapper.Map<Security, SecurityDTO>(security);
            security.DividendsAccrualFrequency = daily;
            dailySecurity = Mapper.Map<Security, SecurityDTO>(security);
            security.DividendsAccrualFrequency = monthly;
            monthlySecurity = Mapper.Map<Security, SecurityDTO>(security);
            security.DividendsAccrualFrequency = na;
            naSecurity = Mapper.Map<Security, SecurityDTO>(security);
            security.DividendsAccrualFrequency = quarterly;
            quarterlySecurity = Mapper.Map<Security, SecurityDTO>(security);
            security.DividendsAccrualFrequency = semiAnnually;
            semiAnnuallySecurity = Mapper.Map<Security, SecurityDTO>(security);

            // Assert
            Assert.NotNull(dtoDefault);
            Assert.Equal(security.Id, dtoDefault.Id);
            Assert.Equal(defaultDividendsAccrualFrequency.GetDescription(), dtoDefault.DividendsAccrualFrequency);

            Assert.NotNull(annuallySecurity);
            Assert.Equal(annually.GetDescription(), annuallySecurity.DividendsAccrualFrequency);
            Assert.NotNull(dailySecurity);
            Assert.Equal(daily.GetDescription(), dailySecurity.DividendsAccrualFrequency);
            Assert.NotNull(monthlySecurity);
            Assert.Equal(monthly.GetDescription(), monthlySecurity.DividendsAccrualFrequency);
            Assert.NotNull(naSecurity);
            Assert.Equal(na.GetDescription(), naSecurity.DividendsAccrualFrequency);
            Assert.NotNull(quarterlySecurity);
            Assert.Equal(quarterly.GetDescription(), quarterlySecurity.DividendsAccrualFrequency);
            Assert.NotNull(semiAnnuallySecurity);
            Assert.Equal(semiAnnually.GetDescription(), semiAnnuallySecurity.DividendsAccrualFrequency);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void CanMapDividendsPaidConvertiblePropertyFromSecurityToSecurityDTOSuccessfully()
        {
            // Arrange
            const DividendsPaidUponType defaultDividendsPaidUponTypeValue = default(DividendsPaidUponType);
            const DividendsPaidUponType both                              = DividendsPaidUponType.Both;
            const DividendsPaidUponType conversion                        = DividendsPaidUponType.Conversion;
            const DividendsPaidUponType liquidation                       = DividendsPaidUponType.Liquidation;
            const DividendsPaidUponType neither                           = DividendsPaidUponType.Neither;

            var security = CreateValidSecurity();
            SecurityDTO dtoDefault, bothSecurity, conversionSecurity, liquidationSecurity, neitherSecurity;

            // Act
            dtoDefault = Mapper.Map<Security, SecurityDTO>(security);
            security.DividendsPaidConvertible = both;
            bothSecurity = Mapper.Map<Security, SecurityDTO>(security);
            security.DividendsPaidConvertible = conversion;
            conversionSecurity = Mapper.Map<Security, SecurityDTO>(security);
            security.DividendsPaidConvertible = liquidation;
            liquidationSecurity = Mapper.Map<Security, SecurityDTO>(security);
            security.DividendsPaidConvertible = neither;
            neitherSecurity = Mapper.Map<Security, SecurityDTO>(security);

            // Assert
            Assert.NotNull(dtoDefault);
            Assert.Equal(security.Id, dtoDefault.Id);
            Assert.Equal(defaultDividendsPaidUponTypeValue.GetDescription(), dtoDefault.DividendsPaidConvertible);

            Assert.NotNull(bothSecurity);
            Assert.Equal(both.GetDescription(), bothSecurity.DividendsPaidConvertible);
            Assert.NotNull(conversionSecurity);
            Assert.Equal(conversion.GetDescription(), conversionSecurity.DividendsPaidConvertible);
            Assert.NotNull(liquidationSecurity);
            Assert.Equal(liquidation.GetDescription(), liquidationSecurity.DividendsPaidConvertible);
            Assert.NotNull(neitherSecurity);
            Assert.Equal(neither.GetDescription(), neitherSecurity.DividendsPaidConvertible);
        }

        #region test helpers

        private static int _nextSecurityId;

        private static int NextSecurityId
        {
            get { return ++_nextSecurityId; }
        }

        private static Security CreateValidSecurity(DividendsAccrualFrequencyType dividendsAccrualFrequency = default(DividendsAccrualFrequencyType),
            DividendsPaidUponType dividendsPaidUpon = default(DividendsPaidUponType))
        {
            return new Security
                   {
                       DividendsAccrualFrequency = dividendsAccrualFrequency,
                       DividendsPaidConvertible = dividendsPaidUpon,
                       GeneralBasis = default(GeneralBasis),
                       Id = NextSecurityId
                   };
        }

        private static SecurityDTO CreateValidSecurityDto()
        {

            return new SecurityDTO
                   {
                       DividendsAccrualFrequency = default(DividendsAccrualFrequencyType).GetDescription(),
                       DividendsPaidConvertible = default(DividendsPaidUponType).GetDescription(),
                       GeneralBasis = default(GeneralBasis).GetDescription(),
                       Id = NextSecurityId
                   };
        }

        #endregion
    }
}