using EM.Utilities.Interfaces;
using NewRelic.Api.Agent;
using PhoneNumbers;
using System;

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

        [Transaction]
        public bool IsValidNumber(string e164PhoneNumber)
        {
            if (TryParse(e164PhoneNumber, out PhoneNumber phoneNumber))
            {
                return _phoneNumberUtil.IsValidNumber(phoneNumber);
            }

            return false;
        }

        [Trace]
        private bool TryParse(string number, out PhoneNumber phoneNumber)
        {
            try
            {
                phoneNumber = _phoneNumberUtil.Parse(number, null);
                return true;
            }
            catch (NumberParseException)
            {
                phoneNumber = null;
                return false;
            }
        }
    }
}
