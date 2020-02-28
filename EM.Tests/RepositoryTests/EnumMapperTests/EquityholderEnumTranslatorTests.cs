using EM.BusinessLogic.Equityholders.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class EquityholderEnumTranslatorTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateEquityHolderStatusToEnumTest()
        {
            var translator = new EquityHolderEnumTranslator();
            var code = EquityHolderStatus.LeaveOfAbsence;
            var result = translator.TranslateEquityHolderStatus(code);
            Assert.Equal("L",result);

            code = EquityHolderStatus.Active;
            result = translator.TranslateEquityHolderStatus(code);
            Assert.Equal("A", result);

            code = EquityHolderStatus.Transferred;
            result = translator.TranslateEquityHolderStatus(code);
            Assert.Equal("R", result);

            code = EquityHolderStatus.Terminated;
            result = translator.TranslateEquityHolderStatus(code);
            Assert.Equal("T", result);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateEquityHolderStatusFromEnumTest()
        {
            var translator = new EquityHolderEnumTranslator();

            var code = "L";
            var result = translator.TranslateEquityHolderStatus(code);
            Assert.Equal(EquityHolderStatus.LeaveOfAbsence,result);

            code = "A";
            result = translator.TranslateEquityHolderStatus(code);
            Assert.Equal(EquityHolderStatus.Active, result);

            code = "R";
            result = translator.TranslateEquityHolderStatus(code);
            Assert.Equal(EquityHolderStatus.Transferred, result);

            code = "T";
            result = translator.TranslateEquityHolderStatus(code);
            Assert.Equal(EquityHolderStatus.Terminated, result);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateEquityHolderRelationshipToEnum()
        {
            var translator = new EquityHolderEnumTranslator();

            var code = EquityHolderRelationship.Employee;
            var result = translator.TranslateEquityHolderRelationship(code);
            Assert.Equal("E", result);

            code = EquityHolderRelationship.NonEmployee;
            result = translator.TranslateEquityHolderRelationship(code);
            Assert.Equal("N", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateEquityHolderRelationshipFromEnum()
        {
            var translator = new EquityHolderEnumTranslator();

            var code = "E";
            var result = translator.TranslateEquityHolderRelationship(code);
            Assert.Equal(EquityHolderRelationship.Employee, result);

            code = "N";
            result = translator.TranslateEquityHolderRelationship(code);
            Assert.Equal(EquityHolderRelationship.NonEmployee, result);

        }
    }
}
