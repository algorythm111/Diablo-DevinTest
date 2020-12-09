namespace EM.Utilities.Interfaces
{
    public interface IPhoneNumberUtil
    {
        (int countryCode, ulong nationalNumber) GetCountryCodeAndNationalNumber(string e164PhoneNumber);
    }
}