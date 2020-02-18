using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class ExerciseEnumTranslatorTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExerciseStatusToEnumTest()
        {
            var translator = new ExerciseEnumTranslator();

            var code = "E";
            var result = translator.TranslateExerciseStatus(code);
            Assert.Equal(ExerciseStatus.Elected, result);

            code = "M";
            result = translator.TranslateExerciseStatus(code);
            Assert.Equal(ExerciseStatus.Modeled, result);

            code = "T";
            result = translator.TranslateExerciseStatus(code);
            Assert.Equal(ExerciseStatus.Transacted, result);

            code = "S";
            result = translator.TranslateExerciseStatus(code);
            Assert.Equal(ExerciseStatus.Settled, result);

            code = "F";
            result = translator.TranslateExerciseStatus(code);
            Assert.Equal(ExerciseStatus.Final, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExerciseStatusFromEnumTest()
        {
            var translator = new ExerciseEnumTranslator();

            var code = ExerciseStatus.Elected;
            var result = translator.TranslateExerciseStatus(code);
            Assert.Equal("E", result);

            code = ExerciseStatus.Modeled;
            result = translator.TranslateExerciseStatus(code);
            Assert.Equal("M", result);

            code = ExerciseStatus.Transacted;
            result = translator.TranslateExerciseStatus(code);
            Assert.Equal("T", result);

            code = ExerciseStatus.Settled;
            result = translator.TranslateExerciseStatus(code);
            Assert.Equal("S", result);

            code = ExerciseStatus.Final;
            result = translator.TranslateExerciseStatus(code);
            Assert.Equal("F", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateCommissionBasisToEnumTest()
        {
            var translator = new ExerciseEnumTranslator();

            var code = "A";
            var result = translator.TranslateCommissionBasis(code);
            Assert.Equal(CommissionBasis.PerOneDollarOfSaleAmount, result);

            code = "S";
            result = translator.TranslateCommissionBasis(code);
            Assert.Equal(CommissionBasis.PerShare, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateCommissionBasisFromEnumTest()
        {
            var translator = new ExerciseEnumTranslator();

            var code = CommissionBasis.PerOneDollarOfSaleAmount;
            var result = translator.TranslateCommissionBasis(code);
            Assert.Equal("A", result);

            code = CommissionBasis.PerShare;
            result = translator.TranslateCommissionBasis(code);
            Assert.Equal("S", result);
        }
    }
}
