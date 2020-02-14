using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Reports.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class ReportEnumTranslatorTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateReportSourceToEnumTest()
        {
            var translator = new ReportEnumTranslator();

            var code = 0;
            var result = translator.TranslateReportSource(code);
            Assert.Equal(ReportSource.Other, result);

            code = 1;
            result = translator.TranslateReportSource(code);
            Assert.Equal(ReportSource.Standard, result);

            code = 2;
            result = translator.TranslateReportSource(code);
            Assert.Equal(ReportSource.ReportBuilder, result);

            code = 3;
            result = translator.TranslateReportSource(code);
            Assert.Equal(ReportSource.UserDefined, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateReportSourceToEnumFromDescriptionTest()
        {
            var translator = new ReportEnumTranslator();

            var code = "Other";
            var result = translator.TranslateReportSource(code);
            Assert.Equal(ReportSource.Other, result);

            code = "Standard for Report Builder";
            result = translator.TranslateReportSource(code);
            Assert.Equal(ReportSource.Standard, result);

            code = "Data source for Report Builder";
            result = translator.TranslateReportSource(code);
            Assert.Equal(ReportSource.ReportBuilder, result);

            code = "User Defined Report";
            result = translator.TranslateReportSource(code);
            Assert.Equal(ReportSource.UserDefined, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateReportSourceFromEnumTest()
        {
            var translator = new ReportEnumTranslator();

            var code = ReportSource.Other;
            var result = translator.TranslateReportSource(code);
            Assert.Equal(0, result);

            code = ReportSource.Standard;
            result = translator.TranslateReportSource(code);
            Assert.Equal(1, result);


            code = ReportSource.ReportBuilder;
            result = translator.TranslateReportSource(code);
            Assert.Equal(2, result);


            code = ReportSource.UserDefined;
            result = translator.TranslateReportSource(code);
            Assert.Equal(3, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateFilterTypeTest()
        {
            var translator = new ReportEnumTranslator();

            var code = "TEXTBOXFILTER";
            var result = translator.TranslateFilterType(code);
            Assert.Equal(FilterType.Text, result);

            code = "DROPDOWNFILTER";
            result = translator.TranslateFilterType(code);
            Assert.Equal(FilterType.DropDown, result);

            code = "LISTBOXFILTER";
            result = translator.TranslateFilterType(code);
            Assert.Equal(FilterType.CheckboxDropDown, result);

            code = "CHECKBOXFILTER";
            result = translator.TranslateFilterType(code);
            Assert.Equal(FilterType.Checkbox, result);

            code = "CHECKBOXLISTFILTER";
            result = translator.TranslateFilterType(code);
            Assert.Equal(FilterType.CheckboxDropDown, result);

            code = "RADIOBUTTONLISTFILTER";
            result = translator.TranslateFilterType(code);
            Assert.Equal(FilterType.RadioList, result);

            code = "DATERANGEFILTER";
            result = translator.TranslateFilterType(code);
            Assert.Equal(FilterType.DateRange, result);

            code = "DATERANGEWITHCALENDERFILTER";
            result = translator.TranslateFilterType(code);
            Assert.Equal(FilterType.DateRange, result);

            code = "SEARCHANDADDLISTBOXFILTER";
            result = translator.TranslateFilterType(code);
            Assert.Equal(FilterType.SearchAndAdd, result);
        }
    }
}
