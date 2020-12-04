using EM.Utilities;
using PhoneNumbers;
using System;
using Xunit;

namespace EM.Tests.UtilityTests
{
    [Trait("TestCategory", "UnitTest")]
    public class PhoneNumberUtilProxyTests
    {
        [Theory]
        [InlineData("+5016220011", 501, 6220011)]
        [InlineData("+501 622 0011", 501, 6220011)]
        [InlineData("++501 622 0011", 501, 6220011)]
        [InlineData("+19257304231", 1, 9257304231)]
        [InlineData("+1 (925) 730-4231", 1, 9257304231)]
        public void GetCountryCodeAndNationalNumberTests(string e164PhoneNumber, int expectedCountryCode, ulong expectedNationalNumber)
        {
            var uut = CreateUUT();
            var (countryCode, nationalNumber) = uut.GetCountryCodeAndNationalNumber(e164PhoneNumber);
            Assert.Equal(expectedCountryCode, countryCode);
            Assert.Equal(expectedNationalNumber, nationalNumber);
        }

        [Theory]
        [InlineData(null, typeof(ArgumentException))]
        [InlineData("", typeof(ArgumentException))]
        [InlineData("\t", typeof(ArgumentException))]
        [InlineData("+", typeof(NumberParseException))]
        [InlineData("9257304231", typeof(NumberParseException))]
        [InlineData("+1925730423", typeof(ArgumentException))]
        [InlineData("+192573042312", typeof(ArgumentException))]
        public void GetCountryCodeAndNationalNumberNegativeTests(string e164PhoneNumber, Type exceptionType)
        {
            var uut = CreateUUT();
            Assert.Throws(exceptionType, () => uut.GetCountryCodeAndNationalNumber(e164PhoneNumber));
        }

        private static PhoneNumberUtilProxy CreateUUT()
        {
            return new PhoneNumberUtilProxy();
        }
    }
}
