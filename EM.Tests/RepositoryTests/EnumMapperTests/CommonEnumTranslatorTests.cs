using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Common.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class CommonEnumTranslatorTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateVestFrequencyToEnumTest()
        {
            var translator = new CommonEnumTranslator();

            var code = "D";
            var result = translator.TranslateCommonDateType(code);
            Assert.Equal(CommonDateType.Days, result);

            code = "M";
            result = translator.TranslateCommonDateType(code);
            Assert.Equal(CommonDateType.Months, result);

            code = "Q";
            result = translator.TranslateCommonDateType(code);
            Assert.Equal(CommonDateType.Quarters, result);

            code = "Y";
            result = translator.TranslateCommonDateType(code);
            Assert.Equal(CommonDateType.Years, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateVestFrequencyFromEnumTest()
        {
            var translator = new CommonEnumTranslator();

            var code = CommonDateType.Days;
            var result = translator.TranslateCommonDateType(code);
            Assert.Equal("D", result);

            code = CommonDateType.Months;
            result = translator.TranslateCommonDateType(code);
            Assert.Equal("M", result);

            code = CommonDateType.Quarters;
            result = translator.TranslateCommonDateType(code);
            Assert.Equal("Q", result);

            code = CommonDateType.Years;
            result = translator.TranslateCommonDateType(code);
            Assert.Equal("Y", result);
        }
    }
}
