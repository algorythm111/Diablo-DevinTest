using EM.Utilities.Interfaces;
using System;
using PhoneNumbers;
using NewRelic.Api.Agent;

namespace EM.Utilities
{
    public class PhoneNumberUtilProxy : IPhoneNumberUtil
    {
        private readonly PhoneNumberUtil _phoneNumberUtil;

        public const string DEFAULT_COUNTRY_CODE = "1";

        public PhoneNumberUtilProxy()
        {
            _phoneNumberUtil = PhoneNumberUtil.GetInstance();
        }

        [Transaction]
        public (int countryCode, ulong nationalNumber) GetCountryCodeAndNationalNumber(string e164PhoneNumber)
        {
            if (string.IsNullOrWhiteSpace(e164PhoneNumber)) throw new ArgumentException("Argument is null or whitespace.", nameof(e164PhoneNumber));
            var number = _phoneNumberUtil.Parse(e164PhoneNumber, null);
            if (!_phoneNumberUtil.IsValidNumber(number)) throw new ArgumentException("Phone number is invalid.", nameof(e164PhoneNumber));
            return (number.CountryCode, number.NationalNumber);
        }
    }
}
