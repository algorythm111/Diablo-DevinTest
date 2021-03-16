using EM.Entities.Helpers;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.Services;
using NSubstitute;
using System.Collections.Generic;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Imports
{
    public class ValidateServiceTests
    {

        [Trait("TestCategory", "UnitTest")]
        public class CompanyIdHasValue
        {
            public static IEnumerable<object[]> Data =>
                new List<object[]>
                {
                    new object[] { null, false, 1 },
                    new object[] { decimal.MaxValue, true, 0 },
                    new object[] { decimal.MinusOne, true, 0 },
                    new object[] { decimal.MinValue, true, 0 },
                    new object[] { decimal.One, true, 0 },
                    new object[] { decimal.Zero, true, 0 }
                };


            [Theory]
            [MemberData(nameof(Data))]
            public void ImportValidateCompanyIdHasValueTest(decimal? companyId, bool expected, int logCount)
            {
                IImportDal importDal = Substitute.For<IImportDal>();

                var uut = CreateUUT(importDal, new WorkflowEnumTranslator());

                Assert.Equal(uut.CompanyIdHasValue(default, default, default, companyId, default), expected);
                importDal.ReceivedWithAnyArgs(logCount).InsertErrorLog(default);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class EquityHolderIdHasValue
        {
            public static IEnumerable<object[]> Data =>
                new List<object[]>
                {
                    new object[] { null, false, 1 },
                    new object[] { decimal.MaxValue, true, 0 },
                    new object[] { decimal.MinusOne, true, 0 },
                    new object[] { decimal.MinValue, true, 0 },
                    new object[] { decimal.One, true, 0 },
                    new object[] { decimal.Zero, true, 0 }
                };


            [Theory]
            [MemberData(nameof(Data))]
            public void ImportValidateEquityHolderIdHasValueTest(decimal? companyId, bool expected, int logCount)
            {
                IImportDal importDal = Substitute.For<IImportDal>();

                var uut = CreateUUT(importDal, new WorkflowEnumTranslator());

                Assert.Equal(uut.EquityHolderIdHasValue(default, default, default, companyId, default), expected);
                importDal.ReceivedWithAnyArgs(logCount).InsertErrorLog(default);
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class RequiredFieldHasValue
        {
            public static IEnumerable<object[]> Data =>
                new List<object[]>
                {
                    new object[] { null, false, 1 },
                    new object[] { string.Empty, false, 1  },
                    new object[] { '\u0009', false, 1 },
                    new object[] { '\u000A', false, 1 },
                    new object[] { '\u000B', false, 1 },
                    new object[] { '\u000C', false, 1 },
                    new object[] { '\u000D', false, 1 },
                    new object[] { '\u0020', false, 1 },
                    new object[] { '\u0085', false, 1 },
                    new object[] { '\u00A0', false, 1 },
                    new object[] { '\u1680', false, 1 },
                    new object[] { '\u2000', false, 1 },
                    new object[] { '\u2001', false, 1 },
                    new object[] { '\u2002', false, 1 },
                    new object[] { '\u2003', false, 1 },
                    new object[] { '\u2004', false, 1 },
                    new object[] { '\u2005', false, 1 },
                    new object[] { '\u2006', false, 1 },
                    new object[] { '\u2007', false, 1 },
                    new object[] { '\u2008', false, 1 },
                    new object[] { '\u2009', false, 1 },
                    new object[] { '\u200A', false, 1 },
                    new object[] { '\u2028', false, 1 },
                    new object[] { '\u2029', false, 1 },
                    new object[] { '\u202F', false, 1 },
                    new object[] { '\u205F', false, 1 },
                    new object[] { '\u3000', false, 1 },
                    new object[] { "Any", true, 0 }
                };


            [Theory]
            [MemberData(nameof(Data))]
            public void ImportValidateRequiredFieldHasValueTest(string value, bool expected, int logCount)
            {
                IImportDal importDal = Substitute.For<IImportDal>();

                var uut = CreateUUT(importDal, new WorkflowEnumTranslator());

                Assert.Equal(uut.RequiredFieldHasValue(default, default, default, default, value), expected);
                importDal.ReceivedWithAnyArgs(logCount).InsertErrorLog(default);
            }
        }

        private static ValidateService CreateUUT(
            IImportDal importDal = null,
            WorkflowEnumTranslator workflowEnumTranslator = null)
        {
            return new ValidateService(
                importDal,
                workflowEnumTranslator);
        }
    }
}
